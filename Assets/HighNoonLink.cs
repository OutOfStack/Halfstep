using System;
using System.Buffers.Binary;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Halfstep;

// LAN and relay use the same binary frames. Unity only polls queues on its main thread.
public sealed class HighNoonLink : IDisposable
{
    const int DiscoveryPort = 48352;
    internal const int MaxFrame = 16385;
    const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
    internal const byte CreateRoom = 10, Join = 11, Waiting = 12, Paired = 13;
    internal const byte Unavailable = 0, Busy = 14, Expired = 15, CodeInUse = 16, Unsupported = 17, Full = 18;
    const string BusyMessage = "Relay busy. Try again shortly or use LAN.";
    const string ExpiredMessage = "Room expired. Create a new room and share its code.";
    const byte Data = 0, Ping = 1, Pong = 2, Leave = 3;
    readonly CancellationTokenSource stop = new();
    readonly Channel<byte[]> outgoing = Channel.CreateBounded<byte[]>(256);
    readonly Channel<byte[]> incoming = Channel.CreateBounded<byte[]>(256);
    volatile bool connected, listening, closing;
    volatile int pingMs = -1;
    volatile float jitterMs;
    string error;

    public bool IsHost { get; }
    public string Code { get; }
    public bool Connected => connected && !closing;
    public bool Listening => listening && !closing;
    public int PingMs => pingMs;
    public int JitterMs => (int)MathF.Round(jitterMs);
    public string Error => Volatile.Read(ref error);

    public HighNoonLink(bool host, string code, string relay)
    {
        IsHost = host;
        Code = host ? RandomNumberGenerator.GetString(Alphabet, 6) : code?.Trim().ToUpperInvariant();
        Uri url = null;
        if (!ValidCode(Code)) error = "Enter the six-character room code.";
        else if (!string.IsNullOrWhiteSpace(relay) && (!Uri.TryCreate(relay.Trim(), UriKind.Absolute, out url) ||
            url.Scheme is not ("ws" or "wss") || url.UserInfo.Length != 0 || url.Fragment.Length != 0))
            error = "Use a ws:// or wss:// relay address.";
        if (error != null)
        {
            stop.Dispose();
            return;
        }
        _ = Task.Run(() => RunAsync(url));
    }

    internal static bool ValidCode(string code) => code is { Length: 6 } && code.All(Alphabet.Contains);

    public bool TryReceive(out byte[] packet) => incoming.Reader.TryRead(out packet);

    public void Send(byte[] packet)
    {
        if (!Connected)
        {
            Fail("Wait for a rival before sending.");
            return;
        }
        if (packet is not { Length: > 0 and < MaxFrame })
        {
            Fail("Invalid High Noon packet size.");
            return;
        }
        var frame = new byte[packet.Length + 1];
        packet.CopyTo(frame, 1);
        Enqueue(outgoing, frame);
    }

    void Enqueue(Channel<byte[]> queue, byte[] bytes)
    {
        if (!queue.Writer.TryWrite(bytes)) Fail("Connection too slow. Create a new room to reconnect.");
    }

    void Fail(string message)
    {
        Interlocked.CompareExchange(ref error, message, null);
        Dispose();
    }

    public void Dispose()
    {
        if (closing) return;
        closing = true;
        try
        {
            // Return to the loadout immediately. Allow the peer to receive Leave before the socket closes.
            if (connected && Error == null && outgoing.Writer.TryWrite([Leave])) stop.CancelAfter(2000);
            else stop.Cancel();
        }
        catch (ObjectDisposedException) { }
    }

