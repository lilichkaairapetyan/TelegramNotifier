# Telegram Notifier (C#)

Example project (Console .NET) demonstrating how to send various Telegram message types (formatted text, photo, audio, voice, video, media group, location, contact, poll) using the `Telegram.Bot` NuGet package.

## How to run

1. Install .NET 7 SDK or newer.
2. Create a console project or use the provided files.
3. Add NuGet package:
   ```
   dotnet add package Telegram.Bot
   ```
4. Put required media files into the `files/` folder (create it).
5. Edit `appsettings.json` to set your bot token and target chat id.
6. Build and run:
   ```
   dotnet run
   ```

## Commits (intended)
See `commits.txt` for a list of staged commits that separate the implementation of each feature.
