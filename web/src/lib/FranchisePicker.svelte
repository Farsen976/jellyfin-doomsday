<script lang="ts">
  // The first screen once there's more than one franchise: tick the ones you want. Franchises you
  // already have titles for start ticked, so most people only press the button.
  import PackEmblem from './PackEmblem.svelte';
  import type { PackSummary } from './types';

  let {
    packs,
    owned,
    chosen,
    onsave,
    oncancel,
  }: {
    packs: PackSummary[];
    owned: Record<string, number>;
    /** The current choice when editing; null on first run. */
    chosen: string[] | null;
    onsave: (ids: string[]) => Promise<void>;
    oncancel?: () => void;
  } = $props();

  function initial(): string[] {
    if (chosen?.length) return chosen;
    const have = packs.filter((p) => (owned[p.Id] ?? 0) > 0).map((p) => p.Id);
    return have.length ? have : [packs[0].Id];
  }

  let picked = $state(new Set(initial()));
  let busy = $state(false);
  let error = $state<string | null>(null);

  // Most-owned first, so the franchises people care about lead.
  const ordered = $derived([...packs].sort((a, b) => (owned[b.Id] ?? 0) - (owned[a.Id] ?? 0) || a.Name.localeCompare(b.Name)));

  function toggle(id: string) {
    const next = new Set(picked);
    if (next.has(id)) next.delete(id);
    else next.add(id);
    picked = next;
  }

  async function save() {
    busy = true;
    error = null;
    try {
      // Keep the on-screen order so the switcher matches what people saw here.
      await onsave(ordered.filter((p) => picked.has(p.Id)).map((p) => p.Id));
    } catch {
      error = 'Couldn’t save that. Try again.';
      busy = false;
    }
  }
</script>

<section class="picker">
  <p class="eyebrow">Choose your roads</p>
  <h1>What are you watching?</h1>
  <p class="hint">
    {chosen ? 'Pick the franchises to show.' : 'We ticked the ones you already have.'} You can change this any time.
  </p>

  <div class="grid">
    {#each ordered as p (p.Id)}
      {@const have = owned[p.Id] ?? 0}
      <button type="button" class="card" style:--c={p.Theme.Accent} aria-pressed={picked.has(p.Id)} onclick={() => toggle(p.Id)}>
        <span class="check" aria-hidden="true">
          <svg viewBox="0 0 16 16" width="12" height="12"><path d="M3 8.5l3 3 7-7" fill="none" stroke="currentColor" stroke-width="2.4" stroke-linecap="round" stroke-linejoin="round" /></svg>
        </span>
        <span class="glyph"><PackEmblem emblem={p.Theme.Emblem} color="var(--c)" size={30} /></span>
        <span class="name">{p.Name}</span>
        <span class="own">{have ? `You have ${have} of ${p.Titles}` : `None on this server · ${p.Titles} titles`}</span>
        <span class="meter"><i style:width="{(100 * have) / Math.max(1, p.Titles)}%"></i></span>
      </button>
    {/each}
  </div>

  <div class="bar">
    <span class="count" aria-live="polite">
      {#if error}{error}{:else if picked.size === 0}Pick at least one{:else if picked.size === 1}1 franchise{:else}{picked.size} franchises{/if}
    </span>
    <div class="actions">
      {#if oncancel}<button class="btn" type="button" onclick={oncancel} disabled={busy}>Cancel</button>{/if}
      <button class="btn primary" type="button" onclick={save} disabled={busy || picked.size === 0}>{busy ? 'Saving…' : 'Show my roads'}</button>
    </div>
  </div>
</section>

<style>
  .picker {
    max-width: 980px;
    margin: 0 auto;
    padding: max(72px, 10vh) max(18px, env(safe-area-inset-right)) 64px max(18px, env(safe-area-inset-left));
  }
  h1 {
    margin: 8px 0 6px;
    font-family: var(--display);
    font-weight: 800;
    font-size: clamp(36px, 7vw, 60px);
    line-height: 0.95;
    text-transform: uppercase;
  }
  .hint {
    margin: 0 0 26px;
    color: var(--muted);
  }
  .grid {
    display: grid;
    grid-template-columns: repeat(auto-fill, minmax(200px, 1fr));
    gap: 12px;
  }
  .card {
    position: relative;
    display: grid;
    gap: 8px;
    min-width: 0;
    padding: 16px 16px 14px;
    text-align: left;
    color: var(--fg);
    background: var(--ink-2);
    border: 2px solid var(--line);
    border-radius: 10px;
    cursor: pointer;
    transition: border-color 0.15s ease, background 0.15s ease;
  }
  .card:hover {
    background: var(--ink-3);
  }
  .card[aria-pressed='true'] {
    border-color: var(--c);
  }
  .glyph {
    display: grid;
    place-items: center;
    width: 44px;
    height: 44px;
    border-radius: 8px;
    background: color-mix(in srgb, var(--c) 18%, transparent);
  }
  .name {
    font-family: var(--display);
    font-weight: 800;
    font-size: 23px;
    line-height: 1;
    text-transform: uppercase;
    letter-spacing: 0.02em;
  }
  .own {
    font-size: 13px;
    color: var(--muted);
    font-variant-numeric: tabular-nums;
  }
  .meter {
    height: 5px;
    border-radius: 3px;
    background: var(--line);
    overflow: hidden;
  }
  .meter i {
    display: block;
    height: 100%;
    background: var(--c);
  }
  .check {
    position: absolute;
    top: 12px;
    right: 12px;
    display: grid;
    place-items: center;
    width: 22px;
    height: 22px;
    border-radius: 50%;
    border: 2px solid var(--line-strong);
    color: transparent;
    transition: background 0.15s ease;
  }
  .card[aria-pressed='true'] .check {
    background: var(--c);
    border-color: var(--c);
    color: var(--ink);
  }
  .bar {
    display: flex;
    flex-wrap: wrap;
    gap: 12px 20px;
    align-items: center;
    justify-content: space-between;
    margin-top: 22px;
    padding-top: 18px;
    border-top: 1px solid var(--line);
  }
  .count {
    color: var(--muted);
  }
  .actions {
    display: flex;
    gap: 10px;
  }
  @media (prefers-reduced-motion: reduce) {
    .card,
    .check {
      transition: none;
    }
  }
</style>
