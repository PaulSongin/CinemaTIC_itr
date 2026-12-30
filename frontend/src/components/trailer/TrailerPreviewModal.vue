<script setup lang="ts">
import type { MovieItem } from '../../types/movie'
import TrailerManifestPlayer from './TrailerManifestPlayer.vue'

defineProps<{
  movie: MovieItem
  region: string
  seed: string
  videoRenderingReady: boolean
}>()

const emit = defineEmits<{
  close: []
}>()
</script>

<template>
  <div class="modal-backdrop" @click="emit('close')">
    <div class="modal-card" @click.stop>
      <div class="modal-header">
        <div>
          <h3>{{ movie.title }}</h3>
          <span class="modal-sub">
            {{ videoRenderingReady ? 'FFmpeg MP4 Render' : 'Interactive Manifest Player' }} ·
            {{ movie.trailerManifest.durationSeconds }}s ·
            {{ movie.trailerManifest.colorGradePreset }} ·
            {{ movie.trailerManifest.transitionType }}
          </span>
        </div>
        <button type="button" class="close-btn" @click="emit('close')">×</button>
      </div>
      <TrailerManifestPlayer
        :movie="movie"
        :region="region"
        :seed="seed"
        :video-rendering-ready="videoRenderingReady"
      />
    </div>
  </div>
</template>

<style scoped>
.modal-backdrop {
  position: fixed;
  inset: 0;
  z-index: 60;
  background: rgba(4, 7, 12, 0.84);
  backdrop-filter: blur(6px);
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 20px;
}

.modal-card {
  width: min(880px, 100%);
  background: var(--bg-elevated);
  border: 1px solid var(--border-strong);
  border-radius: var(--radius);
  overflow: hidden;
  box-shadow: var(--shadow);
}

.modal-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 14px 18px;
  border-bottom: 1px solid var(--border);
}

.modal-header h3 {
  margin: 0;
  font-size: 1.05rem;
}

.modal-sub {
  font-size: 0.78rem;
  color: var(--text-dim);
}

.close-btn {
  width: 32px;
  height: 32px;
  border-radius: 999px;
  border: 1px solid var(--border);
  background: var(--bg-card);
  color: var(--text);
  font-size: 1.2rem;
  cursor: pointer;
}
</style>
