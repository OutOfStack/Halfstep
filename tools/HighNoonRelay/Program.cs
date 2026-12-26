using System.Diagnostics;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Channels;
using Halfstep;
using static Halfstep.HighNoonLink;

var builder = WebApplication.CreateBuilder(args.Where(a => a != "--self-test").ToArray());
int delayMs = builder.Configuration.GetValue("delay-ms", 0);
if (delayMs is < 0 or > 1000) throw new InvalidOperationException("--delay-ms must be between 0 and 1000.");
builder.WebHost.ConfigureKestrel(options => options.Limits.MaxConcurrentUpgradedConnections = 256);
var app = builder.Build();
var rooms = new Dictionary<string, Room>();
app.UseWebSockets();
app.Run(HandleAsync);
if (args.Contains("--self-test"))
{
    app.Urls.Clear();
    app.Urls.Add("http://127.0.0.1:0");
    await app.StartAsync();
    try { await LinkChecks.RunAsync(app.Urls.Single().Replace("http://", "ws://"), delayMs); }
    finally { await app.StopAsync(); }
}
else await app.RunAsync();

async Task HandleAsync(HttpContext context)
{
    if (!context.WebSockets.IsWebSocketRequest)
    {
        context.Response.StatusCode = StatusCodes.Status400BadRequest;
        return;
    }

    using var socket = await context.WebSockets.AcceptWebSocketAsync();
    using var timeout = CancellationTokenSource.CreateLinkedTokenSource(context.RequestAborted);
    try
    {
        timeout.CancelAfter(TimeSpan.FromSeconds(5));
        byte[] greeting = new byte[7];
        if (await ReceiveFrameAsync(socket, greeting, timeout.Token) != greeting.Length) return;
        string code = Encoding.ASCII.GetString(greeting, 1, 6);
        if (!ValidCode(code)) return;
        Room room = null;
        lock (rooms)
        {
            if (greeting[0] == CreateRoom && !rooms.ContainsKey(code))
                rooms.Add(code, room = new Room());
            else if (greeting[0] == Join && rooms.TryGetValue(code, out var host) && host.Guest.TrySetResult(socket))
                room = host;
        }
        if (room == null)
        {
            await SendFrameAsync(socket, new byte[] { 0 }, timeout.Token);
            return;
        }
        if (greeting[0] == Join)
        {
            // The host handler owns both directions until one player disconnects.
            await room.Finished.Task;
            return;
        }

        try
        {
            await SendFrameAsync(socket, new byte[] { Waiting }, timeout.Token);
            timeout.CancelAfter(TimeSpan.FromMinutes(10));
            var guest = await room.Guest.Task.WaitAsync(timeout.Token);
            timeout.CancelAfter(Timeout.Infinite);
            await SendFrameAsync(socket, new byte[] { Paired }, timeout.Token);
            await SendFrameAsync(guest, new byte[] { Paired }, timeout.Token);
            var forward = ForwardAsync(socket, guest, timeout.Token);
            var reverse = ForwardAsync(guest, socket, timeout.Token);
            await Task.WhenAny(forward, reverse);
            timeout.Cancel();
            await Task.WhenAll(forward, reverse);
        }
        finally
        {
            lock (rooms) rooms.Remove(code);
            room.Finished.TrySetResult();
        }
    }
    catch (Exception ex) when (ex is IOException or WebSocketException or OperationCanceledException or InvalidDataException)
    {
        // A dropped socket ends the pair, including a peer waiting to send.
    }
}

async Task ForwardAsync(WebSocket from, WebSocket to, CancellationToken token)
{
    using var deadline = CancellationTokenSource.CreateLinkedTokenSource(token);
    byte[] buffer = new byte[MaxFrame];
    if (delayMs == 0)
    {
        while (true)
        {
            deadline.CancelAfter(TimeSpan.FromSeconds(12));
            int size = await ReceiveFrameAsync(from, buffer, deadline.Token);
            await SendFrameAsync(to, buffer.AsMemory(0, size), deadline.Token);
        }
    }

    // Test only. Schedule each frame from its arrival, so a burst still travels as a burst.
    var pending = Channel.CreateBounded<(long Arrival, byte[] Bytes)>(128);
    async Task ReadAsync()
    {
        while (true)
        {
            deadline.CancelAfter(TimeSpan.FromSeconds(12));
            int size = await ReceiveFrameAsync(from, buffer, deadline.Token);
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
