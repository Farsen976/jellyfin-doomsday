# Contributing

Thanks for helping. Small, focused PRs are easiest to review.

- **Fix a debut or add a title:** edit the franchise's pack in [`packs/`](packs/) (TMDB ids plus `imdb`, and `tvdb` for shows, so libraries identified without TMDB still match; `introduces` for character debuts), then run `dotnet test`. Most contributions are this.
- **New franchise:**
  1. Add `packs/<id>.json` following [`packs/schema.json`](packs/schema.json): a `shortName` for buttons, a `theme` with an `accent` colour and one of the emblems in [`web/public/emblems`](web/public/emblems), a `category` (the shelf it sits on in the picker: `superheroes`, `sci-fi` or `fantasy`) and a rough `popularity` from 1 to 100 that places it among the others on that shelf, the nodes, and its routes: `release` and `chronological`, plus a third only when it's an order fans actually use (like Star Wars' Machete order). A new emblem is welcome too: an original mark, never a studio logo.
  2. Give every node its TMDB id, plus `imdb` and (for shows) `tvdb`. Split a show into season nodes only where the order needs it.
  3. Add the franchise to [`docs/brand/cover.html`](docs/brand/cover.html) and run `scripts/covers.sh <id>`, which writes its six covers to `src/Jellyfin.Plugin.Doomsday/Covers/`. `dotnet test` fails until every route has both.
  4. Run `dotnet test`, then check it on `dev/up.sh`: it shows up in the franchise picker, and in the settings page for header buttons and menu links.
- **Code:** set up with the *Develop* steps in the [README](README.md), check your change on `dev/up.sh`, and make sure `npm run check` (in `web/`) and `dotnet test` pass.
- **Commits:** [conventional commits](https://www.conventionalcommits.org/) (`feat:`, `fix:`, `docs:`…).
- **Bugs and ideas:** open an issue with your Jellyfin version and what you saw.
