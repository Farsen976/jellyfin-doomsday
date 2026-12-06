<script lang="ts">
  import { onDestroy } from 'svelte';

  // Counts down to local midnight at the start of the release date (the viewer's own time zone).
  let { date, title }: { date: string; title: string } = $props();

  const target = $derived(new Date(date + 'T00:00:00').getTime());
  let now = $state(Date.now());
  const timer = setInterval(() => (now = Date.now()), 1000);
  onDestroy(() => clearInterval(timer));

  const left = $derived(Math.max(0, target - now));
  const parts = $derived([
    { label: 'Days', value: Math.floor(left / 86_400_000) },
    { label: 'Hours', value: Math.floor(left / 3_600_000) % 24 },
    { label: 'Minutes', value: Math.floor(left / 60_000) % 60 },
    { label: 'Seconds', value: Math.floor(left / 1000) % 60 },
  ]);
  const released = $derived(left === 0);

  // Screen readers get a calm summary that changes once a minute, not every second.
  const spoken = $derived(
    released ? `${title} is out now` : `${parts[0].value} days, ${parts[1].value} hours and ${parts[2].value} minutes until ${title}`,
  );
  const pad = (n: number) => String(n).padStart(2, '0');
</script>

<div class="countdown" role="timer" aria-label={spoken}>
  {#if released}
    <p class="out">Out now</p>
  {:else}
    {#each parts as p, i (p.label)}
      <div class="unit" class:lead={i === 0} aria-hidden="true">
        <span class="num">
          {#key p.value}<span class="digits">{i === 0 ? p.value : pad(p.value)}</span>{/key}
        </span>
        <span class="label">{p.label}</span>
      </div>
      {#if i < parts.length - 1}<span class="sep" aria-hidden="true">:</span>{/if}
    {/each}
  {/if}
</div>

<style>
  .countdown {
    display: flex;
    align-items: flex-start;
    gap: 6px;
  }
  .unit {
    display: grid;
    justify-items: center;
    gap: 6px;
    min-width: 0;
  }
  .num {
    display: grid;
    place-items: center;
    min-width: 1.3em;
    padding: 6px 10px 4px;
    border-radius: 12px;
    background: rgba(0, 0, 0, 0.35);
    border: 1px solid rgba(66, 227, 155, 0.18);
    font-family: var(--display);
    font-weight: 800;
    font-size: clamp(34px, 4.4vw, 52px);
    line-height: 1;
    font-variant-numeric: tabular-nums;
    color: var(--fg);
    overflow: hidden;
  }
  .lead .num {
    color: var(--green);
    border-color: rgba(66, 227, 155, 0.45);
    text-shadow: 0 0 22px var(--glow);
  }
  .digits {
    display: block;
    animation: tick 0.35s ease-out;
  }
  @keyframes tick {
    from {
      transform: translateY(-35%);
      opacity: 0;
    }
  }
  .label {
    font-size: 10px;
    font-weight: 700;
    letter-spacing: 0.16em;
    text-transform: uppercase;
    color: var(--muted);
  }
  .sep {
    font-family: var(--display);
    font-weight: 800;
    font-size: clamp(28px, 3.6vw, 42px);
    line-height: 1.25;
    color: var(--dim);
  }
  .out {
    margin: 0;
    font-family: var(--display);
    font-weight: 800;
    font-size: clamp(48px, 6vw, 72px);
    line-height: 0.9;
    text-transform: uppercase;
    color: var(--green);
    text-shadow: 0 0 28px var(--glow);
  }
  @media (max-width: 420px) {
    .num {
      padding: 5px 7px 3px;
    }
    .sep {
      display: none;
    }
    .countdown {
      gap: 8px;
    }
  }
</style>
