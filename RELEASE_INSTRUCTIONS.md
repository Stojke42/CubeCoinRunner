# Release Instructions

## macOS

The macOS build is:

`Releases/CubeCoinRunner-macOS.zip`

Upload this ZIP to the game page as the Mac build. On macOS, unzip it and run `CubeCoinRunner.app`.

## Windows

To create a Windows build from Unity:

1. Open Unity Hub.
2. Go to `Installs`.
3. Find Unity `2022.3.20f1`.
4. Open the install options and add `Windows Build Support (IL2CPP)`.
5. Reopen the project.
6. In Unity, go to `File > Build Settings`.
7. Select `PC, Mac & Linux Standalone`.
8. Set Target Platform to `Windows`.
9. Click `Switch Platform`.
10. Click `Build`.
11. Choose a folder such as `Builds/Windows`.
12. Zip the Windows build folder and upload that ZIP as the Windows build.

Recommended final uploads:

- `CubeCoinRunner-macOS.zip`
- `CubeCoinRunner-Windows.zip`
- WebGL build if you install WebGL Build Support
