// Artwork URLs. Everything comes from the user's own Jellyfin library (TMDB metadata), so the
// repo ships no studio art. Jellyfin's image endpoints need no auth, so plain <img> works.
import { serverBase } from './api';
import type { Character, NodeState } from './types';

export const backdropUrl = (itemId: string, width = 1920) =>
  `${serverBase}/Items/${itemId}/Images/Backdrop/0?fillWidth=${width}&quality=82`;

export const logoUrl = (itemId: string, width = 800) => `${serverBase}/Items/${itemId}/Images/Logo?fillWidth=${width}&quality=90`;

/** Poster for a title that isn't in the library, cached by the plugin (from TMDB via Jellyfin). */
export const lockedPosterUrl = (type: 'movie' | 'tv', tmdb: number) => `${serverBase}/Doomsday/api/art/poster/${type}/${tmdb}`;

export const personUrl = (personId: string, width = 160) =>
  `${serverBase}/Items/${personId}/Images/Primary?fillWidth=${width}&quality=85`;

/** Portrait: the library's photo of the actor when it has one, else the plugin's cached TMDB headshot. */
export const characterPhotoUrl = (c: Character, width = 160) =>
  c.PersonId ? personUrl(c.PersonId, width) : `${serverBase}/Doomsday/api/art/person/${c.ActorSlug}`;

export interface Debut {
  character: Character;
  node: NodeState;
}

/** Debuts in the given titles, in route order then billing order. */
export const debutsIn = (nodes: NodeState[]): Debut[] =>
  nodes.flatMap((node) => (node.Introduces ?? []).map((character) => ({ character, node })));
