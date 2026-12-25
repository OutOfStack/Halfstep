# High Noon rooms

## Same network

Leave the relay address blank on both machines. Create a room, then share its six-character code privately. Join on the same IPv4 network. Allow local network access for the game when prompted. On macOS, retry if the first join timed out while you were granting access.

The host listens on UDP 48352 for discovery and uses an automatically assigned TCP port for the duel. Allow the game through your firewall on a trusted network. Guest Wi-Fi isolation, VPNs and blocked broadcasts can prevent discovery. Two players on the same computer can use loopback. Only one waiting LAN host can use the discovery port per computer.

## Remote friends

Both players enter the **same WebSocket address** of a relay they trust. The host shares the room code after creating it. The game has no built-in hosted service. The relay forwards ordered binary packets between exactly two players per code. The game host decides the match outcome. An unclaimed code expires after ten minutes. Once either player disconnects, create a new room.

Run the relay from a checkout with the .NET 10 SDK. A standalone relay machine needs no Unity installation. Build from the repository root because the project also compiles [the game transport](../../Assets/HighNoonLink.cs).

```sh
dotnet run --project tools/HighNoonRelay -- --urls http://127.0.0.1:7777
```

For two local clients enter `ws://127.0.0.1:7777`. This example binds only to the same machine. For a remote deployment, keep this port private and put a TLS reverse proxy with WebSocket upgrades in front of it. Give players the resulting `wss://` address. Restrict access to your group, limit connection attempts and bandwidth, and use a trusted certificate. Room codes are temporary invitations. They do not authenticate identities. Transport encryption ends at the relay, so its operator can see game traffic. Direct LAN traffic is unencrypted.

## Test

Run these checks with UDP 48352 available. They start a temporary loopback relay, exercise LAN and WebSocket rooms, then exit.

```sh
dotnet run --project tools/HighNoonRelay -- --self-test
dotnet run --project tools/HighNoonRelay -- --self-test --delay-ms 50
```

To try a delayed duel, append `--delay-ms 50` to the server command above. Each direction adds approximately 50 ms, so the round trip gains about 100 ms. Frames in flight overlap. This models latency only and omits packet loss and jitter.
