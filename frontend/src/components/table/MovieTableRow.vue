<script setup lang="ts">
import type { MovieItem } from '../../types/movie'
import MovieDetailPanel from '../MovieDetailPanel.vue'

defineProps<{
  movie: MovieItem
  expanded: boolean
}>()

const emit = defineEmits<{
  toggle: [id: string]
  'preview-trailer': [movie: MovieItem]
}>()
</script>

<template>
  <tr
    class="movie-row"
    :class="{ expanded }"
    @click="emit('toggle', movie.id)"
  >
    <td class="col-index">{{ movie.index }}</td>
    <td class="col-title">
      <span class="chevron" :class="{ open: expanded }">›</span>
      <span class="title-text">{{ movie.title }}</span>
      <span v-if="movie.mediaType === 'series'" class="series-badge">
        {{ movie.seasonsLabel || movie.mediaTypeLabel }}
      </span>
    </td>
    <td><span class="genre-pill">{{ movie.genre }}</span></td>
    <td class="num-cell">{{ movie.year }}</td>
    <td class="director-cell">{{ movie.director }}</td>
    <td class="col-num like-cell">♥ {{ movie.likesCount }}</td>
    <td class="col-num num-cell">{{ movie.reviewsCount }}</td>
    <td class="col-num star-cell">★ {{ movie.score.toFixed(1) }}</td>
  </tr>
  <tr v-if="expanded" class="detail-row">
    <td colspan="8">
      <div class="detail-wrapper">
        <MovieDetailPanel
          :movie="movie"
          @preview-trailer="emit('preview-trailer', $event)"
        />
      </div>
    </td>
  </tr>
</template>

<style scoped>
.movie-row {
  cursor: pointer;
  border-bottom: 1px solid rgba(37, 48, 71, 0.65);
  transition: background 0.14s ease;
}

.movie-row:hover {
  background: var(--bg-hover);
}

.movie-row.expanded {
  background: rgba(56, 189, 248, 0.08);
}

.movie-row td {
  padding: 11px 14px;
  font-size: 0.9rem;
}

.col-index {
  width: 64px;
  color: var(--text-dim);
  font-variant-numeric: tabular-nums;
}

.col-title {
  display: flex;
  align-items: center;
  gap: 8px;
  font-weight: 600;
}

.chevron {
  display: inline-block;
  color: var(--text-dim);
  font-size: 1.05rem;
  transition: transform 0.16s ease, color 0.16s ease;
}

.chevron.open {
  transform: rotate(90deg);
  color: var(--accent);
}

.series-badge {
  font-size: 0.68rem;
  font-weight: 700;
  padding: 1px 6px;
  border-radius: 999px;
  background: rgba(168, 85, 247, 0.16);
  border: 1px solid rgba(168, 85, 247, 0.42);
  color: #d8b4fe;
  flex-shrink: 0;
}

.genre-pill {
  display: inline-block;
  padding: 2px 9px;
  border-radius: 999px;
  font-size: 0.76rem;
  font-weight: 600;
  color: var(--accent);
  background: var(--accent-soft);
}

.director-cell {
  color: var(--text-muted);
}

.col-num {
  text-align: right;
  font-variant-numeric: tabular-nums;
}

.num-cell {
  font-variant-numeric: tabular-nums;
  color: var(--text-muted);
}

.like-cell {
  color: var(--like);
  font-weight: 600;
}

.star-cell {
  color: var(--star);
  font-weight: 600;
}

.detail-row td {
  padding: 0;
  background: #0f141f;
  border-bottom: 1px solid var(--border-strong);
}

.detail-wrapper {
  padding: 18px 20px;
}
</style>
