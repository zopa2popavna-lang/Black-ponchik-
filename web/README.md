# Browser prototype

This is an experimental browser-based direction for BLACK PONCHIK, alongside the Unity project.

## Run locally
Open `index.html` through a local HTTP server. The Three.js module is loaded from jsDelivr, so the first launch needs internet access.

## Publish with GitHub Pages
1. Open repository Settings → Pages.
2. Under Build and deployment choose Deploy from a branch.
3. Select branch `main`, folder `/ (root)`, then Save.
4. Wait for the published Pages URL. Open it in Chrome on Android.

## Mobile fullscreen and install
The in-game fullscreen button requests the browser Fullscreen API. Browser policies require a user gesture and support varies. The web manifest requests standalone display when installed as a PWA. In Chrome Android use the browser menu → Install app / Add to Home screen.

## Current prototype limits
- 3D city blockout, third-person follow camera, touch joystick, jump, action button, and menu only.
- No multiplayer server, authentication, persistence, vehicles, jobs, economy, or finished city content yet.
- Three.js is loaded from a CDN. The service worker caches same-origin files; it does not bundle the Three.js CDN module.
- This is not a production-ready game and does not replace the Unity project yet.
