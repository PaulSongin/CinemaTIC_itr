<script setup lang="ts">
import { computed } from 'vue'
import type { MovieItem } from '../../types/movie'
import { getTrailerVideoUrl } from '../../api/movieApi'
import TrailerManifestPlayer from './TrailerManifestPlayer.vue'

const props = defineProps<{
  movie: MovieItem
  region: string
  seed: string
  videoRenderingReady: boolean
}>()

const emit = defineEmits<{
  close: []
}>()

const downloadUrl = computed(() => getTrailerVideoUrl(props.region, props.seed, props.movie.index))
</script>

<template>
  <div class="modal-backdrop" @click="emit('close')">
    <div class="modal-card" @click.stop>
      <div class="modal-header">
        <div>
          <h3>{{ movie.title }}</h3>
          <span class="modal-sub">
            {{ videoRenderingReady ? 'Instant Clip Sequence' : 'Interactive Manifest Player' }} ·
            {{ movie.trailerManifest.durationSeconds }}s ·
            {{ movie.trailerManifest.colorGradePreset }} ·
            {{ movie.trailerManifest.transitionType }}
          </span>
        </div>
        <div class="header-actions">
          <a
            v-if="videoRenderingReady"
            :href="downloadUrl"
            target="_blank"
            rel="noopener"
            class="dl-link"
          >
            Download MP4
          </a>
          <button type="button" class="close-btn" @click="emit('close')">×</button>
        </div>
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

.header-actions {
  display: flex;
  align-items: center;
  gap: 10px;
}

.dl-link {
  font-size: 0.78rem;
  font-weight: 600;
  color: var(--text);
  text-decoration: none;
  padding: 6px 12px;
  border-radius: 999px;
  border: 1px solid var(--border-strong);
  background: var(--bg-card);
}

.dl-link:hover {
  border-color: var(--accent);
  color: var(--accent);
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
