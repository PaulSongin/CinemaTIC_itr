<script setup lang="ts">
import { ref } from 'vue'
import { useIntersectionObserver } from '@vueuse/core'
import type { MovieItem } from '../types/movie'
import GalleryCard from './gallery/GalleryCard.vue'
import MovieDetailPanel from './MovieDetailPanel.vue'

const props = defineProps<{
  items: MovieItem[]
  expandedId: string | null
  loadingMore: boolean
}>()

const emit = defineEmits<{
  'toggle-expand': [id: string]
  'load-more': []
  'preview-trailer': [movie: MovieItem]
}>()

const sentinel = ref<HTMLElement | null>(null)

useIntersectionObserver(
  sentinel,
  ([entry]) => {
    if (entry?.isIntersecting && !props.loadingMore && props.items.length > 0) {
      emit('load-more')
    }
  },
  { rootMargin: '260px' }
)
</script>

<template>
  <section class="gallery-section">
    <div class="gallery-grid">
      <template v-for="movie in items" :key="movie.id">
        <GalleryCard
          :movie="movie"
          :selected="expandedId === movie.id"
          @toggle="emit('toggle-expand', $event)"
          @preview-trailer="emit('preview-trailer', $event)"
        />

        <div v-if="expandedId === movie.id" class="gallery-detail-span">
          <div class="detail-box">
            <button
              type="button"
              class="close-detail"
              title="Collapse details"
              @click="emit('toggle-expand', movie.id)"
            >
              ×
            </button>
            <MovieDetailPanel
              :movie="movie"
              @preview-trailer="emit('preview-trailer', $event)"
            />
          </div>
        </div>
      </template>
    </div>

    <div ref="sentinel" class="sentinel">
      <span v-if="loadingMore" class="loading-more">Loading more titles…</span>
    </div>
  </section>
</template>

<style scoped>
.gallery-section {
  display: flex;
  flex-direction: column;
  gap: 18px;
}

.gallery-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(260px, 1fr));
  gap: 16px;
}

.gallery-detail-span {
  grid-column: 1 / -1;
}

.detail-box {
  position: relative;
  background: #0f141f;
  border: 1px solid var(--border-strong);
  border-radius: var(--radius);
  padding: 20px;
  box-shadow: var(--shadow);
}

.close-detail {
  position: absolute;
  top: 10px;
  right: 12px;
  width: 28px;
  height: 28px;
  border-radius: 999px;
  border: 1px solid var(--border);
  background: var(--bg-elevated);
  color: var(--text-muted);
  font-size: 1.1rem;
  line-height: 1;
  cursor: pointer;
}

.close-detail:hover {
  color: var(--text);
  border-color: var(--accent);
}

.sentinel {
  height: 48px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.loading-more {
  font-size: 0.86rem;
  color: var(--text-muted);
}
</style>
