# Development status

## Implemented in the repository

- Project name: BLACK PONCHIK.
- Android-first and iOS target direction documented.
- Unity project scaffold and local player profile/save system added.
- Touch joystick, mobile action button, third-person controller, and follow camera added.
- Editor utility creates the placeholder city scene, registers it in Build Settings, and uses the Unity 6 built-in runtime font with a legacy fallback.
- Mirror Networking dependency pinned through OpenUPM in the Unity package manifest.
- KCP transport configured on UDP port 7777.
- Multiplayer manager configured for up to 16 connections and automatic dedicated-server startup in headless builds.
- Network player prefab generation, server-authoritative movement input, server-to-client transform synchronization, replicated display-name labels, four spawn positions, and a temporary Host/Client connection panel added. Re-running multiplayer setup now fills missing spawn points without replacing manually placed ones.
- Server movement commands reject non-finite values, clamp planar input, apply a minimum acceptance interval, and time out stale input.
- GitHub Actions repository-integrity workflow added to validate the Unity package manifest, required multiplayer source files, and key source safeguards. A run for the latest push has not been returned by the GitHub API, so workflow execution remains unconfirmed.
- Multiplayer setup instructions and third-party license notes added.

## Not yet verified

- Unity Package Manager resolution of Mirror.
- C# compilation in the pinned Unity editor.
- Multiplayer scene generation in Unity Editor.
- Three separate clients connecting and seeing each other move.
- GitHub Actions integrity workflow result for the latest commit.
- Linux dedicated-server build and public network reachability.
- Android build and on-device performance.
- iOS build and signing.
- Account authentication and cloud persistence.

## Next milestones

1. Open the UnityProject folder in the pinned Unity editor and resolve package/import/compiler issues.
2. Run **BLACK PONCHIK > Setup Multiplayer Prototype**.
3. Test one Host plus two Client instances on a local network.
4. Build the Linux dedicated server and deploy it only after network/security checks.
5. Add account authentication and safe server-side profile persistence.
6. Build and profile Android, then validate the iOS pipeline separately.

See [MULTIPLAYER.md](MULTIPLAYER.md) for the current network setup and limitations.


## Mobile build preparation

- Added a dedicated BLACK PONCHIK app icon source at `UnityProject/Assets/Art/AppIcon.svg`. The mobile workflow rasterizes it to a 1024x1024 PNG before Unity imports it, then applies it through Player Settings.
- Added `BlackPonchikBuildAutomation.cs` with explicit Android APK and iOS Xcode-project build entry points. The build entry points create the prototype city scene if it is missing, set the application identifier and landscape orientation, apply the icon, and fail the build if Unity reports errors.
- Added a manual GitHub Actions workflow at `.github/workflows/mobile-build.yml`. It creates an Android APK and an unsigned iOS Xcode project as separate downloadable artifacts.
- The workflow requires a valid Unity license file stored as the repository Actions secret `UNITY_LICENSE`. No license secret is available to this workflow yet, so no successful build has been produced.
- The iOS job currently exports an Xcode project, not an installable IPA. Producing a signed IPA additionally requires Apple signing assets and a macOS/Xcode archive-and-export step. Do not treat the unsigned Xcode project as an IPA.
- Neither mobile build has yet been compiled or tested. The game remains an early prototype and the current build contains the generated placeholder city, not a finished open-world RP game.
