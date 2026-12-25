using Halfstep;

static class LinkChecks
{
    internal static async Task RunAsync(string relay, int delayMs)
    {
        using var badCode = new HighNoonLink(false, "X", relay);
        if (badCode.Error == null) throw new InvalidOperationException("Invalid invite accepted.");
        using var badAddress = new HighNoonLink(true, "", "https://example.invalid/");
        if (badAddress.Error == null) throw new InvalidOperationException("Non-WebSocket relay accepted.");
        using var early = new HighNoonLink(true, "", relay);
        early.Send([1]);
        if (early.Error == null) throw new InvalidOperationException("Send without a rival accepted.");
        using var missing = new HighNoonLink(false, "ABCDEF", relay);
        await UntilAsync(() => missing.Error != null, "Unknown room");
        foreach (string address in new[] { "", relay })
        {
            using var host = new HighNoonLink(true, "", address);
            await UntilAsync(() => host.Listening, "Host", host);
            using var guest = new HighNoonLink(false, host.Code.ToLowerInvariant(), address);
            await UntilAsync(() => host.Connected && guest.Connected, "Pair", host, guest);
            if (address != "")
            {
                using var extra = new HighNoonLink(false, host.Code, address);
                await UntilAsync(() => extra.Error != null, "Third player");
            }
            for (int i = 0; i < 80; i++)
            {
                host.Send([(byte)i]);
                guest.Send([(byte)(255 - i)]);
            }
            var large = new byte[16384];
            Random.Shared.NextBytes(large);
            host.Send(large);
            await UntilAsync(() => host.PingMs >= 0 && guest.PingMs >= 0, "Round trip", host, guest);
            if (address != "" && host.PingMs < 2 * delayMs - 5)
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
            Console.WriteLine($"PASS {address switch { "" => "LAN", _ => "relay" }}: {host.PingMs} ms RTT, ordered duplex frames, maximum packet and leave");
        }
        using var waiting = new HighNoonLink(true, "", relay);
        await UntilAsync(() => waiting.Listening, "Host", waiting);
        using var dropped = new HighNoonLink(false, waiting.Code, relay);
        await UntilAsync(() => waiting.Connected && dropped.Connected, "Pair", waiting, dropped);
        dropped.Send(new byte[16385]);
        if (dropped.Error == null) throw new InvalidOperationException("Oversized packet accepted.");
        await UntilAsync(() => !waiting.Connected && waiting.Error != null, "Disconnect");
        if (waiting.Error != "Connection to your rival lost.") throw new InvalidOperationException(waiting.Error);
        Console.WriteLine("PASS Oversized packet rejected and abrupt disconnect distinguished from leave");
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