    async Task RunAsync(Uri relay)
    {
        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(stop.Token);
            timeout.CancelAfter(TimeSpan.FromSeconds(10));
            using WebSocket socket = relay != null ? await ConnectRelayAsync(relay, timeout) :
                IsHost ? await HostLanAsync(stop.Token) : await JoinLanAsync(timeout.Token);
            listening = false;
            connected = true;
            using var session = CancellationTokenSource.CreateLinkedTokenSource(stop.Token);
            var read = ReadAsync(socket, session.Token);
            var write = WriteAsync(socket, session.Token);
            var heartbeat = HeartbeatAsync(session.Token);
            await Task.WhenAny(read, write, heartbeat);
            session.Cancel();
            await Task.WhenAll(read, write, heartbeat);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            if (!closing)
            {
                string reason = ex switch
                {
                    InvalidDataException => ex.Message,
                    SocketException { SocketErrorCode: SocketError.AccessDenied } => "Allow local network access and try again.",
                    SocketException { SocketErrorCode: SocketError.AddressAlreadyInUse } => "A room is already open on this device.",
                    _ when connected => "Connection to your rival lost.",
                    OperationCanceledException when listening && relay != null => ExpiredMessage,
                    _ when relay != null => "Relay unavailable. Check the address, retry or use LAN.",
                    _ => "Room not found. Check the code, Wi-Fi and local network access."
                };
                Interlocked.CompareExchange(ref error, reason, null);
            }
        }
        finally
        {
            connected = listening = false;
            stop.Dispose();
        }
    }

    async Task WriteAsync(WebSocket socket, CancellationToken token)
    {
        await foreach (var frame in outgoing.Reader.ReadAllAsync(token))
            await SendFrameAsync(socket, frame, token);
    }

    async Task HeartbeatAsync(CancellationToken token)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
        do
        {
            byte[] frame = new byte[9];
            frame[0] = Ping;
            BinaryPrimitives.WriteInt64LittleEndian(frame.AsSpan(1), Stopwatch.GetTimestamp());
            Enqueue(outgoing, frame);
        } while (await timer.WaitForNextTickAsync(token));
    }

    async Task ReadAsync(WebSocket socket, CancellationToken token)
    {
        using var deadline = CancellationTokenSource.CreateLinkedTokenSource(token);
        // Require a round trip. Incoming traffic alone can hide a blocked outbound connection.
        deadline.CancelAfter(TimeSpan.FromSeconds(8));
        byte[] buffer = new byte[MaxFrame];
        while (true)
        {
            int size = await ReceiveFrameAsync(socket, buffer, deadline.Token);
            switch (buffer[0])
            {
                case Data when size > 1:
                    Enqueue(incoming, buffer[1..size]);
                    break;
                case Ping when size == 9:
                    buffer[0] = Pong;
                    Enqueue(outgoing, buffer[..size]);
                    break;
                case Pong when size == 9:
                    long sent = BinaryPrimitives.ReadInt64LittleEndian(buffer.AsSpan(1));
                    int sample = (int)Math.Clamp(Stopwatch.GetElapsedTime(sent).TotalMilliseconds, 0, 9999);
                    if (pingMs >= 0) jitterMs += (Math.Abs(sample - pingMs) - jitterMs) * .25f;
                    pingMs = sample;
                    deadline.CancelAfter(TimeSpan.FromSeconds(8));
                    break;
                case Leave when size == 1:
                    throw new InvalidDataException("Your rival left the room.");
                default:
                    throw new InvalidDataException("Incompatible High Noon packet.");
            }
        }
    }

    internal static ValueTask SendFrameAsync(WebSocket socket, ReadOnlyMemory<byte> frame, CancellationToken token) =>
        socket.SendAsync(frame, WebSocketMessageType.Binary, true, token);

    internal static async Task<int> ReceiveFrameAsync(WebSocket socket, Memory<byte> buffer, CancellationToken token)
    {
        int size = 0;
        while (size < buffer.Length)
        {
            var result = await socket.ReceiveAsync(buffer[size..], token);
            if (result.MessageType == WebSocketMessageType.Close) throw new EndOfStreamException();
            if (result.MessageType != WebSocketMessageType.Binary || result.Count == 0) break;
            size += result.Count;
            if (result.EndOfMessage) return size;
        }
        throw new InvalidDataException("Invalid High Noon message. Check both game versions.");
    }

    byte[] Greeting() => [IsHost ? CreateRoom : Join, .. Encoding.ASCII.GetBytes(Code)];

    async Task<WebSocket> ConnectRelayAsync(Uri url, CancellationTokenSource timeout)
    {
        var socket = new ClientWebSocket();
        try
        {
            socket.Options.CollectHttpResponseDetails = true;
            await socket.ConnectAsync(url, timeout.Token);
            await SendFrameAsync(socket, Greeting(), timeout.Token);
            if (IsHost)
            {
                await ExpectAsync(socket, Waiting, timeout.Token);
                listening = true;
                // Allow the relay to report expiry first, but bound the wait if it goes silent.
                timeout.CancelAfter(TimeSpan.FromMinutes(10) + TimeSpan.FromSeconds(5));
            }
            await ExpectAsync(socket, Paired, timeout.Token);
            return socket;
        }
        catch (Exception ex)
        {
            var status = socket.HttpStatusCode;
            socket.Dispose();
            if (status is HttpStatusCode.TooManyRequests or HttpStatusCode.ServiceUnavailable)
                throw new InvalidDataException(BusyMessage, ex);
            throw;
        }
    }

    static async Task ExpectAsync(WebSocket socket, byte expected, CancellationToken token)
    {
        byte[] status = new byte[1];
        await ReceiveFrameAsync(socket, status, token);
        if (status[0] == expected) return;
        throw new InvalidDataException(status[0] switch
        {
            Unavailable => "Room not found or expired. Check the code or ask for a new one.",
            Busy => BusyMessage,
            Expired => ExpiredMessage,
            CodeInUse => "Room code in use. Host again for a new code.",
            Full => "Room full. Ask the host for a new room.",
            _ => "Incompatible relay. Check the address and game version."
        });
    }

    // Only a tag is broadcast. Verify the complete room code on the TCP connection.
    byte[] Probe() => SHA256.HashData(Encoding.ASCII.GetBytes("Halfstep-1-" + Code))[..12];

    static async Task<UdpReceiveResult> ReceiveDatagramAsync(UdpClient udp, CancellationToken token)
    {
        while (true)
        {
            try { return await udp.ReceiveAsync(token); }
            // Windows can report an unreachable loopback port before another computer replies.
            catch (SocketException ex) when (ex.SocketErrorCode == SocketError.ConnectionReset) { }
        }
    }

    async Task<WebSocket> HostLanAsync(CancellationToken token)
    {
        using var listener = new TcpListener(IPAddress.Any, 0);
        listener.Start();
        using var discovery = CancellationTokenSource.CreateLinkedTokenSource(token);
        var announce = AnnounceAsync(((IPEndPoint)listener.LocalEndpoint).Port, discovery.Token);
        try
        {
            while (true)
            {
                var accept = listener.AcceptTcpClientAsync(discovery.Token).AsTask();
                if (await Task.WhenAny(announce, accept) == announce) await announce;
                var client = await accept;
                client.NoDelay = true;
                var socket = WebSocket.CreateFromStream(client.GetStream(), true, null, Timeout.InfiniteTimeSpan);
                using var hello = CancellationTokenSource.CreateLinkedTokenSource(token);
                hello.CancelAfter(TimeSpan.FromSeconds(2));
                try
                {
                    byte[] bytes = new byte[7];
                    if (await ReceiveFrameAsync(socket, bytes, hello.Token) == 7 &&
                        bytes[0] == Join && Encoding.ASCII.GetString(bytes, 1, 6) == Code)
                    {
                        await SendFrameAsync(socket, new byte[] { Paired }, hello.Token);
                        return socket;
                    }
                }
                catch (Exception ex) when (ex is IOException or WebSocketException or OperationCanceledException or InvalidDataException) { }
                socket.Dispose();
            }
        }
        finally
        {
            discovery.Cancel();
            try { await announce; }
            catch (OperationCanceledException) { }
        }
    }

    async Task AnnounceAsync(int port, CancellationToken token)
    {
        using var udp = new UdpClient(DiscoveryPort, AddressFamily.InterNetwork);
        byte[] probe = Probe();
        byte[] reply = [.. probe, (byte)(port >> 8), (byte)port];
        listening = true;
        while (true)
        {
            var query = await ReceiveDatagramAsync(udp, token);
            if (query.Buffer.AsSpan().SequenceEqual(probe))
                await udp.SendAsync(reply, query.RemoteEndPoint, token);
        }
    }

    // Windows sends a limited broadcast through one adapter, which can be a VPN or virtual machine.
    // Also address each adapter's own subnet, plus this computer.
    static IPAddress[] ProbeTargets() =>
    [
        IPAddress.Broadcast,
        IPAddress.Loopback,
        .. from adapter in NetworkInterface.GetAllNetworkInterfaces()
           where adapter.OperationalStatus == OperationalStatus.Up && adapter.NetworkInterfaceType != NetworkInterfaceType.Loopback
           from local in adapter.GetIPProperties().UnicastAddresses
           where local.Address.AddressFamily == AddressFamily.InterNetwork
           select new IPAddress(local.Address.GetAddressBytes()
               .Zip(local.IPv4Mask.GetAddressBytes(), (address, mask) => (byte)(address | ~mask)).ToArray())
    ];

    async Task<WebSocket> JoinLanAsync(CancellationToken token)
    {
        using var udp = new UdpClient(0, AddressFamily.InterNetwork) { EnableBroadcast = true };
        byte[] probe = Probe();
        var targets = ProbeTargets();
        while (true)
        {
            foreach (var target in targets)
            {
                try { await udp.SendAsync(probe, new IPEndPoint(target, DiscoveryPort), token); }
                // One unusable adapter must not stop the search on the others.
                catch (SocketException ex) when (!target.Equals(IPAddress.Broadcast) || ex.SocketErrorCode == SocketError.NetworkUnreachable) { }
            }
            using var retry = CancellationTokenSource.CreateLinkedTokenSource(token);
            retry.CancelAfter(500);
            UdpReceiveResult reply;
            try { reply = await ReceiveDatagramAsync(udp, retry.Token); }
            catch (OperationCanceledException) when (!token.IsCancellationRequested) { continue; }
            if (reply.Buffer.Length != probe.Length + 2 || !reply.Buffer.AsSpan(0, probe.Length).SequenceEqual(probe)) continue;
            int port = BinaryPrimitives.ReadUInt16BigEndian(reply.Buffer.AsSpan(probe.Length));
            var client = new TcpClient { NoDelay = true };
            try
            {
                await client.ConnectAsync(reply.RemoteEndPoint.Address, port, token);
                var socket = WebSocket.CreateFromStream(client.GetStream(), false, null, Timeout.InfiniteTimeSpan);
                await SendFrameAsync(socket, Greeting(), token);
                await ExpectAsync(socket, Paired, token);
                return socket;
            }
            catch
            {
                client.Dispose();
                throw;
            }
        }
    }
}
