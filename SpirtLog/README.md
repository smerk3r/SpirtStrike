# SpirtLog

SpirtLog is the account and cloud-statistics service planned for SpirtStrike.

## API
- `POST /api/auth/register` — create a unique username and password.
- `POST /api/auth/login` — sign in and receive a bearer session token.
- `POST /api/auth/logout` — revoke the current session.
- `GET /api/account/me` — get the signed-in profile.
- `GET /api/account/stats` and `PUT /api/account/stats` — load/save that account's statistics.
- `GET /` — service health.

## Run locally
Install the .NET 8 SDK, then:
```powershell
dotnet run --project SpirtLog/SpirtLog.Api
```
The API listens on the local ASP.NET Core development address printed in the terminal. SQLite data is stored in `data/spirtlog.db` by default.

## Security notes
Passwords are salted and hashed with PBKDF2-HMAC-SHA256; plaintext passwords are never stored. Random session tokens are returned only at sign-in and only their SHA-256 hashes are stored. Use HTTPS in production, keep the database on persistent storage, back it up, and configure rate limiting and email-based account recovery before public launch.

## Current stage
This is the first server-side foundation. The SpirtStrike desktop sign-in screen and account-to-statistics synchronization still need to be connected to the deployed API. No public API host is configured yet, so online sign-in will not work until the service is deployed and its URL is set in the desktop app.
