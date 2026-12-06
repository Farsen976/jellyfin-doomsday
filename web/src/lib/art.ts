// Artwork URLs. Everything comes from the user's own Jellyfin library (TMDB metadata), so the
// repo ships no studio art. Jellyfin's image endpoints need no auth, so plain <img> works.
import { serverBase } from './api';
import type { CastMember, NodeState } from './types';

export const backdropUrl = (itemId: string, width = 1920) =>
  `${serverBase}/Items/${itemId}/Images/Backdrop/0?fillWidth=${width}&quality=82`;

export const logoUrl = (itemId: string, width = 800) => `${serverBase}/Items/${itemId}/Images/Logo?fillWidth=${width}&quality=90`;

/** Poster for a title that isn't in the library, cached by the plugin (from TMDB via Jellyfin). */
export const lockedPosterUrl = (type: 'movie' | 'tv', tmdb: number) => `${serverBase}/Doomsday/api/art/poster/${type}/${tmdb}`;

export const personUrl = (personId: string, width = 160) =>
  `${serverBase}/Items/${personId}/Images/Primary?fillWidth=${width}&quality=85`;

/** The name fans know: the hero alias when there is one ("Iron Man"), else the character. */
export const heroName = (c: CastMember) => c.Alias ?? c.Character;

const norm = (s: string) => s.toLowerCase().replace(/[^a-z0-9]/g, '');

export interface Debut {
  member: CastMember;
  node: NodeState;
  /** Display name: the hero alias if this character is ever credited with one on the route. */
  name: string;
  /** Whether the character has a hero alias somewhere on the route. */
  hero: boolean;
  /** How many titles on the route the character appears in. */
  appearances: number;
}

/**
 * Walks the route in order and returns, per node key, the characters who appear for the first
 * time there. Every credit that pairs two names ("Steve Rogers / Captain America", or the same
 * written backwards) links them into one character, whose display name is whichever form the
 * route uses as the alias most often. So Tony Stark in Iron Man (2008) shows as "Iron Man".
 */
export function debutsByNode(nodes: NodeState[]): Map<string, Debut[]> {
  const parent = new Map<string, string>();
  const find = (x: string): string => {
    let r = x;
    while (parent.has(r) && parent.get(r) !== r) r = parent.get(r)!;
    parent.set(x, r);
    return r;
  };
  const union = (a: string, b: string) => {
    const ra = find(a);
    const rb = find(b);
    if (ra !== rb) parent.set(ra, rb);
  };
  const label = new Map<string, string>();
  const aliasVotes = new Map<string, number>();
  const cast = nodes.flatMap((n) => n.Cast ?? []);
  for (const m of cast) {
    const c = norm(m.Character);
    label.set(c, label.get(c) ?? m.Character);
    find(c);
    if (m.Alias) {
      const a = norm(m.Alias);
      label.set(a, label.get(a) ?? m.Alias);
      aliasVotes.set(a, (aliasVotes.get(a) ?? 0) + 1);
      union(c, a);
    }
  }
  // Each character's best-known name: the most-voted alias in its group.
  const best = new Map<string, string>();
  for (const [name, votes] of aliasVotes) {
    const root = find(name);
    const current = best.get(root);
    if (!current || votes > (aliasVotes.get(current) ?? 0)) best.set(root, name);
  }
  const id = (m: CastMember) => find(norm(m.Character));

  const appearances = new Map<string, number>();
  for (const node of nodes) {
    new Set((node.Cast ?? []).map(id)).forEach((k) => appearances.set(k, (appearances.get(k) ?? 0) + 1));
  }

  const seen = new Set<string>();
  const out = new Map<string, Debut[]>();
  for (const node of nodes) {
    const fresh: Debut[] = [];
    for (const member of node.Cast ?? []) {
      const k = id(member);
      if (!k || seen.has(k)) continue;
      seen.add(k);
      const hero = best.get(k);
      fresh.push({ member, node, name: hero ? label.get(hero)! : member.Character, hero: !!hero, appearances: appearances.get(k) ?? 1 });
    }
    if (fresh.length) out.set(node.Key, fresh);
  }
  return out;
}

/** Ranks a chapter's debuts: named heroes and recurring characters first, then billing. */
const score = (d: Debut) => (d.hero ? 2 : 0) + (d.appearances >= 2 ? 1 : 0);

export function rankDebuts(list: Debut[]): Debut[] {
  return list
    .map((d, i) => ({ d, i }))
    .sort((a, b) => score(b.d) - score(a.d) || b.d.appearances - a.d.appearances || a.i - b.i)
    .map((x) => x.d);
}

