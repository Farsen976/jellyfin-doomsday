// Artwork URLs. Everything comes from the user's own Jellyfin library (TMDB metadata), so the
// repo ships no studio art. Jellyfin's image endpoints need no auth, so plain <img> works.
import { serverBase } from './api';
import type { CastMember, NodeState } from './types';

export const backdropUrl = (itemId: string, width = 1920) =>
  `${serverBase}/Items/${itemId}/Images/Backdrop/0?fillWidth=${width}&quality=82`;

export const logoUrl = (itemId: string, width = 800) => `${serverBase}/Items/${itemId}/Images/Logo?fillWidth=${width}&quality=90`;

export const personUrl = (personId: string, width = 160) =>
  `${serverBase}/Items/${personId}/Images/Primary?fillWidth=${width}&quality=85`;

/** The name fans know: the hero alias when there is one ("Iron Man"), else the character. */
export const heroName = (c: CastMember) => c.Alias ?? c.Character;

const norm = (s: string) => s.toLowerCase().replace(/[^a-z0-9]/g, '');

/** Both names a character goes by, so "Tony Stark" and "Tony Stark / Iron Man" match. */
const keys = (c: CastMember) => [norm(c.Character), ...(c.Alias ? [norm(c.Alias)] : [])].filter(Boolean);

export interface Debut {
  member: CastMember;
  node: NodeState;
}

/**
 * Walks the route in order and returns, per node key, the characters who appear for the first
 * time there. Heroes (credited with an alias) come first, then by billing.
 */
export function debutsByNode(nodes: NodeState[]): Map<string, Debut[]> {
  const seen = new Set<string>();
  const out = new Map<string, Debut[]>();
  for (const node of nodes) {
    const fresh: Debut[] = [];
    for (const member of node.Cast ?? []) {
      const k = keys(member);
      if (k.length && !k.some((x) => seen.has(x))) fresh.push({ member, node });
      k.forEach((x) => seen.add(x));
    }
    fresh.sort((a, b) => Number(!a.member.Alias) - Number(!b.member.Alias));
    if (fresh.length) out.set(node.Key, fresh);
  }
  return out;
}
