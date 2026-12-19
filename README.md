# PasteBin

Self-hosted paste service built on .NET 10, TypeScript, and SQL Server. Ideal for developers and small teams sharing formatted notes, code snippets, and inline screenshots privately.

**Live Demo:** <https://paste.freeze.pp.ua/>

| Light Theme | Dark Theme |
| --- | --- |
| ![Light theme](.github/assets/preview-light.jpg) | ![Dark theme](.github/assets/preview-dark.jpg) |

## Features

- **Rich Editor & Screenshots:** Built around Quill to combine formatted text, code blocks, and pasted images in one entry.
- **Persistent Paste Themes:** Switch between light and dark modes in the header; each paste saves its creation theme for every viewer.
- **Auto-Expiration & Cleanup:** Set retention from 1 hour to 1 year, with a background worker purging expired entries daily.
- **Integrated Asset Pipeline:** MSBuild triggers `npm ci` and esbuild bundling automatically during build and publish.

## Stack

- **Backend:** ASP.NET Core (.NET 10), Entity Framework Core, `BackgroundService`
- **Frontend:** TypeScript, Quill, esbuild
- **Database:** SQL Server / LocalDB
- **Hosting:** Windows IIS with ASP.NET Core Hosting Bundle

## Setup

### Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js](https://nodejs.org/)
- SQL Server or LocalDB

### Local Run

1. Store your database connection string via User Secrets:

   ```bash
   dotnet user-secrets --project pasteBin set "ConnectionStrings:db" "Server=(localdb)\MSSQLLocalDB;Database=pasteBin;Trusted_Connection=True"
   ```

2. Restore tools and apply EF Core migrations:

   ```bash
   dotnet tool restore
   dotnet ef database update --project pasteBin
   ```

3. Start the app:

   ```bash
   dotnet run --project pasteBin
   ```

### Client Watch Mode

Frontend sources live in `pasteBin/ClientApp` and bundle into `pasteBin/wwwroot/dist`. Run `npm run watch` inside `pasteBin/ClientApp` for live rebuilds during UI work.

## IIS Deployment

1. Install the ASP.NET Core 10 Hosting Bundle on Windows Server.
2. Set the daily cleanup time in `appsettings.json`:

   ```json
   "ExpiredPasteCleanup": {
     "RunAt": "03:00:00"
   }
   ```

3. In IIS Manager, configure the Application Pool with **Start Mode** set to `AlwaysRunning` and **Idle Time-out** set to `0` so the background cleanup task stays active.
