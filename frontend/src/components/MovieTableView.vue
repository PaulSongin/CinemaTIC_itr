<script setup lang="ts">
import type { MovieItem } from '../types/movie'
import MovieTableRow from './table/MovieTableRow.vue'
import PaginationBar from './table/PaginationBar.vue'
import ExportZipButton from './table/ExportZipButton.vue'

defineProps<{
  items: MovieItem[]
  expandedId: string | null
  page: number
  pageSize: number
  loading: boolean
  exporting: boolean
}>()

const emit = defineEmits<{
  'toggle-expand': [id: string]
  'update:page': [page: number]
  'preview-trailer': [movie: MovieItem]
  'export-zip': []
}>()
</script>

<template>
  <section class="table-section">
    <div class="table-actions">
      <span class="table-summary">
        Page {{ page }} · Showing #{{ (page - 1) * pageSize + 1 }}–{{ page * pageSize }}
      </span>
      <ExportZipButton
        :exporting="exporting"
        :disabled="loading || items.length === 0"
        @export="emit('export-zip')"
      />
    </div>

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
          <MovieTableRow
            v-for="movie in items"
            :key="movie.id"
            :movie="movie"
            :expanded="expandedId === movie.id"
            @toggle="emit('toggle-expand', $event)"
            @preview-trailer="emit('preview-trailer', $event)"
          />
        </tbody>
      </table>
    </div>

    <PaginationBar
      :page="page"
      :page-size="pageSize"
      :loading="loading"
      @update:page="emit('update:page', $event)"
    />
  </section>
</template>

<style scoped>
.table-section {
  display: flex;
  flex-direction: column;
  gap: 14px;
}

.table-actions {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  flex-wrap: wrap;
}

.table-summary {
  font-size: 0.84rem;
  color: var(--text-dim);
  font-variant-numeric: tabular-nums;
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

.col-index {
  width: 64px;
}

.col-num {
  text-align: right;
}
</style>
