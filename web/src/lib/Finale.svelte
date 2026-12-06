<script lang="ts">
  import { daysUntil, formatDate } from './phases';
  import type { Finale } from './types';

  // Where the road ends: big type, Doom green, no artwork (the film isn't out yet).
  let { finale }: { finale: Finale } = $props();
  const days = $derived(daysUntil(finale.ReleaseDate));
</script>

<section class="finale" aria-label="{finale.Title}, {days} days away">
  <p class="kicker">The road ends here</p>
  <p class="title">{finale.Title}</p>
  <p class="when">
    {#if days > 0}<strong>{days}</strong> {days === 1 ? 'day' : 'days'} · {/if}In theaters {formatDate(finale.ReleaseDate)}
  </p>
</section>

<style>
  .finale {
    display: grid;
    justify-items: center;
    gap: 6px;
    padding: 56px 18px 64px;
    text-align: center;
    border-radius: var(--radius);
    background:
      radial-gradient(60% 80% at 50% 0%, rgba(92, 227, 154, 0.16), transparent 70%),
      var(--halftone) 0 0 / 7px 7px,
      #07130d;
    border: 1px solid rgba(92, 227, 154, 0.3);
  }
  .kicker {
    margin: 0;
    font-family: var(--display);
    font-weight: 800;
    font-size: 15px;
    letter-spacing: 0.26em;
    text-transform: uppercase;
    color: var(--doom);
  }
  .title {
    margin: 0;
    font-family: var(--display);
    font-weight: 800;
    font-size: clamp(48px, 11vw, 132px);
    line-height: 0.85;
    text-transform: uppercase;
    text-wrap: balance;
  }
  .when {
    margin: 8px 0 0;
    font-family: var(--display);
    font-weight: 700;
    font-size: 19px;
    letter-spacing: 0.1em;
    text-transform: uppercase;
    color: var(--muted);
  }
  .when strong {
    color: var(--doom);
  }
</style>
