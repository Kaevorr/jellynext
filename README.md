<div align="center">
  <img src="images/jellynext_logo_full.png" alt="JellyNext Logo" width="600"/>

  <h3>Trakt-Powered Discovery for Jellyfin</h3>

  <p>
    <a href="#features">Features</a> •
    <a href="#installation">Installation</a> •
    <a href="#setup">Setup</a> •
    <a href="#usage">Usage</a> •
    <a href="WEBHOOK.md">Webhook Guide</a> •
    <a href="#development">Development</a>
  </p>
</div>

---

## Overview

JellyNext brings Trakt-powered content discovery directly into your Jellyfin library. Each user can link their own Trakt account to get personalized recommendations and next season notifications through dedicated virtual libraries, with automatic one-click downloads via Radarr/Sonarr integration.

### Compatibility with Official Trakt Plugin

JellyNext is designed to work alongside the [official Jellyfin Trakt plugin](https://github.com/jellyfin/jellyfin-plugin-trakt). However, you **must exclude JellyNext virtual libraries** from the official Trakt plugin to prevent unwanted scrobbling and updates to your Trakt account.

**Important Configuration:**
- In the official Trakt plugin settings, exclude these libraries:
  - `Trakt Movie Recommendations`
  - `Trakt Show Recommendations`
  - `Trakt Next Seasons`
  - `Trending Movies` (if enabled)
- This prevents playback attempts on virtual items from being marked as "watched" on Trakt
- Your real media libraries can still sync normally with the official plugin

## Features

### 🎯 Per-User Trakt Integration
- **OAuth 2.0 Device Flow**: Each Jellyfin user links their own Trakt account securely
- **Automatic Token Refresh**: Tokens refresh automatically before expiration (75% safety buffer)
- **Per-User Settings**: Granular control over what content to sync (movie recommendations, show recommendations, next seasons)
- **Privacy-Focused**: Each user's recommendations are based on their own Trakt watch history

### 📚 Virtual Libraries
**Per-User Libraries:**
- **Trakt Movie Recommendations**: Personalized movie suggestions based on your Trakt history
- **Trakt Show Recommendations**: TV show suggestions (configurable to show only season 1 or all seasons)
- **Trakt Next Seasons**: Smart notifications for the immediate next unwatched season of shows you're following

**Global Libraries (shared across all users):**
- **Trending Movies**: Current trending movies on Trakt (non-personalized)

Features:
- Automatic sync on configurable interval (default: 6 hours)
- Smart filtering: exclude already collected items, optionally exclude watchlisted items
- Configurable limits: 1-100 items per recommendation type
- Ended/canceled shows cache (reduces API calls for shows that won't get new seasons)
- iOS/tvOS compatible (uses FFprobe-compatible dummy video files)

### ⬇️ Intelligent Download System
- **One-Click Downloads**: Click "Play" on any virtual library item to trigger download
- **Watchlist Sync**: Automatically add Trakt watchlisted movies/shows to your download system (Radarr/Sonarr/Jellyseerr)
- **Three Integration Modes**:
  - **Native**: Direct Radarr/Sonarr API integration (default)
  - **Jellyseerr**: Route all requests through Jellyseerr for centralized management and approval workflows
  - **Webhooks**: Custom HTTP webhooks for external integrations ([see webhook guide](WEBHOOK.md))
- **Automatic User Import**: Jellyseerr mode auto-imports Jellyfin users with request-only permissions
- **Per-Season TV Downloads**: Downloads only the specific season you want, not the entire series
- **Anime Support**: Automatically detects anime (via Trakt genres) and routes to separate folder/profile
- **Playback Prevention**: Clears playback state to prevent marking virtual items as "watched"
- **Works Everywhere**: All Jellyfin clients (Web, iOS, Android, TV apps)

### 🎨 Native Jellyfin Integration
- **Standard Metadata**: Uses Jellyfin's built-in TMDB/TVDB metadata providers (no separate API key needed)
- **Native Resolution**: Virtual libraries use standard .strm file naming conventions (`[tmdbid-X]`, `[tvdbid-X]`)
- **Seamless UI**: Virtual content appears alongside your real library with full metadata and artwork

## Installation

### Prerequisites
- **Jellyfin Server 12.4** (plugin ABI 12.4.0)
- **.NET 10 Runtime** (included with Jellyfin's self-contained packages)
- **Trakt account** for personalized recommendations, next seasons, and watchlist sync. Movie Discovery uses a local IMDb snapshot and does not require linking a Trakt account.
- **(Optional) Download Integration** - Choose one:
  - **Radarr/Sonarr** for direct integration
  - **Jellyseerr** for centralized request management with approval workflows

### Install from Repository

1. **Add Plugin Repository to Jellyfin**
   - Go to **Dashboard → Plugins → Manage Repositories** and add a repository.
   - Use the JellyNext release catalog: `https://github.com/Kaevorr/jellynext/releases/latest/download/manifest.json`. Direct catalog: `https://raw.githubusercontent.com/Kaevorr/jellynext/jellynext-catalog/manifest.json`
   - Click **Save**

2. **Install JellyNext Plugin**
   - Return to **Dashboard → Plugins** and select **Available**.
   - Find **"JellyNext"** in the list
   - Click **Install**
   - Restart Jellyfin when prompted

3. **Verify Installation**
   - After restart, go to: **Dashboard → Plugins**
   - **JellyNext** should appear in your installed plugins list

### Manual Installation

1. **Download the Plugin**
   - Download [jellynext-v1.12.1.0.zip](https://github.com/Kaevorr/jellynext/releases/download/v1.12.1.0/jellynext-v1.12.1.0.zip) or build the package below.

2. **Extract to Jellyfin Plugins Directory**
   - **Linux**: `/var/lib/jellyfin/plugins/JellyNext_1.12.1.0/`
   - **Windows**: `plugins\JellyNext_1.12.1.0\` under the server's data directory
   - **Docker**: `/config/plugins/JellyNext_1.12.1.0/`

   For a custom installation, use the `plugins` folder under Jellyfin's configured data directory. Keep the existing JellyNext configuration and virtual library data when upgrading.

3. **Restart Jellyfin**
   - Restart your Jellyfin server completely
   - Verify installation: **Dashboard → Plugins → JellyNext** should appear

## Setup

### Discovery inside Movies and Shows

On Jellyfin Web 12.4, JellyNext adds **Movie Discovery** and **Show Discovery** to your existing libraries. Movie Discovery opens on popular picks grouped into alphabetical genres. Picks have an IMDb rating of at least 6.5 and at least 1,000 votes. Each genre displays up to 96 picks ordered by vote count, then rating. Select **Full catalog** for title A–Z, or search by title and/or release year. Search includes the full catalog and retains the selected genre. Show Discovery uses personalized results when available and falls back to the public Trakt show catalog.

1. Install [JavaScript Injector](https://github.com/n00bcodr/Jellyfin-JavaScript-Injector) and restart Jellyfin. JellyNext registers its script automatically.
2. Set up the movie snapshot below. Then refresh Jellyfin Web and open your Movies library.
3. Open your Shows library to browse TV titles. To use personalized show recommendations, link your Trakt account, enable show recommendations, and run **Dashboard → Scheduled Tasks → JellyNext → Sync Trakt Content**.
4. Click a title to open its details. **Download & Watch** requests the movie or selected season and starts playback after Jellyfin imports playable media. Keep the popup open in the active tab for automatic playback. **Download** requests the same media without starting playback. A title already in your library has a **Watch** button.
5. The popup shows progress from Radarr for a movie and Sonarr for the selected season. A percentage appears while the queue reports transferred bytes. At 100% the download is complete and Jellyfin may still be waiting for import. For **Jellyseerr** or **Webhook** requests, enter the URL and API key for the same Radarr or Sonarr instance under **Downloads**. You can enter these fields in **Native** mode, then select your request provider before saving.
   While a request popup is tracking the download, JellyNext queues **Scan Media Library** when Radarr or Sonarr confirms the import and the title still needs indexing. The Jellyfin library must include the import folder. Scan time depends on the library and the server.
6. To grant an unlinked account permission to request catalog titles, select it under **General → Additional users allowed to download from Discovery**. Administrators and users with linked recommendations for the media type can request automatically.

The in-library rows work in Jellyfin Web and clients that load your server's web interface. Other clients can use the separate virtual libraries described below.

The [styling reference](STYLING.md) lists the exact CSS selectors, variables, and combined-view hooks. Jellyfin Cinematic's **Movies & Shows** page uses both rows on **All** and one row on **Movies** or **Shows**.

#### Movie catalog setup and coverage

1. On a personal, non-commercial Jellyfin server, enable **Download the IMDb movie catalog automatically** under **Dashboard → Plugins → JellyNext → Settings → General** and save. [IMDb dataset terms](https://help.imdb.com/article/imdb/general-information/can-i-use-imdb-data-in-my-software/G5JTRESSHJBBHTGX)
2. Open Movie Discovery. JellyNext downloads the title snapshot and ratings directly from IMDb and stores them in the server's plugin data folder. It reuses existing cached files. The initial transfer may take a few minutes.
3. After a server restart, the first visit refreshes a snapshot older than seven days. If the refresh fails, JellyNext uses the last valid file. Pages stay in a fixed order until restart.

The catalog includes distinct non-adult `movie` entries. Entries without a genre appear under **Uncategorized**. Search matches primary and original titles. Movie Discovery loads posters for visible cards on genre shelves and **See all** pages. JellyNext looks up artwork by IMDb ID in Trakt, with Radarr as a fallback when configured. Titles without provider artwork keep the placeholder. Opening a card loads its descriptions and playback availability. Local Jellyfin playback can work from the IMDb ID alone. [IMDb snapshot schema](https://data.imdb.com/non-commercial-datasets/)

Configure your request provider under **Downloads**. Radarr and Jellyseerr require a TMDB match. JellyNext tries Trakt first and can also look up the IMDb ID in your configured Radarr instance. Webhooks can use `{imdbId}` even when `{tmdbId}` is empty. Use a webhook endpoint that accepts IMDb IDs for these titles. JellyNext’s existing request permissions still apply.

Trakt documents filters for ranked feeds and relevance sorting for title search. It has no documented endpoint for a complete A–Z movie catalog. Its movie updates endpoint documents a 30-day window and a 100-row page limit. In a live check using JellyNext’s API credentials, Popular returned 492 titles and title search for “love” returned 50 results, even when asked for 250. [Trakt movie contract](https://github.com/trakt/trakt-api/blob/master/projects/api/src/contracts/movies/index.ts) · [Trakt search contract](https://github.com/trakt/trakt-api/blob/master/projects/api/src/contracts/search/index.ts) · [Trakt API reference](https://trakt.docs.apiary.io/reference/sync)

To test the index locally, run `dotnet run --project tests/MovieCatalog`. Pass a path to the official gzip file after `--` to check a full snapshot. Add `--automatic` to the isolated-server test to exercise the official title and ratings downloads. To test Jellyfin permissions and endpoints, point `python tests/verify_movie_discovery.py --data <server-data-directory>` at a freshly started, isolated Jellyfin 12.4 server running JellyNext and without a movie snapshot. Set `JELLYNEXT_TEST_USER` and `JELLYNEXT_TEST_PASSWORD` to the local test admin’s credentials. Add `--browser` with Python Playwright and Chrome installed to check the popup and genre navigation. Pass `--theme <Jellyfin-Cinematic-checkout>` to test with the Cinematic theme.

### Step 1: Link Trakt Account (Per-User)

Each Jellyfin user must link their own Trakt account for personalized recommendations.

Open **Dashboard → Plugins → JellyNext → Settings**.

#### Authorization Process

1. **Start Authorization**
   - Select a Jellyfin user from the dropdown
   - Click **"Authorize Trakt"** button

2. **Device Code Appears**
   - A code like `ABC12345` will be displayed
   - An activation URL will also be shown: [trakt.tv/activate](https://trakt.tv/activate)

3. **Activate on Trakt**
   - On any device, visit: [trakt.tv/activate](https://trakt.tv/activate)
   - Log into your Trakt account (or create one)
   - Enter the device code shown in Jellyfin
   - Authorize the application

4. **Verification**
   - The Jellyfin page will automatically poll for authorization
   - Once successful, status changes to: **🟢 Authorized**
   - You can now configure per-user sync settings

#### Per-User Sync Settings

After authorization, configure what to sync for each user:

1. **Select authorized user** from dropdown
2. Click **"User Settings"** to expand options

**Content Sync Options:**
- ☑️ **Sync Movie Recommendations**: Enable Trakt Movie Recommendations library
- ☑️ **Sync Show Recommendations**: Enable Trakt Show Recommendations library
- ☑️ **Sync Next Seasons**: Enable Trakt Next Seasons library

**Watchlist Sync Options:**
- ☐ **Sync Watchlist Movies**: Automatically add watchlisted movies to your download system
- ☐ **Sync Watchlist Shows**: Automatically add watchlisted shows to your download system

**Recommendation Limits:**
- **Movie Recommendations Limit**: Number of movie recommendations to fetch (1-100, default: 50)
- **Show Recommendations Limit**: Number of show recommendations to fetch (1-100, default: 50)

**Filtering Options:**
- ☑️ **Ignore Collected Items**: Exclude movies/shows already in your Trakt collection (recommended)
- ☐ **Ignore Watchlisted Items**: Exclude items on your Trakt watchlist (if you don't want to download them yet)

**Performance Options:**
- ☑️ **Limit Shows to Season 1**: Only create stubs for season 1 of recommended shows (faster Jellyfin library scans, recommended)

**Debugging:**
- ☐ **Extra Logging**: Enable verbose logging for this user (for troubleshooting)

Click **Save** after making changes.

### Step 2: Add Virtual Libraries to Jellyfin

For the separate virtual-library view, create Jellyfin libraries pointing to the generated folders for each user. You can skip this step when you only want the in-library discovery rows in Jellyfin Web.

**Go to**: Dashboard → Libraries → Add Media Library

**Create three libraries** with these exact settings:

#### Library 1: Trakt Movie Recommendations
- Content type: `Movies`
- Display name: `Trakt Movie Recommendations` (or your choice)
- Folder: `<jellynext-virtual>/[user-id]/movies_recommendations/`
- Metadata language: Your preference
- Country: Your preference

#### Library 2: Trakt Show Recommendations
- Content type: `Shows`
- Display name: `Trakt Show Recommendations` (or your choice)
- Folder: `<jellynext-virtual>/[user-id]/shows_recommendations/`
- Metadata language: Your preference
- Country: Your preference

#### Library 3: Trakt Next Seasons
- Content type: `Shows`
- Display name: `Trakt Next Seasons` (or your choice)
- Folder: `<jellynext-virtual>/[user-id]/shows_nextseasons/`
- Metadata language: Your preference
- Country: Your preference

**Finding your user ID:**
- Dashboard → Users → Select user → URL shows user ID (e.g., `a1b2c3d4e5f6...`)
- Or check filesystem after first sync: `/jellyfin/data/jellynext-virtual/` will contain user folders

**Important Notes:**
- If you can't find the jellynext-virtual directory, restart your jellyfin instance after configuring your trakt user it will display all path used for each users.
```
VirtualLibraryManager: ================================================================================
VirtualLibraryManager: JellyNext Virtual Libraries Initialized
VirtualLibraryManager: ================================================================================
VirtualLibraryManager: IMPORTANT: Each content type is a SEPARATE library in Jellyfin
VirtualLibraryManager: (e.g., "admin's Movies Recommendations", "admin's Shows Recommendations")
VirtualLibraryManager: ================================================================================
VirtualLibraryManager: User ID: 8ed9b676-f57a-4483-8def-f36d0515de83
VirtualLibraryManager:   [1] Movie Recommendations:
VirtualLibraryManager:       Path: /config/plugins/Jellyfin.Plugin.JellyNext/jellynext-virtual/8ed9b676-f57a-4483-8def-f36d0515de83/movies_recommendations
VirtualLibraryManager:       Library Type: Movies
VirtualLibraryManager:       Suggested Name: "[Your Username]'s Movies Recommendations"
VirtualLibraryManager:   [2] Show Recommendations:
VirtualLibraryManager:       Path: /config/plugins/Jellyfin.Plugin.JellyNext/jellynext-virtual/8ed9b676-f57a-4483-8def-f36d0515de83/shows_recommendations
VirtualLibraryManager:       Library Type: Shows
VirtualLibraryManager:       Suggested Name: "[Your Username]'s Shows Recommendations"
VirtualLibraryManager:   [3] Next Seasons:
VirtualLibraryManager:       Path: /config/plugins/Jellyfin.Plugin.JellyNext/jellynext-virtual/8ed9b676-f57a-4483-8def-f36d0515de83/shows_nextseasons
VirtualLibraryManager:       Library Type: Shows
VirtualLibraryManager:       Suggested Name: "[Your Username]'s Next Seasons"
VirtualLibraryManager:   Setup Instructions:
VirtualLibraryManager:     1. Go to Jellyfin Dashboard → Libraries → Add Media Library
VirtualLibraryManager:     2. For EACH content type above, create a SEPARATE library:
VirtualLibraryManager:        - Select content type (Movies or Shows)
VirtualLibraryManager:        - Add the folder path shown above
VirtualLibraryManager:        - Use the suggested library name
VirtualLibraryManager:     3. This allows you to have separate libraries per recommendation type
VirtualLibraryManager: --------------------------------------------------------------------------------
```
- Use the full absolute path to your Jellyfin data directory
- Docker users: Use the container's internal path (e.g., `/config/data/plugins/Jellyfin.Plugin.JellyNext/jellynext-virtual/...`)
- Library names can be customized, but folders must match exactly
- Set library permissions so the user can access only their own virtual libraries

### Step 3: Initial Sync

After linking Trakt and adding virtual libraries:

1. **Wait for automatic sync** (happens 5 seconds after Jellyfin starts, then every 6 hours)

   OR

2. **Manually trigger sync**:
   - Go to: **Dashboard → Scheduled Tasks**
   - Find **Sync Trakt Content** under **JellyNext**.
   - Click **Play button** (▶️) to run immediately

3. **Monitor Progress**:
   - Check task logs for sync status
   - Virtual library folders will be populated with `.strm` files
   - Jellyfin will automatically scan and add metadata

4. **Verify Libraries**:
   - Your virtual libraries should now show content
   - Check that posters and metadata loaded correctly

### Step 4: Configure Download Integration (Optional)

If you want to enable automatic downloads when clicking "Play" on virtual library items, choose one of three integration modes:

Navigate to: **Dashboard → Plugins → JellyNext → Download Integration**

#### Choose Your Integration Mode

**Option A: Jellyseerr Integration (Recommended for Multi-User)**

Use this if you want centralized request management, approval workflows, and multi-user request tracking.

1. **Enable Jellyseerr**: Check **"Use Jellyseerr"**
2. **Jellyseerr URL**: Your Jellyseerr instance (e.g., `http://localhost:5055` or `http://jellyseerr:5055` for Docker)
3. **Jellyseerr API Key**: Found in Jellyseerr → Settings → General → API Key
4. Click **Test Jellyseerr Connection** to verify

**Configuration Mode:**
- **Use Jellyseerr Defaults (Recommended)**:
  - ✅ Check both **"Use Jellyseerr Default Config"** boxes for Radarr and Sonarr
  - Uses Jellyseerr's default server and profile settings
  - No additional configuration needed

- **Manual Configuration**:
  - ❌ Uncheck default config boxes to manually select:
    - **Radarr Server**: Choose from dropdown (populated from Jellyseerr)
    - **Quality Profile**: Select Radarr quality profile
    - **Sonarr Server**: Choose from dropdown
    - **Quality Profile**: Select Sonarr quality profile
    - **(Optional) Anime Profile**: Separate quality profile for anime

**Jellyseerr Features:**
- ✅ **Auto-Import Users**: Jellyfin users automatically imported to Jellyseerr on first request
- ✅ **Request Tracking**: All downloads tracked per-user in Jellyseerr
- ✅ **Approval Workflows**: Configure approval requirements in Jellyseerr settings
- ✅ **Multi-User Visibility**: Admins can see all user requests in Jellyseerr

**Option B: Native Radarr/Sonarr Integration**

Use this for direct integration without Jellyseerr (simpler setup, but no approval workflows).

1. **Select Native mode** from Download Integration options

**Radarr Configuration:**
1. **Radarr URL**: Your Radarr instance (e.g., `http://localhost:7878` or `http://radarr:7878` for Docker)
2. **Radarr API Key**: Found in Radarr → Settings → General → API Key
3. Click **Test Radarr Connection** to verify
4. Select **Quality Profile** from dropdown (e.g., "HD-1080p")
5. Select **Root Folder** from dropdown (e.g., "/movies")

**Sonarr Configuration:**
1. **Sonarr URL**: Your Sonarr instance (e.g., `http://localhost:8989` or `http://sonarr:8989` for Docker)
2. **Sonarr API Key**: Found in Sonarr → Settings → General → API Key
3. Click **Test Sonarr Connection** to verify
4. Select **Quality Profile** from dropdown (e.g., "HD-1080p")
5. Select **Root Folder** from dropdown (e.g., "/tv")
6. **(Optional) Anime Root Folder**: Separate folder for anime if you use one

**Option C: Webhook Integration (Advanced)**

Use this for custom integrations with external systems, notification services, or non-Radarr/Sonarr download systems.

1. **Select Webhook mode** from Download Integration options
2. **Configure webhook URLs, headers, and payloads** for movies and TV shows
3. **See the [Webhook Integration Guide](WEBHOOK.md)** for complete configuration examples and API documentation

**Webhook Features:**
- ✅ **Complete Flexibility**: Send requests to any HTTP endpoint
- ✅ **Dynamic Placeholders**: Insert IDs, titles, user info into URLs, headers, and payloads
- ✅ **Custom Headers**: Support for authentication, API keys, custom headers
- ✅ **Multiple HTTP Methods**: GET, POST, PUT, PATCH support
- ✅ **Example Configurations**: Discord/Slack notifications, custom download systems, and more

**[📖 Read the full Webhook Integration Guide →](WEBHOOK.md)**

#### Cache Settings (Optional)
- **Cache Expiration (hours)**: How long to cache recommendations before refreshing (default: 6 hours)
- **Ended Shows Cache (days)**: How long to cache ended/canceled shows to reduce API calls (default: 7 days, range: 1-365)

#### Playback Settings (Optional)
- **Use Short Dummy Video**: Use 2-second dummy video for auto-stop on all clients (default: enabled)
  - When enabled: Playback stops automatically after 2 seconds even on clients without API support
  - When disabled: Uses 1-hour dummy video (prevents "watched" status but requires manual stop)
- **Playback Stop Delay (seconds)**: Delay before API stop command (default: 2 seconds, range: 0-30)
  - Increase if your client needs more time before playback can be stopped
  - Set to 0 for immediate stop (may not work on all clients)

Click **Save** when done.

## Usage

### Understanding Virtual Libraries

After setup, you'll see three new libraries per user:

1. **Trakt Movie Recommendations**
   - Personalized movie suggestions based on your Trakt watch history
   - Updates every sync interval (default: 6 hours)
   - Shows only movies you haven't collected (if enabled)

2. **Trakt Show Recommendations**
   - TV show suggestions from Trakt
   - By default shows only Season 1 for better performance
   - Can be configured to show all seasons (10 seasons max)

3. **Trakt Next Seasons**
   - Smart notifications for shows you're actively watching
   - Shows only the immediate next unwatched season
   - Automatically updates as you progress through series
   - Uses smart caching to reduce API calls for ended/canceled shows

### Watchlist Sync (Auto-Download)

When enabled, JellyNext automatically monitors your Trakt watchlist and adds items to your download system:

- **How it works**: Every hour, the plugin checks your Trakt watchlist for new movies and shows. New items are automatically sent to your configured download system (Radarr/Sonarr, Jellyseerr, or Webhook).
- **Library deduplication**: Items already in your Jellyfin library are skipped.
- **Processed tracking**: Each item is only sent once. Previously processed items are tracked to avoid duplicates across syncs.
- **TV shows**: Watchlisted shows are added with Season 1 by default (Trakt watchlist doesn't specify seasons).
- **Anime support**: Anime shows are detected via Trakt genres and routed to the appropriate profile/folder.
- **Per-user**: Each user controls their own watchlist sync independently via the Trakt user settings.

**To enable**: Go to **Dashboard → Plugins → JellyNext → Trakt tab**, select a user, and check **"Sync Watchlist Movies"** and/or **"Sync Watchlist Shows"**.

**Note**: Watchlist sync requires a download integration to be configured (Native, Jellyseerr, or Webhook).

### Downloading Content

**How It Works:**

When you click "Play" on any virtual library item, the plugin automatically:

1. **Detects the playback attempt** on a virtual item
2. **Identifies the content** (movie vs TV show, season number, IDs)
3. **Routes to the configured integration**:

   **Jellyseerr Mode:**
   - Auto-imports Jellyfin user to Jellyseerr (if not already imported)
   - Creates request in Jellyseerr with per-user attribution
   - Respects Jellyseerr approval workflows
   - Uses default or manually configured server/profile settings
   - Anime detection routes to anime profile (if configured)

   **Native Mode:**
   - Movies → Radarr directly
   - TV Shows → Sonarr directly
   - Anime (detected via Trakt genres) → Sonarr anime folder (if configured)

   **Webhook Mode:**
   - Replaces placeholders in URL/headers/payload with actual values
   - Sends HTTP request to your configured webhook endpoint
   - Your endpoint handles the download however you want
   - See [Webhook Guide](WEBHOOK.md) for details

4. **Adds to download queue** with your configured quality profile (or triggers your custom webhook)
5. **Prevents "watched" marking** by clearing playback state

**For TV Shows:**
- Only the specific season shown in the virtual library is downloaded
- **Native mode**: Season set to "monitored" in Sonarr, other seasons remain unmonitored
- **Jellyseerr mode**: Respects Jellyseerr's season selection settings
- Useful for "try before you download everything" approach

**After Download:**
- Once downloaded and imported, the real file appears in your main library
- You can play it normally from your main library
- The virtual library item remains (in case you want to download again)

**Request Tracking (Jellyseerr Only):**
- All requests visible in Jellyseerr dashboard
- Admins can manage approval workflows
- Users can see their request status
- Request history maintained per-user

### What Happens on Playback

```
User clicks Play → PlaybackInterceptor detects virtual path
                 ↓
         Extracts IDs (TMDB/TVDB) and season info
                 ↓
         Looks up cached metadata
                 ↓
         Calls RadarrService or SonarrService
                 ↓
         Adds to download queue
                 ↓
         Sends notification to user
                 ↓
         Waits 2 seconds (configurable)
                 ↓
         Stops playback & clears "watched" status
```

This all happens in seconds, mostly invisible to the user.

### Playback Stop Behavior

When you click "Play" on a virtual library item, JellyNext triggers the download and then automatically stops playback. Here's what you need to know:

**What You'll See:**
1. **Notification**: A message appears confirming the download has been added to your queue
2. **Playback Stops**: After a brief delay (default: 2 seconds), playback stops automatically

**Client Compatibility:**
- **Automatic stop** uses Jellyfin's native playback control API
- **Most clients support this**: Jellyfin Web, Android, iOS, many TV apps
- **Some clients may not respond** to the automatic stop command (this is a client limitation, not a plugin issue)

**If Playback Doesn't Stop Automatically:**
- **Simply stop it manually** by clicking the stop/back button on your client
- This is normal for clients that don't fully support Jellyfin's playback control API
- The download has already been triggered - stopping playback just prevents the dummy video from playing

**Why the Delay?**
- Some clients need time to initialize playback before they can receive a stop command
- Default delay: 2 seconds (configurable: 0-30 seconds)
- Adjust in: **Dashboard → Plugins → JellyNext → Playback Settings → Playback Stop Delay**

**Client Support:**
If your client doesn't support automatic playback stop, this is a Jellyfin native feature limitation. You can:
- Ask the client developer when automatic playback control will be supported
- Continue using the plugin - just manually stop playback after the notification appears
- The download functionality works perfectly regardless of automatic stop support

**Important:** The download is triggered immediately when you click "Play" - the playback stop is just to prevent the dummy video from playing. Even if playback doesn't stop automatically, the download has already been added to Radarr/Sonarr.

## Development

### Building from Source

Use the .NET 10 SDK. Packaging also requires Python 3.11 or later.

```bash
# Clone the repository
git clone https://github.com/Kaevorr/jellynext.git
cd jellynext

# Restore dependencies
dotnet restore Jellyfin.Plugin.JellyNext/Jellyfin.Plugin.JellyNext.csproj

# Build the plugin (Debug)
dotnet build Jellyfin.Plugin.JellyNext/Jellyfin.Plugin.JellyNext.csproj

# Build for release
dotnet build -c Release Jellyfin.Plugin.JellyNext/Jellyfin.Plugin.JellyNext.csproj

# Assembly output: Jellyfin.Plugin.JellyNext/bin/Release/net10.0/
# Create the installable ZIP and Jellyfin catalog under bin/packages
python .github/scripts/package-plugin.py Jellyfin.Plugin.JellyNext/bin/packages
```

### Project Structure

```
Jellyfin.Plugin.JellyNext/
├── Api/                          # REST API Controllers
│   ├── TraktController.cs        # OAuth flow, user management, settings
│   ├── JellyseerrController.cs   # Jellyseerr connection testing, server/profile retrieval
│   ├── RadarrController.cs       # Radarr connection testing, profiles (native mode)
│   ├── SonarrController.cs       # Sonarr connection testing, profiles (native mode)
│   └── JellyNextLibraryController.cs  # Query cached content
├── Configuration/                # Plugin settings
│   ├── PluginConfiguration.cs   # Settings model (persisted)
│   └── configPage.html           # Admin web UI
├── Helpers/                      # Utility classes
│   └── UserHelper.cs             # User configuration lookups
├── Models/                       # Data models organized by service
│   ├── Common/                   # ContentItem, ContentType, DownloadResult
│   ├── Jellyseerr/               # MediaRequest, JellyseerrUser, RadarrServer, SonarrServer
│   ├── Trakt/                    # TraktUser, TraktMovie, TraktShow, OAuth models
│   ├── Radarr/                   # Movie, QualityProfile, RootFolder
│   └── Sonarr/                   # Series, Season, QualityProfile
├── Providers/                    # Pluggable content sources
│   ├── IContentProvider.cs       # Provider interface
│   ├── RecommendationsProvider.cs  # Trakt recommendations
│   └── NextSeasonsProvider.cs    # Next season notifications
├── Resources/                    # Embedded resources
│   ├── dummy.mp4                 # 1-hour FFprobe-compatible video (prevents "watched")
│   └── dummy_short.mp4           # 2-second video (auto-stops playback)
├── ScheduledTasks/               # Background tasks
│   └── ContentSyncScheduledTask.cs  # Periodic sync (6hr default)
├── Services/                     # Business logic
│   ├── TraktApi.cs               # Trakt API client (OAuth, recommendations)
│   ├── ContentSyncService.cs     # Orchestrates sync across users/providers
│   ├── ContentCacheService.cs    # In-memory content cache (6hr expiration)
│   ├── ShowsCacheService.cs      # Season-level cache for TV shows with incremental sync
│   ├── LocalLibraryService.cs    # Jellyfin library queries
│   ├── PlaybackInterceptor.cs    # Detects virtual playback, routes to download provider
│   ├── JellyseerrService.cs      # Jellyseerr API client (user import, requests)
│   ├── RadarrService.cs          # Radarr API client (native mode)
│   ├── SonarrService.cs          # Sonarr API client (native mode, anime detection)
│   └── DownloadProviders/        # Download provider implementations
│       ├── IDownloadProvider.cs  # Provider interface
│       ├── JellyseerrDownloadProvider.cs  # Jellyseerr integration
│       ├── NativeDownloadProvider.cs      # Direct Radarr/Sonarr integration
│       ├── WebhookDownloadProvider.cs     # Custom webhook integration
│       └── DownloadProviderFactory.cs     # Provider selection
├── VirtualLibrary/               # Virtual library system
│   ├── VirtualLibraryManager.cs  # Stub file creation/management
│   ├── VirtualLibraryCreator.cs  # Initialization
│   ├── VirtualLibraryContentType.cs  # Enum of content types
│   └── VirtualLibraryContentTypeHelper.cs  # Type mappings
├── Plugin.cs                     # Plugin entry point (singleton)
└── PluginServiceRegistrator.cs  # Dependency injection setup
```

### Architecture Overview

**Key Design Patterns:**

1. **Provider System**: Pluggable content sources via `IContentProvider` interface
   - Easy to add new recommendation sources
   - Automatic integration with sync/caching
   - Error isolation per provider

2. **Per-User Architecture**: Each user has isolated configuration
   - Own Trakt OAuth tokens
   - Own sync settings (what to sync, filters)
   - Own virtual library folders

3. **Smart Caching**: Multiple cache layers
   - Content cache: 6hr expiration (recommendations, next seasons)
   - Ended shows cache: 7 day expiration (shows that won't get new seasons)
   - Reduces API calls while keeping data fresh

4. **Download Provider Pattern**: Pluggable download backends
   - `IDownloadProvider` interface for extensibility
   - `NativeDownloadProvider`: Direct Radarr/Sonarr API calls
   - `JellyseerrDownloadProvider`: Routes through Jellyseerr API
   - `WebhookDownloadProvider`: Custom HTTP webhook integration
   - Factory pattern selects provider based on config

5. **Playback Interception**: Event-driven download triggers
   - Listens for PlaybackStart events
   - Detects virtual library paths via regex
   - Routes to selected download provider
   - Clears playback state to prevent "watched" marking

### Contributing

Contributions are welcome! Please:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Push to the branch (`git push origin feature/amazing-feature`)
4. Open a Pull Request

### Technical Notes

**Critical Implementation Details:**

- **HTTP Client**: ALWAYS use `NamedClient.Default` for Trakt API (avoids Cloudflare blocks)
- **Trakt Headers**: Only use `trakt-api-version: 2` and `trakt-api-key` headers (no User-Agent/Accept)
- **Extended Metadata**: Use `extended=full` on Trakt endpoints to get genre data for anime detection
- **Token Refresh**: Trakt rotates refresh tokens on each refresh - always save new tokens
- **TV Downloads**: Per-season monitoring (series monitored, but only specific season enabled)
- **iOS/tvOS Fix**: Two dummy videos - short (2sec auto-stop) or long (1hr prevents "watched")
- **Config Validation**: Stub files auto-rebuild when dummy video setting changes
- **User data**: Resolve the `User` entity with `IUserManager.GetUserById()` before calling UserDataManager.
- **Framework**: .NET 10 with Jellyfin ABI 12.4.0.

## Troubleshooting

### Installation Issues

**"Plugin not appearing after restart"**
- Verify the DLL is directly inside `JellyNext_1.12.1.0` under the server's `plugins` directory.
- Check Jellyfin logs for plugin load errors: **Dashboard → Logs**
- Confirm Jellyfin reports version 12.4.0 under Dashboard.

**"Libraries showing as empty"**
- Verify you created the Jellyfin libraries pointing to the virtual folders
- Check folder paths match exactly: `/jellyfin/data/jellynext-virtual/[user-id]/[content-type]/`
- Confirm user has completed Trakt authorization
- Manually trigger sync: **Dashboard → Scheduled Tasks → JellyNext Content Sync**

### OAuth/Authorization Issues

**"Authorization stuck on 'Waiting...'"**
- Make sure you entered the code at [trakt.tv/activate](https://trakt.tv/activate) (not trakt.tv homepage)
- Verify you're logged into Trakt before entering the code
- Check Jellyfin logs for Trakt API errors
- Device codes expire after ~15 minutes - try authorizing again with a new code

**"Token refresh failing"**
- Check Jellyfin logs for specific error messages
- Verify system clock is accurate (OAuth tokens are time-sensitive)
- Try unlinking and re-linking Trakt account: **Dashboard → Plugins → JellyNext → Unlink User**

**"Cloudflare blocking requests"**
- This is fixed in the plugin by using `NamedClient.Default`
- If you're still seeing errors, ensure you're on the latest plugin version

### Content/Sync Issues

**"No recommendations appearing"**
- Verify user has watch history on Trakt
- Check per-user sync settings: **Dashboard → Plugins → JellyNext → Select User → User Settings**
- Ensure "Ignore Collected" isn't hiding all content (if all recommendations are already in your library)
- Check "Ended Shows Cache" - expired shows won't appear in Next Seasons
- View sync task logs: **Dashboard → Scheduled Tasks → JellyNext Content Sync → Last run**

**"Virtual libraries not updating"**
- Check cache expiration setting (default: 6 hours)
- Manually trigger sync to force update
- Clear ended shows cache by changing expiration days and re-syncing

**"Too many API calls to Trakt"**
- Increase "Cache Expiration (hours)" to reduce sync frequency
- Increase "Ended Shows Cache (days)" to cache completed shows longer
- Enable "Limit Shows to Season 1" to reduce stub file creation time

### Download Issues

**"Downloads not triggering"**
- **Check integration mode**: Verify which mode you're using (Native, Jellyseerr, or Webhook)
- **Jellyseerr mode**:
  - Verify Jellyseerr configuration: **Dashboard → Plugins → JellyNext → Test Jellyseerr Connection**
  - Ensure Jellyseerr is accessible from Jellyfin server
  - Check Jellyseerr logs for import/request errors
  - Verify Jellyseerr has Radarr/Sonarr configured properly
- **Native mode**:
  - Verify Radarr/Sonarr configuration: **Dashboard → Plugins → JellyNext → Test Connection**
  - Check that quality profile and root folder are selected
  - Ensure Radarr/Sonarr are accessible from Jellyfin server (same network/proper URLs)
- **Webhook mode**:
  - Verify webhook URLs are configured for both movies and shows
  - Check webhook endpoint is accessible from Jellyfin server
  - See [Webhook Integration Guide](WEBHOOK.md) for detailed troubleshooting
- Verify PlaybackInterceptor is running: check Jellyfin logs for "Playback detected"

**"Downloads trigger but fail"**
- **Jellyseerr mode**:
  - Check Jellyseerr request status (may be pending approval)
  - Verify Jellyseerr's Radarr/Sonarr connection settings
  - Look for errors in Jellyseerr logs
- **Native mode**:
  - Check Radarr/Sonarr logs for specific error messages
  - Verify root folder has write permissions
  - Ensure quality profile exists and is active
- Check TMDB/TVDB IDs are valid (verify in .strm filename: `[tmdbid-12345]`)

**"Anime not going to anime folder/profile"**
- **Jellyseerr mode**:
  - Configure separate anime profile in plugin settings
  - Ensure Jellyseerr Sonarr server has anime directory configured
- **Native mode**:
  - Verify "Sonarr Anime Root Folder" is configured
  - Ensure the anime root folder exists and is writable
- Check that Trakt metadata includes "anime" genre (enable "Extra Logging" for debug info)

**"User not being imported to Jellyseerr"**
- Verify Jellyfin user ID is valid
- Check Jellyseerr logs for import errors
- Ensure Jellyseerr API key has admin permissions
- Manually test import via Jellyseerr UI: Settings → Users → Import from Jellyfin

**"Item marked as watched after download attempt"**
- This should be prevented automatically by PlaybackInterceptor
- If occurring, report as bug with Jellyfin logs

### Performance Issues

**"Jellyfin library scans taking too long"**
- Enable "Limit Shows to Season 1" in per-user settings (reduces stub files from 10 seasons to 1)
- Increase cache expiration to reduce sync frequency
- Consider disabling "Sync Show Recommendations" if you only care about next seasons

**"High memory usage"**
- Content cache holds all recommendations in memory
- Reduce cache expiration time to free memory more frequently
- Restart Jellyfin to clear cache

### Logs and Debugging

**Enable Extra Logging:**
1. **Dashboard → Plugins → JellyNext**
2. Select user → **User Settings**
3. Enable **"Extra Logging"**
4. Trigger sync or download
5. View logs: **Dashboard → Logs** (look for "JellyNext:" prefix)

**Useful Log Locations:**
- Plugin load errors: Jellyfin startup logs
- Sync errors: Scheduled task logs
- Download triggers: Search for "PlaybackInterceptor" or "PlaybackStart"
- API errors: Search for "TraktApi", "RadarrService", "SonarrService"

## Frequently Asked Questions

**Q: Do I need a Trakt VIP subscription?**
A: No, JellyNext works with free Trakt accounts.

**Q: Will this download content automatically?**
A: By default, downloads are triggered only when you click "Play" on a virtual library item (one-click). However, you can enable **Watchlist Sync** to automatically add Trakt watchlisted items to your download system.

**Q: Can I use this without Radarr/Sonarr/Jellyseerr?**
A: Yes, you can still use the virtual libraries to browse recommendations. Downloads just won't work.

**Q: Which integration mode should I use?**
A:
- **Jellyseerr**: Best for multi-user setups, approval workflows, centralized request management
- **Native**: Best for single-user or direct downloads without approval workflows
- **Webhook**: Best for custom integrations, notification services, or non-Radarr/Sonarr systems

**Q: Do I need both Jellyseerr AND Radarr/Sonarr?**
A: If using Jellyseerr mode, you only need to configure Jellyseerr. Jellyseerr then communicates with Radarr/Sonarr. In Native mode, you configure Radarr/Sonarr directly. In Webhook mode, you configure your own custom endpoint.

**Q: Can I integrate with systems other than Radarr/Sonarr?**
A: Yes! Use Webhook mode to integrate with any system that accepts HTTP requests. See the [Webhook Integration Guide](WEBHOOK.md) for examples.

**Q: Does this affect my real Jellyfin libraries?**
A: No, virtual libraries are completely separate. They don't modify or interfere with your existing media.

**Q: Can multiple users use this on the same Jellyfin server?**
A: Yes! Each user links their own Trakt account and gets their own virtual libraries with personalized recommendations.

**Q: How often does it sync with Trakt?**
A: Default is every 6 hours. Configurable via "Cache Expiration (hours)" setting.

**Q: What's the difference between Show Recommendations and Next Seasons?**
A:
- **Show Recommendations**: New shows you might like (based on Trakt)
- **Next Seasons**: Next unwatched season of shows you're already watching

**Q: Why only 10 seasons for show recommendations?**
A: Performance. Jellyfin scans can be slow with thousands of stub files. Enable "Limit Shows to Season 1" for even better performance.

**Q: How does anime detection work?**
A: Plugin checks if Trakt metadata includes "anime" genre, then routes to your configured anime root folder in Sonarr.

**Q: Can I customize which recommendations appear?**
A: Yes, via per-user settings:
- Enable/disable movie recommendations, show recommendations, or next seasons
- Filter out collected or watchlisted items
- Limit show recommendations to season 1 only

**Q: How does Watchlist Sync work?**
A: When enabled, JellyNext checks your Trakt watchlist every hour and automatically adds new items to your configured download system (Radarr/Sonarr, Jellyseerr, or Webhook). Items already in your Jellyfin library or previously processed are skipped. Enable it per-user in the Trakt user settings.

**Q: Does this use my Jellyfin API key?**
A: No, it uses Trakt's OAuth system. Each user authorizes the plugin via Trakt's website.

**Q: Is this an official Jellyfin plugin?**
A: Not yet. It's currently community-maintained. Official repository submission planned for future.

## License

This project is licensed under the GNU General Public License v3.0 - see the [LICENSE](LICENSE) file for details.

Copyright (C) 2025 luall0

This program is free software: you can redistribute it and/or modify it under the terms of the GNU General Public License as published by the Free Software Foundation, either version 3 of the License, or (at your option) any later version.

This program is distributed in the hope that it will be useful, but WITHOUT ANY WARRANTY; without even the implied warranty of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. See the GNU General Public License for more details.

## Acknowledgments

- **[Trakt.tv](https://trakt.tv)**: Powers all recommendations and watch history tracking
- **[TMDB](https://www.themoviedb.org)** & **[TVDB](https://thetvdb.com)**: Metadata providers used by Jellyfin
- **[Jellyfin](https://jellyfin.org)**: Open-source media server platform
- **[jellyfin-plugin-trakt](https://github.com/jellyfin/jellyfin-plugin-trakt)**: OAuth implementation reference
- **[Jellyseerr](https://github.com/Fallenbagel/jellyseerr)**: Request management system
- **[Radarr](https://radarr.video)** & **[Sonarr](https://sonarr.tv)**: Automated media management
- **[@medallyon](https://github.com/medallyon)**: Watchlist sync feature (v1.3.0)

---

<div align="center">
  Made with ❤️ for the Jellyfin community
</div>
