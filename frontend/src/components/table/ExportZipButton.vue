<script setup lang="ts">
defineProps<{
  exporting: boolean
  disabled?: boolean
}>()

const emit = defineEmits<{
  export: []
}>()
</script>

<template>
  <button
    type="button"
    class="export-btn"
    :disabled="disabled || exporting"
    @click="emit('export')"
  >
    <svg width="15" height="15" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
      <path d="M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4" />
      <polyline points="7 10 12 15 17 10" />
      <line x1="12" y1="15" x2="12" y2="3" />
    </svg>
    <span>{{ exporting ? 'Exporting…' : 'Export ZIP' }}</span>
  </button>
</template>

<style scoped>
.export-btn {
  display: inline-flex;
  align-items: center;
  gap: 7px;
  padding: 7px 14px;
  border-radius: var(--radius-sm);
  border: 1px solid var(--accent);
  background: var(--accent-soft);
  color: var(--accent);
  font-size: 0.84rem;
  font-weight: 600;
  cursor: pointer;
  transition: background 0.15s ease, color 0.15s ease;
}

.export-btn:hover:not(:disabled) {
  background: var(--accent);
  color: #06131f;
}

.export-btn:disabled {
  opacity: 0.45;
  cursor: not-allowed;
}
</style>
