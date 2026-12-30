# BLACK PONCHIK

A mobile role-play game project for Android and iOS, built around an open Unity foundation.

## Project direction

BLACK PONCHIK is planned as a multiplayer city role-play game with:
- character creation and profiles;
- a living city with enterable public locations;
- vehicles and driving;
- jobs, legal activities, and an in-game economy;
- housing, businesses, inventory, and clothing;
- multiplayer sessions, chat, and server-side persistence;
- touch-first mobile controls and a mobile-friendly interface.

The first development target is a stable Android build. iOS support will be validated separately through Unity's iOS build pipeline.

## Engine foundation

The candidate foundation is [SanAndreasUnity](https://github.com/in0finite/SanAndreasUnity), an open-source Unity reimplementation with multiplayer support and an Android-tested build path.

This repository is the BLACK PONCHIK project space. The upstream engine source has not yet been imported; see [ENGINE_SETUP.md](Docs/ENGINE_SETUP.md) for the exact integration status and next step.

## Important asset policy

The project will only ship assets that we created, licensed, or are otherwise permitted to redistribute. The upstream engine's MIT license applies to its code, not to third-party game assets. Original GTA assets are not included here. Do not upload copyrighted game files, extracted maps, models, textures, audio, or fonts unless redistribution is explicitly permitted.

## Development status

**Stage 0 - project setup**
- [x] Project name and target platforms defined
- [x] Candidate Unity foundation reviewed
- [x] Legal asset policy documented
- [ ] Import upstream Unity project and required submodules
- [ ] Audit mobile input, UI, and project settings
- [ ] Replace branding and build identifiers
- [ ] Establish first Android test build
- [ ] Validate iOS build pipeline

## License

Project-specific code and assets added here will receive their own license notice. Third-party components retain their original licenses. See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
