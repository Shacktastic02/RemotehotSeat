# RemoteHotSeat

A Windows-to-Windows remote hot-seat gaming application.

This is a **starter scaffold**, not a working streaming application yet. It establishes the project boundaries, shared models, an input-ownership state machine, and tests. Actual networking, WebRTC media, SDL3 controller capture, and virtual gamepad output are intentionally left as clearly marked integration points.

## Projects

- `RemoteHotSeat.Host` — host-side WPF application. Eventually launches/manages the game, captures audio/video, hosts the session, and owns the virtual controller.
- `RemoteHotSeat.Client` — remote-side WPF application. Eventually joins a session, displays the stream, reads the remote controller, and sends input.
- `RemoteHotSeat.Core` — shared domain logic and session models.
- `RemoteHotSeat.Protocol` — messages exchanged between host and client.
- `RemoteHotSeat.Input` — controller normalization, ownership arbitration, and virtual-controller abstraction.
- `RemoteHotSeat.Core.Tests` — unit tests for core input ownership behavior.

## Requirements

- Windows 10/11
- .NET 10 SDK
- Visual Studio 2022 with the **.NET desktop development** workload, or the .NET CLI

The applications target Windows because they use WPF. No Docker setup is required.

## Build

From this directory:

```powershell
dotnet restore
dotnet build
dotnet test
```

Run the host or client:

```powershell
dotnet run --project src/RemoteHotSeat.Host
dotnet run --project src/RemoteHotSeat.Client
```

At this stage, each app opens a placeholder window. They do not yet connect to each other or stream a game.

## Suggested implementation order

1. Implement real local controller discovery and reading in `RemoteHotSeat.Input`.
2. Choose and validate a virtual Xbox-compatible gamepad driver; implement `IVirtualController`.
3. Connect the host and client using an authenticated session protocol.
4. Send complete controller-state snapshots over a reliable/low-latency data channel.
5. Implement video capture, hardware encoding, WebRTC transport, and remote playback.
6. Add audio capture/transport, NAT traversal, reconnection, and packaging.

## Important design rules

- The host is authoritative for session state and controller ownership.
- The game should see one virtual controller, not each player's physical controller.
- The input arbitrator accepts input only from the current owner and current ownership epoch.
- A handoff releases all buttons/axes before the new owner is allowed to send input.
- On disconnect or input timeout, neutralize the virtual controller to prevent stuck buttons.
- Treat all remote messages as untrusted input; authenticate the peer and validate message size, rate, identity, and ownership.

## Current limitations

- `InputArbitrator` is a pure in-memory component. It is not wired to a real gamepad.
- `IVirtualController` is only an interface. No driver is installed or controlled.
- Host/client windows are placeholders. There is no network listener or WebRTC implementation.
- The protocol records are DTOs (data-transfer objects), not a complete wire protocol.
- The starter uses simple JSON-friendly models. A compact binary input format can be introduced after correctness is established.
