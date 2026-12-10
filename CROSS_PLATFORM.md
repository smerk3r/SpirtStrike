# SpirtStrike cross-platform builds

SpirtStrike now has a cross-platform Avalonia desktop client in `SpirtStrike.CrossPlatform`.

## Supported build targets

- Windows 10/11 x64
- Linux x64
- macOS Intel x64
- macOS Apple Silicon (ARM64)

GitHub Actions publishes one downloadable artifact per target. Create a version tag such as `v1.1.0` to attach platform archives to a GitHub Release.

## Local build

Install the .NET 8 SDK, then run:

```bash
dotnet restore SpirtStrike.CrossPlatform/SpirtStrike.CrossPlatform.csproj
dotnet run --project SpirtStrike.CrossPlatform/SpirtStrike.CrossPlatform.csproj
```

## Account storage

The cross-platform client stores local account records in the user's application data directory. Passwords are stored as salted PBKDF2-HMAC-SHA256 hashes, never as plain text.

The current registration is local to one device. Shared online accounts, friend lists and cross-device rank synchronization require deploying SpirtLog and connecting the client to its API. Those features are not represented as online-ready yet.
