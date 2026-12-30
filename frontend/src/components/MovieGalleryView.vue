<script setup lang="ts">
import { ref } from 'vue'
import { useIntersectionObserver } from '@vueuse/core'
import type { MovieItem } from '../types/movie'
import TrailerPoster from './TrailerPoster.vue'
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
        <article
          class="gallery-card"
          :class="{ selected: expandedId === movie.id }"
          @click="emit('toggle-expand', movie.id)"
        >
          <TrailerPoster
            :manifest="movie.trailerManifest"
            compact
            @play="emit('preview-trailer', movie)"
          />
          <div class="card-body">
            <div class="card-title-row">
              <h3 class="card-title">{{ movie.title }}</h3>
              <span class="card-index">#{{ movie.index }}</span>
            </div>
            <div class="card-meta">
              <span class="genre-pill">{{ movie.genre }}</span>
              <span>{{ movie.year }}</span>
              <span>{{ movie.runtimeMinutes }}m</span>
            </div>
            <div class="card-stats">
              <span class="stat-star">★ {{ movie.score.toFixed(1) }}</span>
              <span class="stat-like">♥ {{ movie.likesCount }}</span>
              <span class="stat-reviews">{{ movie.reviewsCount }} rev</span>
            </div>
          </div>
        </article>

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

.gallery-card {
  background: var(--bg-card);
  border: 1px solid var(--border);
  border-radius: var(--radius);
  padding: 10px;
  cursor: pointer;
  display: flex;
  flex-direction: column;
  gap: 10px;
  transition: border-color 0.16s ease, transform 0.16s ease, background 0.16s ease;
}

.gallery-card:hover {
  border-color: var(--border-strong);
  background: var(--bg-hover);
  transform: translateY(-2px);
}

.gallery-card.selected {
  border-color: var(--accent);
  box-shadow: 0 0 0 1px var(--accent);
}

.card-body {
  display: flex;
  flex-direction: column;
  gap: 7px;
  padding: 0 2px 2px;
}

.card-title-row {
  display: flex;
  justify-content: space-between;
  align-items: baseline;
  gap: 8px;
}

.card-title {
  margin: 0;
  font-size: 0.96rem;
  font-weight: 700;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.card-index {
  font-size: 0.72rem;
  color: var(--text-dim);
  font-variant-numeric: tabular-nums;
  flex-shrink: 0;
}

.card-meta {
  display: flex;
  align-items: center;
  gap: 8px;
  font-size: 0.78rem;
  color: var(--text-muted);
}

.genre-pill {
  padding: 1px 8px;
  border-radius: 999px;
  font-size: 0.72rem;
  font-weight: 600;
  color: var(--accent);
  background: var(--accent-soft);
}

.card-stats {
  display: flex;
  align-items: center;
  gap: 12px;
  font-size: 0.8rem;
  font-variant-numeric: tabular-nums;
}

.stat-star {
  color: var(--star);
  font-weight: 600;
}

.stat-like {
  color: var(--like);
  font-weight: 600;
}

.stat-reviews {
  color: var(--text-dim);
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
