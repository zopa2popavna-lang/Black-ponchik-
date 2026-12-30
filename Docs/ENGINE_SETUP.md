# Unity foundation and integration plan

## Decision

Use a clean Unity project as the base for BLACK PONCHIK rather than importing a full game reimplementation whose wider gameplay scope does not match this project's non-combat city role-play direction.

An earlier candidate was reviewed:
- Project: SanAndreasUnity
- Repository: https://github.com/in0finite/SanAndreasUnity
- Unity version shown in its project settings: `2020.3.26f1`
- Its README describes multiplayer and Android support.

It is **not imported** into this repository.

## First Unity project setup

Create a clean Unity 3D project with:
- a mobile-friendly render pipeline and quality settings;
- one bootstrap scene and one test city scene;
- a touch-first input layer;
- a simple third-person character controller;
- a vehicle driving prototype;
- UI scaling for phone and tablet aspect ratios;
- a data layer for player profiles, jobs, inventory, and currency.

Keep the first playable build small. A compact test block with one character, one vehicle, one job, and a saved profile is more useful than a giant empty map.

## Planned implementation order

1. Project settings, folders, and scene loading.
2. Character controller and camera.
3. Mobile joystick and action buttons.
4. Vehicle entry, driving, and parking.
5. City block, public interiors, and navigation.
6. Job tasks, rewards, and economy.
7. Profile, inventory, clothing, and housing.
8. Multiplayer identity, chat, and persistence.
9. Android performance and build pipeline.
10. iOS build validation.

## Platform notes

Android is the first target. iOS builds require Unity's iOS toolchain and a supported macOS/Xcode build environment. Do not promise an IPA until an actual build has succeeded.

## Assets and licensing

Use original or properly licensed assets only. Keep third-party notices with any imported package. Do not include copyrighted game archives or extracted game content.
