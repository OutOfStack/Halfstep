using System.Diagnostics;
using System.Net;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Channels;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.HttpOverrides;
using static Halfstep.HighNoonLink;

if (args.Contains("--smoke-test"))
{
    if (args is not ["--smoke-test", var endpoint] || !Uri.TryCreate(endpoint, UriKind.Absolute, out var uri)
        || !(uri.Scheme == "wss" || uri.Scheme == "ws" && uri.IsLoopback))
        throw new ArgumentException("Use --smoke-test wss://relay-host or ws://127.0.0.1:8080");
    await LinkChecks.CheckPairAsync(endpoint);
    return;
}

var builder = WebApplication.CreateBuilder(args.Where(a => a != "--self-test").ToArray());
int delayMs = builder.Configuration.GetValue("delay-ms", 0);
if (delayMs is < 0 or > 1000) throw new InvalidOperationException("--delay-ms must be between 0 and 1000.");
const int maxRooms = 128;
bool testing = args.Contains("--self-test");
var inviteLifetime = testing ? TimeSpan.FromSeconds(2) : TimeSpan.FromMinutes(10);
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxConcurrentConnections = 256;
    options.Limits.MaxConcurrentUpgradedConnections = 2 * maxRooms;
});
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.GlobalLimiter = PartitionedRateLimiter.CreateChained(
        PartitionedRateLimiter.Create<HttpContext, IPAddress>(context =>
            RateLimitPartition.GetTokenBucketLimiter(Address(context), static _ => new()
            {
                TokenLimit = 24,
                TokensPerPeriod = 1,
                ReplenishmentPeriod = TimeSpan.FromSeconds(2.5)
            })),
        PartitionedRateLimiter.Create<HttpContext, IPAddress>(context =>
            RateLimitPartition.GetConcurrencyLimiter(Address(context), static _ => new() { PermitLimit = 8 })));
});
builder.Logging.AddFilter("Microsoft.AspNetCore.Hosting.Diagnostics", LogLevel.Warning);
var app = builder.Build();
var rooms = new Dictionary<string, Room>();
bool loopbackProxy = builder.Configuration.GetValue("loopback-proxy", false);
var cidr = builder.Configuration["HIGHNOON_TRUSTED_PROXY_CIDR"];
if (loopbackProxy || cidr != null)
{
    var forwarding = new ForwardedHeadersOptions { ForwardedHeaders = ForwardedHeaders.XForwardedFor, ForwardLimit = 1 };
    if (!loopbackProxy)
    {
        forwarding.KnownProxies.Clear();
        forwarding.KnownIPNetworks.Clear();
    }
    if (cidr != null)
    {
        if (!System.Net.IPNetwork.TryParse(cidr, out var network) || network.PrefixLength == 0)
            throw new InvalidOperationException("HIGHNOON_TRUSTED_PROXY_CIDR must be a specific proxy network.");
        forwarding.KnownIPNetworks.Add(network);
        loopbackProxy |= network.Contains(IPAddress.Loopback);
    }
    app.UseForwardedHeaders(forwarding);
}
// Probes must remain available when a client has exhausted its connection budget.
app.MapWhen(ctx => HttpMethods.IsGet(ctx.Request.Method) && ctx.Request.Path.Value == "/healthz",
    health => health.Run(_ => Task.CompletedTask));
app.UseRateLimiter();
app.UseWebSockets(new WebSocketOptions
{
    KeepAliveInterval = TimeSpan.FromSeconds(20),
    KeepAliveTimeout = TimeSpan.FromSeconds(10)
});
app.Run(HandleAsync);
if (testing)
{
    app.Urls.Clear();
    app.Urls.Add("http://127.0.0.1:0");
    await app.StartAsync();
    try { await LinkChecks.RunAsync(app.Urls.Single().Replace("http://", "ws://"), delayMs, loopbackProxy); }
    finally { await app.StopAsync(); }
}
else await app.RunAsync();

static IPAddress Address(HttpContext context) => (context.Connection.RemoteIpAddress ?? IPAddress.None).MapToIPv6();

