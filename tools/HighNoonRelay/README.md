# High Noon rooms

Use matching builds on both computers. Clients using protocol 2 check the fixed timestep and combat tuning before either player can ready up. They cannot play against 0.2.0 clients. The relay forwards either version's game handshake without interpreting it.

## Online rooms

High Noon connects to the [Netcup relay](../../deploy/k8s/README.md) at `wss://hs-relay.outofstack.dev` by default. Select **Host a Room** and share the six-character code privately. Your friend enters it and selects **Join**. The host sets the equipment for both players. An unclaimed code expires after ten minutes. Once either player disconnects, create a new room.

The relay forwards ordered binary packets between exactly two players per code. Room codes are temporary invitations and do not authenticate identities. Transport encryption ends at the relay, so its operator can see game traffic.

## Development relay

Run the relay from a checkout with the .NET 10 SDK. A standalone relay machine needs no Unity installation. Build from the repository root because the project also compiles [the game transport](../../Assets/HighNoonLink.cs).

```sh
dotnet run --project tools/HighNoonRelay -- --urls http://127.0.0.1:7777
```

For two local clients, set `HALFSTEP_RELAY=ws://127.0.0.1:7777` in the environment of both processes before launching the game or Editor. Plain `ws://` works only on loopback. For a remote test relay, keep the port private behind a TLS reverse proxy with WebSocket upgrades and set the same trusted `wss://` URL for both clients. Unset the variable or leave it blank to restore the hosted default.

## Service limits

- One process holds up to 128 rooms in memory. Restarting it closes all rooms. A host leaving before pairing frees the invitation. An expired host sees an expiry message. A guest with an expired or unknown code should ask for a new one.
- Each source IP gets eight concurrent requests, including upgraded connections, and a burst of 24 attempts. One attempt replenishes every 2.5 seconds. Multiple players behind the same NAT share the allowance.
- Forwarded client addresses are ignored by default. Use `--loopback-proxy true` for a local proxy or `HIGHNOON_TRUSTED_PROXY_CIDR` for a restricted proxy network. Only the last `X-Forwarded-For` entry from a trusted source counts. Restrict network access to the proxy before enabling forwarding.
- Each sender gets 64 KiB per second, charging at least 512 bytes per message. That allows 128 small messages per refill at the normal 50 Hz input rate. Exceeding the budget closes the pair. The initial greeting has a five-second deadline. A paired connection must keep sending within twelve seconds.
- Keep invite codes, names and payloads out of logs. Hosting request diagnostics are suppressed. Apply the same policy at the proxy.

## Test

These checks start a temporary loopback relay, exercise WebSocket rooms, then exit.

```sh
dotnet run --project tools/HighNoonRelay -- --self-test
dotnet run --project tools/HighNoonRelay -- --self-test --delay-ms 50
```

The self-test also checks expired and duplicate codes, cancelled hosts, third players, malformed frames, traffic limits and repeated join attempts. It shortens invitation lifetime to two seconds inside the test process.

To try a delayed duel, append `--delay-ms 50` to the server command above. Each direction adds approximately 50 ms, so the round trip gains about 100 ms. Frames in flight overlap. This models latency only and omits packet loss and jitter.

Run [HighNoonChecks](../../Assets/Tests/HighNoonChecks.cs) in EditMode for seeded jitter and interruption scenarios. Test output reports confirmed stalls, guest confirmation delay and refused submissions. Each shooter must match offline movement and firing times. For a muted Unity smoke test, open a fresh loadout in Play mode and run `unity command script eval --file tools/check-high-noon.cs`.
