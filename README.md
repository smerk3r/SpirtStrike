# SpirtStrike

SpirtStrike includes a Windows reaction-training desktop app and a separate cross-platform Godot 4 3D arena prototype.

## 3D Game
- Godot project: `SpirtStrike.Game/`
- First-person movement, two procedural blockout maps (Railyard and Warehouse), collectible objectives, score and timer.
- Build workflow: **Build SpirtStrike 3D Game** exports Windows (`SpirtStrike-Setup.exe`), Linux (`SpirtStrike-Linux-x64.tar.gz`) and macOS (`SpirtStrike-macOS.zip`).
- The 3D game is an early prototype; original art, animation, audio, more maps and online co-op are still in development.

## Windows training app

## Features
- Reaction-time training with false-start detection.
- Visual scan training mode.
- Local statistics: last result, personal best, average, and completed rounds.
- Statistics are stored in the current Windows user's Local AppData folder.
- Dark esports-inspired interface.
- Self-contained Windows x64 build.
- Inno Setup installer with per-user / all-users installation mode, Start Menu entry, optional desktop shortcut, and Windows Apps & Features uninstaller registration.

## Build locally
1. Install the .NET 8 SDK on Windows.
2. Run:
   `dotnet publish SpirtStrike/SpirtStrike.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish`
3. Install Inno Setup 6.
4. Generate `Assets/spirtstrike.ico` (the GitHub Actions workflow creates this automatically).
5. Compile `installer/SpirtStrike.iss` with Inno Setup.

## GitHub Actions
Push to `main` or run **Build SpirtStrike for Windows** manually. The workflow uploads `SpirtStrike-Setup.exe` as an Actions artifact. Create a tag such as `v1.0.0` to publish a GitHub Release.

## Requirements
Windows 10/11, x64.