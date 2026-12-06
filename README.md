# jellyfin-doomsday

Franchise watch paths for Jellyfin. A Jellyfin 12.x plugin that shows a franchise as a map you
work through:

- **Owned** titles unlock and show their poster from your library.
- **Watched** titles light up, using your real Jellyfin watch history on any client.
- **Routes** give you release order, chronological, or a short "essentials" list.
- **Save as playlist** turns a route into a native, private Jellyfin playlist that plays in
  order on your TV, phone, or any Jellyfin app.

The first path pack covers the MCU and counts down to Dec 18, 2026.

> **Status:** early development (v0.1). Seerr requests for missing titles are planned.

## Install

Requires **Jellyfin 12.4 or later**.

**From the plugin repository** (once the repo is public): in Jellyfin go to *Dashboard → Plugins →
Repositories*, add the URL below, then install **Doomsday** from the catalog and restart.

```
https://raw.githubusercontent.com/tjklint/jellyfin-doomsday/gh-pages/manifest.json
```

**By hand:** download the zip from a release, unzip `Jellyfin.Plugin.Doomsday.dll` into
`<jellyfin config>/plugins/Doomsday_0.1.0.0/`, and restart Jellyfin.

## Use

Open `https://<your-jellyfin>/Doomsday/`. If you're already signed in to Jellyfin's web app in
that browser, the map opens straight away. Otherwise sign in with Quick Connect (approve the code
from any signed-in Jellyfin app) or your password.

Jellyfin doesn't let plugins add pages to its apps, so the map is its own page. Admins can share
the URL with their users. Playlists you save show up in every Jellyfin app.

## How it works

```
Browser ──JSON──▶ Jellyfin 12.4 ── Doomsday plugin (C#, .NET 10)
  Svelte map      same origin        ├─ /Doomsday/           embedded web app
                                     ├─ /Doomsday/api/*      packs, route state, playlists
                                     └─ in-process calls ──▶ ILibraryManager  (match by TMDB id)
                                                             IUserDataManager (watched, batched)
                                                             IPlaylistManager (ordered playlists)
```

- Paths are **data packs** in [`packs/`](packs/), keyed by TMDB id ([schema](packs/schema.json)).
  A node can be a movie or specific seasons of a show, and each route is an ordering of nodes.
- The plugin matches pack ids to your library as *you* see it, so library access and parental
  controls apply. It stores nothing except the playlists you ask for.

## Develop

You need Node 22+, the .NET 10 SDK (or Docker), Docker for the dev server, and ffmpeg.

```bash
cd web && npm ci && npm run build && cd ..   # builds the map into the plugin
dotnet build -c Release && dotnet test -c Release
dev/up.sh                                     # Jellyfin 12.4 on :8097 with fake media
```

`dev/up.sh` seeds a few 2-second placeholder movies and episodes named with TMDB ids, starts a
throwaway Jellyfin with the plugin mounted in, and runs setup (login `dev` / `dev`). After a
rebuild, run `docker compose -f dev/docker-compose.yml restart`. For live UI work, `cd web &&
npm run dev` proxies API calls to the dev server.

### Adding a franchise

Copy `packs/mcu.json`, give it a new `id`, list the nodes with their TMDB ids, and define one or
more routes. `dotnet test` checks that every route only uses known keys and that keys are unique.

## License

Not chosen yet.
