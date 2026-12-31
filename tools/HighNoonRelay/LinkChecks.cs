using System.Net;
using System.Net.WebSockets;
using Halfstep;
using static Halfstep.HighNoonLink;

static class LinkChecks
{
    internal static async Task RunAsync(string relay, int delayMs, bool loopbackProxy)
    {
        using var http = new HttpClient { BaseAddress = new Uri(relay.Replace("ws://", "http://")), Timeout = TimeSpan.FromSeconds(5) };
        for (int i = 0; i < 30; i++) await CheckProbeAsync(http);
        using var badCode = new HighNoonLink(false, "X", relay);
        if (badCode.Error == null) throw new InvalidOperationException("Invalid invite accepted.");
        foreach (var address in new[] { "https://example.invalid/", "ws://example.invalid/", "wss://user@example.invalid/", "wss://example.invalid/#fragment" })
        {
            using var invalid = new HighNoonLink(true, "", address);
            if (invalid.Error == null) throw new InvalidOperationException("Invalid relay accepted.");
        }
        using var early = new HighNoonLink(true, "", relay);
        early.Send([1]);
        if (early.Error == null) throw new InvalidOperationException("Send without a rival accepted.");
        await RejectAsync(relay, "ABCDEF", "Room not found or expired.");
        // Exercise the game's default connection path without contacting the public service.
        var previousRelay = Environment.GetEnvironmentVariable("HALFSTEP_RELAY");
        try
        {
            Environment.SetEnvironmentVariable("HALFSTEP_RELAY", " ");
            if (DefaultRelay != "wss://hs-relay.outofstack.dev") throw new InvalidOperationException("Missing hosted relay.");
            Environment.SetEnvironmentVariable("HALFSTEP_RELAY", relay);
            await CheckPairAsync(null, delayMs);
        }
        finally { Environment.SetEnvironmentVariable("HALFSTEP_RELAY", previousRelay); }
        using var waiting = new HighNoonLink(true, "", relay);
        await UntilAsync(() => waiting.Listening, "Host", waiting);
        using var dropped = new HighNoonLink(false, waiting.Code, relay);
        await UntilAsync(() => waiting.Connected && dropped.Connected, "Pair", waiting, dropped);
        dropped.Send(new byte[16385]);
        if (dropped.Error == null) throw new InvalidOperationException("Oversized packet accepted.");
        await UntilAsync(() => !waiting.Connected && waiting.Error != null, "Disconnect");
        if (waiting.Error != "Connection to your rival lost.") throw new InvalidOperationException(waiting.Error);
        Console.WriteLine("PASS Oversized packet rejected and abrupt disconnect distinguished from leave");

        await CheckInvitesAsync(relay);
        await CheckFloodAsync(relay, 5, MaxFrame - 1);
        await CheckFloodAsync(relay, 150, 1);
        // Last because these attempts consume the loopback IP's remaining permits.
        for (int i = 0; i < 30; i++)
        {
            using var link = new HighNoonLink(false, "ABCDEF", relay);
            await UntilAsync(() => link.Error != null, "Guess limit");
            if (link.Error.StartsWith("Relay busy.", StringComparison.Ordinal))
            {
                Console.WriteLine("PASS Relay limits repeated join attempts");
                await CheckProbeAsync(http);
                await CheckForwardingAsync(http, loopbackProxy);
                return;
            }
        }
        throw new InvalidOperationException("Relay accepted too many join attempts.");
    }

    internal static async Task CheckPairAsync(string address, int delayMs = 0)
    {
        using var host = new HighNoonLink(true, "", address);
        await UntilAsync(() => host.Listening, "Host", host);
        using var guest = new HighNoonLink(false, host.Code.ToLowerInvariant(), address);
        await UntilAsync(() => host.Connected && guest.Connected, "Pair", host, guest);
        await RejectAsync(address, host.Code, "Room full.");
        for (int i = 0; i < 80; i++)
        {
            host.Send([(byte)i]);
            guest.Send([(byte)(255 - i)]);
        }
        var large = new byte[16384];
        Random.Shared.NextBytes(large);
        host.Send(large);
        await UntilAsync(() => host.PingMs >= 0 && guest.PingMs >= 0, "Round trip", host, guest);
        if (host.PingMs < 2 * delayMs - 5)
            throw new InvalidOperationException($"Expected at least {2 * delayMs} ms RTT, got {host.PingMs}.");
        for (int i = 0; i < 80; i++)
        {
            await ExpectAsync(host, [(byte)(255 - i)]);
            await ExpectAsync(guest, [(byte)i]);
        }
        await ExpectAsync(guest, large);
        guest.Dispose();
        if (guest.Connected) throw new InvalidOperationException("Leaving player still connected.");
        await UntilAsync(() => !host.Connected && host.Error != null, "Leave");
        if (host.Error != "Your rival left the room.") throw new InvalidOperationException(host.Error);
        Console.WriteLine($"PASS relay: {host.PingMs} ms RTT, ordered duplex frames, maximum packet and leave");
    }

