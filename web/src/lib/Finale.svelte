<script lang="ts">
  import { characterPhotoUrl } from './art';
  import { daysUntil, formatDate } from './phases';
  import type { Character, Finale } from './types';

  // Where the road ends: big type, Doom green, and who's waiting there (locked until release).
  let { finale, characters = [] }: { finale: Finale; characters?: Character[] } = $props();
  const days = $derived(daysUntil(finale.ReleaseDate));
  const released = $derived(days <= 0);
</script>

<section class="finale" aria-label="{finale.Title}, {days} days away">
  <p class="kicker">The road ends here</p>
  <p class="title">{finale.Title}</p>
  <p class="when">
    {#if days > 0}<strong>{days}</strong> {days === 1 ? 'day' : 'days'} · {/if}In theaters {formatDate(finale.ReleaseDate)}
  </p>
  {#if characters.length}
    <div class="intro">
      <p class="label">Introducing</p>
      <ul>
        {#each characters as c (c.Name)}
          <li class:released>
            <span class="face"><img src={characterPhotoUrl(c, 240)} alt="" loading="lazy" /></span>
            <span class="name">{c.Name}</span>
            <span class="actor">{c.Actor}</span>
          </li>
        {/each}
      </ul>
    </div>
  {/if}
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
  .intro {
    display: grid;
    justify-items: center;
    gap: 12px;
    margin-top: 26px;
  }
  .label {
    margin: 0;
    font-family: var(--display);
    font-weight: 800;
    font-size: 14px;
    letter-spacing: 0.24em;
    text-transform: uppercase;
    color: var(--muted);
  }
  ul {
    display: flex;
    flex-wrap: wrap;
    justify-content: center;
    gap: 22px;
    margin: 0;
    padding: 0;
    list-style: none;
  }
  li {
    display: grid;
    justify-items: center;
    gap: 4px;
  }
  .face {
    width: 116px;
    height: 116px;
    border-radius: 50%;
    overflow: hidden;
    background: #0b1a12;
    box-shadow: 0 0 0 3px rgba(92, 227, 154, 0.55), 0 0 40px rgba(92, 227, 154, 0.25);
  }
  .face img {
    width: 100%;
    height: 100%;
    object-fit: cover;
    object-position: center 20%;
    filter: grayscale(1) brightness(0.65) sepia(0.4) hue-rotate(80deg) saturate(1.6);
  }
  .released .face img {
    filter: none;
  }
  .name {
    margin-top: 6px;
    font-family: var(--display);
    font-weight: 800;
    font-size: 26px;
    line-height: 1;
    letter-spacing: 0.04em;
    text-transform: uppercase;
    color: var(--doom);
  }
  .actor {
    font-size: 13px;
    color: var(--muted);
  }
</style>
