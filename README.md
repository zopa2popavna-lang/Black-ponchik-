# BLACK PONCHIK

A mobile city role-play game for Android and iOS, with multiplayer as a core system.

## Project direction

BLACK PONCHIK is focused on everyday city role-play:
- character creation, profiles, and progression;
- a living city with public places and activities;
- vehicles, driving, parking, and transport;
- jobs, tasks, rewards, and a balanced economy;
- housing, businesses, clothing, and inventory;
- multiplayer sessions, chat, and server-side persistence;
- touch-first mobile controls and a mobile-friendly interface.

The first development target is a stable Android prototype. iOS support will be validated separately through Unity's iOS build pipeline.

## Technology

- Unity 6000.6.12f1.
- Mirror Networking for client/server networking.
- KCP transport over UDP for the multiplayer prototype.
- Dedicated-server configuration for headless builds.

Open [UnityProject](UnityProject/README.md) for setup instructions and [MULTIPLAYER.md](Docs/MULTIPLAYER.md) for networking details.

## Asset policy

Only assets created by the project or assets that are licensed for use and redistribution may be included. Do not upload copyrighted game files, extracted maps, models, textures, audio, or fonts unless redistribution is explicitly permitted.

## Development status

**Multiplayer foundation added, awaiting Unity verification.** The repository now includes a Mirror package dependency, network manager, KCP transport setup, network player prefab generator, transform synchronization, spawn points, and a temporary connection panel.

Unity compilation, three-client testing, dedicated-server deployment, and mobile builds have not yet been verified. See [BUILD_STATUS.md](Docs/BUILD_STATUS.md).

## License

Project-specific code and assets added here will receive their own license notice. Third-party components retain their original licenses. See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

## Browser prototype

A separate experimental browser build now lives in [web/](web/README.md). It contains a small 3D city blockout, a third-person character, touch controls, a fullscreen request button, and a PWA manifest. It is an early prototype, not yet connected to the multiplayer server.

The repository includes a GitHub Pages deployment workflow at [publish-web.yml](.github/workflows/publish-web.yml). The published URL will appear in the workflow deployment output after GitHub Pages is enabled for the repository and a deployment succeeds.