async Task HandleAsync(HttpContext context)
{
    if (!context.WebSockets.IsWebSocketRequest)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        return;
    }

    using var socket = await context.WebSockets.AcceptWebSocketAsync();
    using var timeout = CancellationTokenSource.CreateLinkedTokenSource(context.RequestAborted, app.Lifetime.ApplicationStopping);
    try
    {
        timeout.CancelAfter(TimeSpan.FromSeconds(5));
        byte[] greeting = new byte[7];
        if (await ReceiveFrameAsync(socket, greeting, timeout.Token) != greeting.Length) return;
        string code = Encoding.ASCII.GetString(greeting, 1, 6);
        if (!ValidCode(code)) return;
        byte rejection = Unsupported;
        Room room = null;
        lock (rooms)
        {
            if (greeting[0] == CreateRoom)
            {
                if (rooms.Count >= maxRooms) rejection = Busy;
                else if (rooms.ContainsKey(code)) rejection = CodeInUse;
                else rooms.Add(code, room = new Room());
            }
            else if (greeting[0] == Join)
            {
                if (!rooms.TryGetValue(code, out var host)) rejection = Unavailable;
                else if (!host.Guest.TrySetResult(socket)) rejection = Full;
                else room = host;
            }
        }
        if (room == null)
        {
            await SendFrameAsync(socket, new byte[] { rejection }, timeout.Token);
            return;
        }
        if (greeting[0] == Join)
        {
            // The host handler owns both directions until one player disconnects.
            await room.Finished.Task;
            return;
        }

        Task<int> first = null;
        try
        {
            await SendFrameAsync(socket, new byte[] { Waiting }, timeout.Token);
            timeout.CancelAfter(Timeout.Infinite);
            // Read while waiting so a cancelled invitation frees its slot immediately. Cancelling
            // a WebSocket read aborts the socket, so reuse this read when the guest arrives.
            byte[] buffer = new byte[MaxFrame];
            first = ReceiveFrameAsync(socket, buffer, timeout.Token);
            var expiry = Task.Delay(inviteLifetime, timeout.Token);
            var pending = room.Guest.Task;
            await Task.WhenAny(first, pending, expiry);
            if (first.IsCompleted || timeout.IsCancellationRequested) return;
            timeout.CancelAfter(TimeSpan.FromSeconds(5));
            if (expiry.IsCompleted && room.Guest.TrySetCanceled())
            {
                lock (rooms) rooms.Remove(code);
                await SendFrameAsync(socket, new byte[] { Expired }, timeout.Token);
                // Cancelling the in-flight read immediately can reset TCP before Expired reaches the host.
                await socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "", timeout.Token);
                await first;
                return;
            }
            var guest = await pending;
            await SendFrameAsync(socket, new byte[] { Paired }, timeout.Token);
            await SendFrameAsync(guest, new byte[] { Paired }, timeout.Token);
            timeout.CancelAfter(Timeout.Infinite);
            var forward = ForwardAsync(socket, guest, timeout.Token, buffer, first);
            var reverse = ForwardAsync(guest, socket, timeout.Token, new byte[MaxFrame]);
            await Task.WhenAny(forward, reverse);
            timeout.Cancel();
            await Task.WhenAll(forward, reverse);
        }
        finally
        {
            lock (rooms)
                if (rooms.GetValueOrDefault(code) == room) rooms.Remove(code);
            timeout.Cancel();
            room.Finished.TrySetResult();
            if (first != null) await ((Task)first).ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
        }
    }
    catch (Exception ex) when (ex is IOException or WebSocketException or OperationCanceledException or InvalidDataException)
    {
        // A dropped socket ends the pair, including a peer waiting to send.
    }
}

async Task ForwardAsync(WebSocket from, WebSocket to, CancellationToken token, byte[] buffer, Task<int> first = null)
{
    using var deadline = CancellationTokenSource.CreateLinkedTokenSource(token);
    using var budget = new TokenBucketRateLimiter(new()
    {
        TokenLimit = 65536,
        TokensPerPeriod = 65536,
        ReplenishmentPeriod = TimeSpan.FromSeconds(1)
    });
    async ValueTask<int> NextAsync()
    {
        deadline.CancelAfter(TimeSpan.FromSeconds(12));
        int size = first == null ? await ReceiveFrameAsync(from, buffer, deadline.Token) : await first.WaitAsync(deadline.Token);
        first = null;
        // Charge at least 512 bytes so tiny messages also cost a slot (128/s at a 50 Hz game tick).
        using var lease = budget.AttemptAcquire(Math.Max(512, size));
        if (!lease.IsAcquired) throw new InvalidDataException("Relay traffic limit exceeded.");
        return size;
    }

    if (delayMs == 0)
    {
        while (true)
        {
            int size = await NextAsync();
            await SendFrameAsync(to, buffer.AsMemory(0, size), deadline.Token);
        }
    }

    // Test only. Schedule each frame from its arrival, so a burst still travels as a burst.
    var pending = Channel.CreateBounded<(long Arrival, byte[] Bytes)>(128);
    async Task ReadAsync()
    {
        while (true)
        {
            int size = await NextAsync();
            await pending.Writer.WriteAsync((Stopwatch.GetTimestamp(), buffer[..size]), deadline.Token);
        }
    }
    async Task WriteAsync()
    {
        await foreach (var frame in pending.Reader.ReadAllAsync(deadline.Token))
        {
            int remaining = delayMs - (int)Stopwatch.GetElapsedTime(frame.Arrival).TotalMilliseconds;
            if (remaining > 0) await Task.Delay(remaining, deadline.Token);
            await SendFrameAsync(to, frame.Bytes, deadline.Token);
        }
    }
    var read = ReadAsync();
    var write = WriteAsync();
    await Task.WhenAny(read, write);
    deadline.Cancel();
    await Task.WhenAll(read, write);
}

sealed class Room
{
    public readonly TaskCompletionSource<WebSocket> Guest = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public readonly TaskCompletionSource Finished = new(TaskCreationOptions.RunContinuationsAsynchronously);
}
