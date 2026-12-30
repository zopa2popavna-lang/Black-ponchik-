# Mobile builds

The mobile build workflow is `.github/workflows/mobile-build.yml`.

## Unity license prerequisite

The workflow uses a Unity Personal or eligible organization license file through the repository Actions secret named `UNITY_LICENSE`.

1. Activate the selected Unity Editor version on a machine where Unity Hub/Editor is installed and signed in.
2. Follow the GameCI license activation guide to obtain the license file content.
3. In this repository, open **Settings → Secrets and variables → Actions → New repository secret**.
4. Set the secret name to `UNITY_LICENSE` and paste the license file contents into the secret value. Never commit the license file or paste it into chat.

The workflow cannot compile Unity until this secret is configured.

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