    static async Task CheckProbeAsync(HttpClient http)
    {
        using var response = await http.GetAsync("/healthz");
        if (response.StatusCode != HttpStatusCode.OK || (await response.Content.ReadAsByteArrayAsync()).Length != 0)
            throw new InvalidDataException("Expected an empty, unthrottled health check.");
    }

    static async Task CheckForwardingAsync(HttpClient http, bool trusted)
    {
        // The socket's own quota is exhausted. Only a trusted proxy can access a fresh client budget.
        async Task<HttpStatusCode> RequestAsync(string forwarded)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, "/");
            request.Headers.Add("X-Forwarded-For", forwarded);
            using var response = await http.SendAsync(request);
            return response.StatusCode;
        }

        int admitted = 0;
        for (; admitted < 30; admitted++)
        {
            var status = await RequestAsync($"198.51.100.{admitted + 1}, 192.0.2.1");
            if (status == HttpStatusCode.TooManyRequests) break;
            if (status != HttpStatusCode.BadRequest) throw new InvalidDataException("Unexpected HTTP response.");
        }
        if (trusted ? admitted != 24 || await RequestAsync("192.0.2.2") != HttpStatusCode.BadRequest : admitted > 1)
            throw new InvalidDataException($"Incorrect proxy trust or client budget ({admitted} requests admitted).");
        Console.WriteLine($"PASS Health probes bypass quotas and forwarded addresses respect proxy trust (loopback={trusted})");
    }

    static async Task RejectAsync(string relay, string code, string expected)
    {
        using var link = new HighNoonLink(false, code, relay);
        await UntilAsync(() => link.Error != null, expected);
        if (!link.Error.StartsWith(expected, StringComparison.Ordinal)) throw new InvalidDataException(link.Error);
    }

    static async Task CheckInvitesAsync(string relay)
    {
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(8));
        using var host = new HighNoonLink(true, "", relay);
        await UntilAsync(() => host.Listening, "Waiting host", host);
        using var duplicate = new ClientWebSocket();
        await duplicate.ConnectAsync(new Uri(relay), deadline.Token);
        var greeting = host.Greeting();
        await SendFrameAsync(duplicate, greeting, deadline.Token);
        var status = new byte[1];
        await ReceiveFrameAsync(duplicate, status, deadline.Token);
        if (status[0] != CodeInUse) throw new InvalidDataException("Duplicate code accepted.");
        await UntilAsync(() => host.Error != null, "Room expiry");
        if (!host.Error.StartsWith("Room expired.", StringComparison.Ordinal)) throw new InvalidDataException(host.Error);
        await RejectAsync(relay, host.Code, "Room not found or expired.");

        foreach (bool close in new[] { true, false })
        {
            using var cancelled = new ClientWebSocket();
            await cancelled.ConnectAsync(new Uri(relay), deadline.Token);
            await SendFrameAsync(cancelled, greeting, deadline.Token);
            await ReceiveFrameAsync(cancelled, status, deadline.Token);
            if (status[0] != Waiting) throw new InvalidDataException("Stale invite retained.");
            if (close) await cancelled.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "", deadline.Token);
            else await SendFrameAsync(cancelled, ReadOnlyMemory<byte>.Empty, deadline.Token);
            try
            {
                await ReceiveFrameAsync(cancelled, status, deadline.Token);
                throw new InvalidDataException("Abandoned invite survived until expiry.");
            }
            catch (Exception ex) when (ex is WebSocketException or EndOfStreamException) { }
            await RejectAsync(relay, host.Code, "Room not found or expired.");
        }
        Console.WriteLine("PASS Distinct room errors, expiry, code reuse, host cancellation and empty frame rejection");
    }

    static async Task CheckFloodAsync(string relay, int count, int size)
    {
        using var host = new HighNoonLink(true, "", relay);
        await UntilAsync(() => host.Listening, "Limit host", host);
        using var guest = new HighNoonLink(false, host.Code, relay);
        await UntilAsync(() => host.Connected && guest.Connected, "Limit pair", host, guest);
        var bytes = new byte[size];
        for (int i = 0; i < count; i++) guest.Send(bytes);
        await UntilAsync(() => host.Error != null && guest.Error != null, "Traffic limit");
        if (host.Error != "Connection to your rival lost." || guest.Error != host.Error)
            throw new InvalidDataException($"Traffic limit: {host.Error} / {guest.Error}");
        Console.WriteLine($"PASS Relay closes both peers on {count} × {size} byte burst");
    }

    static async Task ExpectAsync(HighNoonLink link, byte[] payload)
    {
        byte[] packet = null;
        await UntilAsync(() => link.TryReceive(out packet), "Packet", link);
        if (!packet.AsSpan().SequenceEqual(payload)) throw new InvalidDataException("Corrupt or out-of-order frame.");
    }

    static async Task UntilAsync(Func<bool> done, string operation, params HighNoonLink[] peers)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(12));
        while (!done())
        {
            foreach (var link in peers)
                if (link.Error != null) throw new InvalidOperationException($"{operation} failed: {link.Error}");
            if (timeout.IsCancellationRequested) throw new TimeoutException(operation);
            await Task.Delay(10);
        }
    }
}
