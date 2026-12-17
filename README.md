# PasteBin

Small "copy and paste" solution, for small private usage, Support text and/or image. Looks like to Pastebin.

In some cases probably you don't want to share some your local things with everyone. So you need to use your local instance.

It is acceptable for small developer group or where you like.

Live instance: <https://paste.freeze.pp.ua/>

## Running

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (LTS), [Node.js](https://nodejs.org/) (to build the TypeScript client) and SQL Server (LocalDB works).

The client is TypeScript in `pasteBin/ClientApp` (Quill editor, bundled by esbuild into `pasteBin/wwwroot/dist`). `dotnet build` and `dotnet publish` run them automatically: `npm ci` when `package.json` or `package-lock.json` changed since the last install, `npm run build` when anything in `ClientApp` changed.

While working on the client, run `npm run watch` in `pasteBin/ClientApp` to rebuild the bundle on every save (then just reload the browser). The watcher only bundles; type errors are reported by your editor and by the next `dotnet build`.

1. Set the `db` connection string. Keep real credentials out of `appsettings.json`, for example with user secrets:

   ```
   dotnet user-secrets --project pasteBin set "ConnectionStrings:db" "Server=(localdb)\MSSQLLocalDB;Database=pasteBin;Trusted_Connection=True"
   ```

2. Create the database (new installs only):

   ```
   dotnet tool restore
   dotnet ef database update --project pasteBin
   ```

3. Run: `dotnet run --project pasteBin`

### Upgrading an existing database (created by the old .NET Framework / EF6 version)

The original table is unchanged, so no data migration is needed. First tell EF Core the baseline is already applied:

```sql
IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId]));
INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261210143134_Initial', N'10.0.16');
```

Then run `dotnet ef database update --project pasteBin` to apply the later migrations (e.g. the paste expiration column). Existing pastes get no expiry date and are kept.

## Light / dark theme

The sun/moon button in the header switches between the light and dark theme; the choice is remembered in the browser (default: light). A paste is saved with the theme it was written in and always opens in that theme. Pastes made before this feature open in the light theme.

## Paste expiration

When publishing, choose how long the paste is kept: 1 hour (default), 1 day, 1 week, 1 month or 1 year. From the moment it expires, a paste's link shows "This paste does not exist or has expired". Expired pastes are deleted from the database once a day at midnight, server time (`ExpiredPasteCleanup:RunAt` in `appsettings.json`, e.g. `"03:00:00"`).

If you host in IIS, set the application pool to *Always Running* (Start Mode) with *Idle Time-out* 0: otherwise IIS stops an idle app and the midnight cleanup does not run.

To host in IIS, install the ASP.NET Core 10 Hosting Bundle on the server.
