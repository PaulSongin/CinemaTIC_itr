<script setup lang="ts">
import type { MovieItem } from '../types/movie'
import MovieDetailPanel from './MovieDetailPanel.vue'

defineProps<{
  items: MovieItem[]
  expandedId: string | null
  page: number
  pageSize: number
  loading: boolean
}>()

const emit = defineEmits<{
  'toggle-expand': [id: string]
  'update:page': [page: number]
  'preview-trailer': [movie: MovieItem]
}>()
</script>

<template>
  <section class="table-section">
    <div class="table-card">
      <table class="movie-table">
        <thead>
          <tr>
            <th class="col-index">#</th>
            <th>Title</th>
            <th>Genre</th>
            <th>Year</th>
            <th>Director</th>
            <th class="col-num">Likes</th>
            <th class="col-num">Reviews</th>
            <th class="col-num">Score</th>
          </tr>
        </thead>
        <tbody>
          <template v-for="movie in items" :key="movie.id">
            <tr
              class="movie-row"
              :class="{ expanded: expandedId === movie.id }"
              @click="emit('toggle-expand', movie.id)"
            >
              <td class="col-index">{{ movie.index }}</td>
              <td class="col-title">
                <span class="chevron" :class="{ open: expandedId === movie.id }">›</span>
                <span class="title-text">{{ movie.title }}</span>
              </td>
              <td><span class="genre-pill">{{ movie.genre }}</span></td>
              <td class="num-cell">{{ movie.year }}</td>
              <td class="director-cell">{{ movie.director }}</td>
              <td class="col-num like-cell">♥ {{ movie.likesCount }}</td>
              <td class="col-num num-cell">{{ movie.reviewsCount }}</td>
              <td class="col-num star-cell">★ {{ movie.score.toFixed(1) }}</td>
            </tr>
            <tr v-if="expandedId === movie.id" class="detail-row">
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
        </tbody>
      </table>
    </div>

    <nav class="pagination" aria-label="Pagination">
      <button
        type="button"
        class="page-btn"
        :disabled="page <= 1 || loading"
        @click="emit('update:page', 1)"
      >
        « First
      </button>
      <button
        type="button"
        class="page-btn"
        :disabled="page <= 1 || loading"
        @click="emit('update:page', page - 1)"
      >
        ‹ Prev
      </button>
      <span class="page-indicator">
        Page <strong>{{ page }}</strong>
        <span class="page-range">
          (#{{ (page - 1) * pageSize + 1 }}–{{ page * pageSize }})
        </span>
      </span>
      <button
        type="button"
        class="page-btn"
        :disabled="loading"
        @click="emit('update:page', page + 1)"
      >
        Next ›
      </button>
    </nav>
  </section>
</template>

<style scoped>
.table-section {
  display: flex;
  flex-direction: column;
  gap: 16px;
}

.table-card {
  background: var(--bg-elevated);
  border: 1px solid var(--border);
  border-radius: var(--radius);
  overflow-x: auto;
  box-shadow: var(--shadow);
}

.movie-table {
  width: 100%;
  border-collapse: collapse;
  min-width: 780px;
}

.movie-table thead th {
  text-align: left;
  padding: 12px 14px;
  font-size: 0.72rem;
  text-transform: uppercase;
  letter-spacing: 0.08em;
  color: var(--text-dim);
  border-bottom: 1px solid var(--border);
  background: rgba(255, 255, 255, 0.02);
}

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

.pagination {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 10px;
  flex-wrap: wrap;
}

.page-btn {
  padding: 8px 14px;
  border-radius: var(--radius-sm);
  border: 1px solid var(--border);
  background: var(--bg-elevated);
  font-size: 0.86rem;
  font-weight: 600;
  cursor: pointer;
  transition: border-color 0.15s ease, background 0.15s ease;
}

.page-btn:hover:not(:disabled) {
  border-color: var(--accent);
  background: var(--accent-soft);
}

.page-btn:disabled {
  opacity: 0.4;
  cursor: not-allowed;
}

.page-indicator {
  font-size: 0.88rem;
  color: var(--text-muted);
  padding: 0 8px;
}

.page-indicator strong {
  color: var(--text);
}

.page-range {
  color: var(--text-dim);
  margin-left: 4px;
  font-variant-numeric: tabular-nums;
}
</style>
