# Panda Player

Panda Player is a Windows music player for people who keep their albums in folders. Open a disc to see its cover, tracks, ratings and play history together. Play it in order, queue several discs, or let the playlist adviser suggest what to hear next.

![Panda Player showing the cover and two tracks of a disc in the sample library](docs/library.png)

## Try the sample library

Use **64-bit Windows** and the **.NET 10 SDK**. Run the following in PowerShell from the repository root. It builds the player and copies the [integration test library](tests/PandaPlayer.Services.IntegrationTests) into a new temporary directory. The demo has its own SQLite database and music files.

```powershell
$demo = Join-Path $env:TEMP "PandaPlayer-$(New-Guid)"
$sample = 'tests/PandaPlayer.Services.IntegrationTests'
dotnet publish src/PandaPlayer/PandaPlayer.csproj -c Release -o "$demo/App"

Copy-Item "$sample/TestDatabase.db" "$demo/Library.db"
Copy-Item "$sample/Content" "$demo/Music" -Recurse
New-Item -ItemType Directory "$demo/Workshop" | Out-Null

@{
    connectionStrings = @{ pandaPlayerDb = "Data Source=$demo/Library.db;Foreign Keys=True;" }
    localDb = @{ dataStorage = @{ root = "$demo/Music" } }
    discAdder = @{ workshopStoragePath = "$demo/Workshop" }
    lastFmClient = @{ sessionKey = '' }
} | ConvertTo-Json -Depth 3 | Set-Content "$demo/App/conf/90-DebugSettings.json" -Encoding utf8

Start-Process "$demo/App/PandaPlayer.exe" -WorkingDirectory "$demo/App"
```

1. In **Library Content**, double-click **Belarusian**, then **Neuro Dubel**.
2. Select the disc starting with **2010** to see the two short tracks pictured above. Right-click the disc and choose **Play Disc** or **Add To Playlist**.
3. Click **%** in the toolbar to see listening totals, the share of songs you haven't heard or rated, and how many discs are missing covers.

<img src="docs/statistics.png" width="267" alt="Library statistics for the sample collection, with two discs and three songs">

## Start your own library

Close the player and copy `$demo/App` to a permanent location. Create an empty SQLite database and run [CreateDatabase.sql](src/PandaPlayer.Dal.LocalDb/CreateDatabase.sql) once to set up the tables and root folder.

In the new copy of `App/conf/90-DebugSettings.json`, replace the three demo paths below. Use forward slashes in Windows paths, as in `D:/Music`. Leave `lastFmClient.sessionKey` empty to keep Last.fm scrobbling off.

| Setting | Purpose |
| --- | --- |
| `connectionStrings.pandaPlayerDb` | SQLite connection string pointing to the new database |
| `localDb.dataStorage.root` | The directory where Panda Player stores your library |
| `discAdder.workshopStoragePath` | A separate staging directory for incoming discs |

**The importer selects Delete Source Content by default.** Stage copies of your files and clear that checkbox if you want to keep the staged files after import.

Put each disc in its own folder under the staging directory, for example `Artist/2024 - Album/01 - Track.mp3`. Click **+** (**Add new discs**) and review the artist, year, disc title and track numbers inferred from the names before importing.

[Changelog](CHANGELOG.md) · [MIT license](LICENSE.txt)
