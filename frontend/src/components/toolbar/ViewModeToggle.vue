<script setup lang="ts">
import type { ViewMode } from '../../types/movie'

defineProps<{
  modelValue: ViewMode
}>()

const emit = defineEmits<{
  'update:modelValue': [value: ViewMode]
}>()
</script>

<template>
  <div class="view-toggle" role="group" aria-label="View mode">
    <button
      type="button"
      class="toggle-btn"
      :class="{ active: modelValue === 'table' }"
      @click="emit('update:modelValue', 'table')"
    >
      Table
    </button>
    <button
      type="button"
      class="toggle-btn"
      :class="{ active: modelValue === 'gallery' }"
      @click="emit('update:modelValue', 'gallery')"
    >
      Gallery
    </button>
  </div>
</template>

<style scoped>
.view-toggle {
  display: inline-flex;
  align-items: center;
  background: var(--bg-elevated);
  border: 1px solid var(--border);
  border-radius: var(--radius-sm);
  padding: 3px;
  margin-left: auto;
  flex-shrink: 0;
}

.toggle-btn {
  border: none;
  background: transparent;
  color: var(--text-muted);
  padding: 6px 14px;
  border-radius: 5px;
  font-size: 0.84rem;
  font-weight: 600;
  cursor: pointer;
}

.toggle-btn.active {
  background: var(--accent);
  color: #ffffff;
  box-shadow: 0 2px 10px rgba(229, 9, 20, 0.45);
}
</style>
