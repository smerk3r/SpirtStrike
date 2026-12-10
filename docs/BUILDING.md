# Building SpirtStrike

The supported CI build runs on GitHub Actions using Windows Server, .NET 8 and Inno Setup 6.

Run the **Build SpirtStrike for Windows** workflow manually from the Actions tab. On success, download the `SpirtStrike-Windows-Setup` artifact. The installer supports per-user or all-users installation, optional desktop shortcut, Start Menu shortcut and a Windows uninstall entry.

For local development, open `SpirtStrike/SpirtStrike.csproj` in Visual Studio 2022 with the .NET desktop development workload.