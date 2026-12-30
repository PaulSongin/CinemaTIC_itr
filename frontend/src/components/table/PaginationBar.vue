<script setup lang="ts">
defineProps<{
  page: number
  pageSize: number
  loading: boolean
}>()

const emit = defineEmits<{
  'update:page': [page: number]
}>()
</script>

<template>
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
</template>

<style scoped>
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
