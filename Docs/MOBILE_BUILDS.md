# Mobile builds

The mobile build workflow is `.github/workflows/mobile-build.yml`.

## Important: license setup and phone-only development

The project is stored in GitHub and the build machine is cloud-hosted, but Unity still requires a valid Unity license to compile the project.

For a Unity Personal account, GameCI's documented setup requires a one-time activation through Unity Hub to create a `.ulf` license file. The GitHub workflow then needs three repository secrets:

- `UNITY_LICENSE` — full contents of the Unity `.ulf` license file.
- `UNITY_EMAIL` — email address of the Unity account.
- `UNITY_PASSWORD` — password for that Unity account.

**A phone browser alone cannot create the Personal `.ulf` file.** Do not paste passwords or license contents into this chat, and do not commit them to the repository. If the user has no access to any computer with Unity Hub, the current GitHub Actions route is blocked at license activation. Do not start a build until all three secrets exist.

An alternative worth investigating is Unity Build Automation in the Unity Dashboard. It builds from a connected Git repository in Unity's cloud, but it is part of Unity DevOps and may require a subscription or usage billing. Check the account's plan and pricing before enabling anything; do not activate paid services without the user's explicit approval.

## Add the GitHub secrets

In the repository, open **Settings → Secrets and variables → Actions** and create these three secrets one at a time. Never send their values to ChatGPT or place them in source files.

The workflow checks that all three secrets exist before starting Unity, so a missing secret fails quickly instead of wasting a long build job.

## Run the workflow

1. Open the repository's **Actions** tab.
2. Select **Build BLACK PONCHIK mobile prototypes**.
3. Choose **Run workflow** on the `main` branch.
4. When it finishes, open the run and download the Android APK and iOS Xcode project artifacts.

## What the outputs mean

- **Android:** `BLACK-PONCHIK-Android-APK` is an installable test APK. It is an early prototype build, not a finished RP game.
- **iOS:** `BLACK-PONCHIK-iOS-Xcode-Project` is an unsigned Xcode project, not an IPA. Turning it into an installable IPA requires macOS with Xcode plus valid Apple signing credentials and a provisioning profile. Do not store Apple private keys or certificates in the repository.

## App icon

The source artwork is `UnityProject/Assets/Art/AppIcon.svg`. The workflow rasterizes it to a 1024×1024 PNG and the Unity build script assigns the image to the platform icon slots before building.
