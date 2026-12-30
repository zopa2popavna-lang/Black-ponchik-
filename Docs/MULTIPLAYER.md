# BLACK PONCHIK Multiplayer Prototype

## Current architecture

- Unity 6 project with Mirror Networking.
- KCP transport over UDP.
- Default server port: UDP 7777.
- Prototype connection limit: 16 players (the initial acceptance target is 3 simultaneous players).
- Dedicated server mode starts automatically in a headless player build.
- A temporary in-game panel supports Host and direct-IP Client connections.
- Player transforms are synchronized with Mirror NetworkTransformReliable.

## Install / resolve packages

The Unity project uses the OpenUPM scoped registry for the pinned Mirror package version. Unity Package Manager resolves it from the project manifest when the project is opened. Git must be installed if a Git-based package is used; this project currently uses the registry dependency.

## Generate the multiplayer scene

1. Open `UnityProject` in the pinned Unity editor version.
2. Wait for Package Manager to finish resolving dependencies.
3. Open the `CityPrototype` scene, or run the existing city scene generator first.
4. Select **BLACK PONCHIK > Setup Multiplayer Prototype**.
5. Press Play. Use **Создать тестовый сервер** on one instance and connect other instances to that host's reachable address.

For a first internet test, the server must be hosted on a machine with a reachable public address and UDP port 7777 allowed. A local host test is not the same as a public internet deployment.

## Dedicated server

The network manager is configured with `HeadlessStartOptions.AutoStartServer`. Build the same Unity project as a Linux dedicated server and run it in headless mode. The server listens on UDP 7777.

Do not expose a server publicly until firewall rules, authentication, rate limits, and server-side validation are added.

## Important prototype limitations

- This is networking scaffolding, not a finished multiplayer game.
- Movement currently uses client authority for the first connectivity prototype. It is not cheat-resistant and must be replaced with server-authoritative movement before public gameplay.
- There is no matchmaking, account authentication, chat, anti-cheat, persistence integration, or production hosting configured yet.
- Do not put Supabase secret/service-role keys in the Unity client. A separate trusted backend must mediate privileged database operations.
- The old local profile code remains unchanged and is not yet synchronized to other players.

## Acceptance test

- One host and two remote clients can enter the same test city.
- Each player sees the other two player avatars move.
- A client disconnect does not stop the dedicated server.
- Server accepts no more than the configured maximum connections.
