# BLACK PONCHIK Multiplayer Prototype

## Current architecture

- Unity 6 project with Mirror Networking.
- KCP transport over UDP.
- Default server port: UDP 7777.
- Prototype connection limit: 16 players (the initial acceptance target is 3 simultaneous players).
- Dedicated server mode starts automatically in a headless player build.
- A temporary in-game panel supports Host and direct-IP Client connections.
- Player movement is simulated on the server; clients send planar movement input.
- The server rejects non-finite movement values, clamps input magnitude, rate-limits accepted movement commands, and stops stale input after a timeout.
- Player display names are sanitized on the server and replicated to clients as simple nameplates.
- Player transforms are replicated from server to clients with Mirror NetworkTransformReliable.

## Install / resolve packages

The Unity project uses the OpenUPM scoped registry and pins `com.mirrornetworking.mirror` to version `96.6.4` in the project manifest. Unity Package Manager resolves the dependency when the project is opened.

## Generate the multiplayer scene

1. Open `UnityProject` in the pinned Unity editor version.
2. Wait for Package Manager to finish resolving dependencies.
3. Open the `CityPrototype` scene, or run the existing city scene generator first.
4. Select **BLACK PONCHIK > Setup Multiplayer Prototype**.
5. Press Play. Use **Создать тестовый сервер** on one instance and connect other instances to that host's reachable address.

For a first internet test, the server must be hosted on a machine with a reachable public address and UDP port 7777 allowed. A local host test is not the same as a public internet deployment.

## Dedicated server

The network manager is configured with `HeadlessStartOptions.AutoStartServer`. Build the same Unity project as a Linux dedicated server and run it in headless mode. The server listens on UDP 7777.

Do not expose a server publicly until firewall rules, authentication, rate limits, and server-side validation are added and tested.

## Important prototype limitations

- This is networking scaffolding, not a finished multiplayer game.
- Movement validation is a first prototype safeguard, not production anti-cheat. It does not yet validate world collision policy, movement acceleration, teleport attempts, or gameplay-specific movement states.
- Display names are currently sourced from the local profile and sanitized for display. They are not authenticated; trusted account identity must be added before release.
- There is no matchmaking, account authentication, chat, production anti-cheat, persistence integration, or production hosting configured yet.
- Do not put Supabase secret/service-role keys in the Unity client. A separate trusted backend must mediate privileged database operations.
- The old local profile code remains unchanged and is not yet synchronized to other players.

## Acceptance test

- One host and two remote clients can enter the same test city.
- Each player sees the other two player avatars move, with their display names above them.
- Client movement requests are validated and applied by the server, not directly by the owning client.
- A client disconnect does not stop the dedicated server.
- Server accepts no more than the configured maximum connections.
