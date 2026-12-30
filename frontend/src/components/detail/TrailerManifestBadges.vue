<script setup lang="ts">
import type { TrailerManifest } from '../../types/movie'

defineProps<{
  manifest: TrailerManifest
}>()
</script>

<template>
  <div class="manifest-meta">
    <span>Clips: {{ manifest.clipIds.join(', ') }}</span>
    <span>Transition: {{ manifest.transitionType }}</span>
    <span>Speed: {{ manifest.speedFactor }}x</span>
    <span>Audio: {{ manifest.audioTrackId }}</span>
  </div>
</template>

<style scoped>
.manifest-meta {
  display: flex;
  flex-wrap: wrap;
  gap: 6px;
  font-size: 0.72rem;
  color: var(--text-dim);
}

.manifest-meta span {
  padding: 2px 8px;
  border-radius: 5px;
  background: rgba(255, 255, 255, 0.04);
  border: 1px solid var(--border);
}
</style>
