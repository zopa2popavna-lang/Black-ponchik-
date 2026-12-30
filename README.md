# BLACK PONCHIK

A mobile multiplayer city role-play game for Android and iOS.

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

The project uses a clean Unity 6.7 LTS starter rather than importing a full game reimplementation whose broader gameplay scope does not match this non-combat city role-play direction.

Open [UnityProject](UnityProject/README.md) for setup instructions. The editor utility creates the first placeholder city scene.

## Asset policy

Only assets created by the project or assets that are licensed for use and redistribution may be included. Do not upload copyrighted game files, extracted maps, models, textures, audio, or fonts unless redistribution is explicitly permitted.

## Development status

**Stage 0 - project setup**
- [x] Project name and target platforms defined
- [x] City role-play scope documented
- [x] Third-party asset policy documented
- [x] Clean Unity project scaffold and starter scripts added
- [x] Scene-generation utility added
- [ ] Verify Unity import and C# compilation
- [ ] Generate and test the first city scene
- [ ] Add the first job and reward loop
- [ ] Establish the first Android test build
- [ ] Validate the iOS build pipeline

See [BUILD_STATUS.md](Docs/BUILD_STATUS.md) for detailed progress.

## License

Project-specific code and assets added here will receive their own license notice. Third-party components retain their original licenses. See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
