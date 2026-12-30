<script setup lang="ts">
import type { MovieItem } from '../../types/movie'

defineProps<{
  movie: MovieItem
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
            Trailer Manifest · {{ movie.trailerManifest.durationSeconds }}s ·
            {{ movie.trailerManifest.colorGradePreset }} ·
            {{ movie.trailerManifest.transitionType }}
          </span>
        </div>
        <button type="button" class="close-btn" @click="emit('close')">×</button>
      </div>
      <div
        class="modal-stage"
        :style="{
          background: `linear-gradient(135deg, ${movie.trailerManifest.palette.primary}, ${movie.trailerManifest.palette.secondary})`
        }"
      >
        <p class="stage-tagline">{{ movie.trailerManifest.tagline }}</p>
        <h2 class="stage-title">{{ movie.trailerManifest.title }}</h2>
        <p class="stage-actor">{{ movie.trailerManifest.featuredActor }}</p>
        <p class="stage-note">
          Clips: {{ movie.trailerManifest.clipIds.join(' → ') }} · Audio: {{ movie.trailerManifest.audioTrackId }}
        </p>
      </div>
    </div>
  </div>
</template>

<style scoped>
.modal-backdrop {
  position: fixed;
  inset: 0;
  z-index: 60;
  background: rgba(4, 7, 12, 0.82);
  backdrop-filter: blur(6px);
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 20px;
}

.modal-card {
  width: min(840px, 100%);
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

.modal-stage {
  aspect-ratio: 16 / 9;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  text-align: center;
  padding: 32px;
  gap: 10px;
}

.stage-tagline {
  margin: 0;
  font-size: 1rem;
  color: rgba(255, 255, 255, 0.86);
}

.stage-title {
  margin: 0;
  font-size: clamp(1.8rem, 4vw, 3rem);
  font-weight: 800;
  letter-spacing: 0.02em;
  color: #fff;
}

.stage-actor {
  margin: 0;
  font-size: 1.05rem;
  font-weight: 600;
  color: var(--accent);
}

.stage-note {
  margin: 12px 0 0;
  font-size: 0.8rem;
  color: rgba(255, 255, 255, 0.65);
}
</style>
