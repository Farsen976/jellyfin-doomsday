<div align="center">

# DOOMSDAY

**Your franchises as road maps in Jellyfin: the MCU, Star Wars, Star Trek, Middle-earth, X-Men & many more community-led ones, counting down to *Avengers: Doomsday*.**

<img src="docs/media/demo.gif" alt="Scrolling the Doomsday map: hero, countdown, Phase One chapter, posters along the road" width="720">

![Jellyfin 12.4+](https://img.shields.io/badge/Jellyfin-12.4%2B-00a4dc?style=for-the-badge&logo=jellyfin&logoColor=white)
![.NET 10](https://img.shields.io/badge/.NET-10-512bd4?style=for-the-badge&logo=dotnet&logoColor=white)
![Svelte 5](https://img.shields.io/badge/Svelte-5-ff3e00?style=for-the-badge&logo=svelte&logoColor=white)
[![Downloads](https://img.shields.io/github/downloads/tjklint/jellyfin-doomsday/total?style=for-the-badge&logo=github&label=Downloads)](https://github.com/tjklint/jellyfin-doomsday/releases)
[![Sponsor](https://img.shields.io/badge/Sponsor-tjklint-ea4aaa?style=for-the-badge&logo=githubsponsors&logoColor=white)](https://github.com/sponsors/tjklint)

</div>

## What you get

- **Your franchises:** the MCU, Star Wars, Star Trek, Middle-earth, X-Men & many more community-led ones. Each person picks the ones they want; the ones you already have titles for come pre-ticked.
- **Watch orders fans actually use:** release order and story order for each, researched from current guides and up to date as of December 2026, plus a third where fans use one: the MCU's *Road to Doomsday* (20 essentials), Star Wars' *Machete order*, and Middle-earth's *film saga* (Peter Jackson's films only, no Rings of Power).
- **Your real progress:** watched titles light up from your Jellyfin history on any client. Titles you don't own show as locked, grayscale posters, and you can mark one watched if you saw it somewhere else. Titles are found by TMDB, IMDb or TVDB id, or by title and year, so localized libraries work too.
- **Characters you've met:** each chapter introduces its characters (hand-curated debuts for every franchise), in colour once you've seen them.
- **One-click playlists:** save a route as a native Jellyfin playlist, with its own cover, that plays in order on your TV, phone, or any app.
- **Ordered collections:** save a route as a Jellyfin collection that keeps the route's order instead of sorting by date, for everyone on your server (needs collection management rights).
- **Your own order:** disagree with a guide? Drag a franchise's titles into your own order, skip some, add others. It gets its own tab and playlist, just for you.
- **Artwork for what you don't own yet:** posters and backdrops come from your server's TMDB provider, so a franchise you're just starting still looks the part.
- **A countdown** to Dec 18, 2026, and Doctor Doom waiting at the end of the MCU road.

<img src="docs/media/picker.jpg" alt="The franchise picker: franchises on shelves, each with its emblem and how much of it is in the library" width="720">

<table>
  <tr>
    <td width="66%"><img src="docs/media/chapter.jpg" alt="Phase One chapter with character debuts and the road of posters"></td>
    <td rowspan="2"><img src="docs/media/mobile.jpg" alt="The map on a phone"></td>
  </tr>
  <tr>
    <td><img src="docs/media/finale.jpg" alt="The Avengers: Doomsday finale, with Doctor Doom on his throne"></td>
  </tr>
</table>

No studio artwork ships with the plugin: the covers are its own, and the emblems are from [game-icons.net](https://game-icons.net) under CC BY 3.0 ([credits](web/public/emblems/CREDITS.md)). Posters, logos and photos come from your own library, or are fetched once through your server's TMDB provider and cached there.

## Install

Needs **Jellyfin 12.4+**. In *Dashboard → Plugins → Repositories*, add:

```
https://raw.githubusercontent.com/tjklint/jellyfin-doomsday/gh-pages/manifest.json
```

Install **Doomsday** from the catalog and restart. Or unzip `Jellyfin.Plugin.Doomsday.dll` from a [release](https://github.com/tjklint/jellyfin-doomsday/releases) into `<config>/plugins/Doomsday/` and restart.

## Use

Open `https://<your-jellyfin>/Doomsday/`. You're signed in automatically if you use Jellyfin's web app in that browser; otherwise use Quick Connect or your password.

Optional, for a built-in feel: with [File Transformation](https://github.com/IAmParadox27/jellyfin-plugin-file-transformation) installed, a **Doomsday** button appears in Jellyfin's header; add [Plugin Pages](https://github.com/IAmParadox27/jellyfin-plugin-pages) too and the map opens inside Jellyfin, with a side-menu entry.

<img src="docs/media/inapp.jpg" alt="The map open inside Jellyfin, with the Doomsday button in the header" width="720">

In the plugin settings, admins can hide a franchise for everyone, and give any franchise its own header button or menu link that opens Doomsday straight on it, in that franchise's colours.

<img src="docs/media/franchise-buttons.jpg" alt="Doomsday, Star Trek and Star Wars buttons in Jellyfin's header" width="480">

<img src="docs/media/starwars.jpg" alt="Star Wars open inside Jellyfin from its header button, with the release, chronological and Machete order routes" width="720">

Each route can be saved from the map as a private playlist or a shared collection, and each comes with its own cover. The playlist is the one to watch from: it plays in order in every Jellyfin app. The collection keeps the route's order in Jellyfin's web app, but its page lists movies before shows, and apps that sort collections by name or date (many TV apps do by default) show their own order.

<img src="docs/media/covers.jpg" alt="Doomsday's route covers on Jellyfin's Collections and Playlists pages" width="720">

<img src="docs/media/franchise-covers.jpg" alt="Collection covers for Star Wars, Middle-earth, Star Trek and X-Men routes" width="720">

## Develop

Node 22+, Docker, and the .NET 10 SDK (or Docker).

```bash
cd web && npm ci && npm run build && cd ..   # builds the map into the plugin
dotnet build -c Release && dotnet test -c Release
dev/up.sh                                    # Jellyfin 12.4 on :8097 with placeholder media, login dev/dev
```

`cd web && npm run dev` gives live UI reloads against the dev server. Franchises are JSON packs in [`packs/`](packs/) keyed by TMDB id ([schema](packs/schema.json)); `dotnet test` validates them.

## Contributing

Debut fixes, new titles and new franchises are welcome (adding one is a single JSON file); see [CONTRIBUTING.md](CONTRIBUTING.md).

## Sponsors

If Doomsday made your rewatch better, you can [sponsor me on GitHub](https://github.com/sponsors/tjklint). ❤️

## License

[GPL-3.0](LICENSE)
