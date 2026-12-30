<script setup lang="ts">
import type { MovieItem } from '../../types/movie'
import TrailerPoster from '../TrailerPoster.vue'

defineProps<{
  movie: MovieItem
  selected: boolean
}>()

const emit = defineEmits<{
  toggle: [id: string]
  'preview-trailer': [movie: MovieItem]
}>()
</script>

<template>
  <article
    class="gallery-card"
    :class="{ selected }"
    @click="emit('toggle', movie.id)"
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
        <span v-if="movie.mediaType === 'series'" class="series-pill">
          {{ movie.seasonsLabel || movie.mediaTypeLabel }}
        </span>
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
</template>

<style scoped>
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
  border-color: rgba(229, 9, 20, 0.45);
  background: var(--bg-hover);
  transform: translateY(-3px);
  box-shadow: 0 12px 30px rgba(0, 0, 0, 0.65);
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

.series-pill {
  padding: 1px 7px;
  border-radius: 999px;
  font-size: 0.68rem;
  font-weight: 700;
  color: #ffc933;
  background: rgba(255, 184, 0, 0.14);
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
</style>
