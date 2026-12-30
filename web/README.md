# BLACK PONCHIK — browser alpha

This folder contains a separate browser-game prototype alongside the Unity project.

## Current alpha
- Three.js 3D city blockout with roads, buildings and trees.
- Third-person character and touch joystick.
- Keyboard controls (WASD / arrow keys).
- Jump, interaction prompts, one NPC, a job marker and a drivable test car.
- Mobile layout, fullscreen request and installable PWA manifest.
- Basic same-origin service-worker cache.

## Run and publish
The Three.js module is currently loaded from jsDelivr, so an internet connection is required to start the 3D scene. The GitHub Actions workflow at `.github/workflows/publish-web.yml` publishes this folder to GitHub Pages when Pages is enabled for the repository. The workflow is triggered by changes under `web/` or manually from the Actions tab.

## Known limitations
This is an early prototype, not a finished multiplayer RP game. There is no multiplayer server, account system, persistent save, authoritative vehicle physics, collision system, jobs/economy, chat or anti-cheat. The current vehicle and interactions are local demo mechanics. No paid services are required for this prototype.
