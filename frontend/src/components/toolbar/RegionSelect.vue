<script setup lang="ts">
import type { LocaleInfo } from '../../types/movie'

defineProps<{
  locales: LocaleInfo[]
  modelValue: string
}>()

const emit = defineEmits<{
  'update:modelValue': [value: string]
}>()
</script>

<template>
  <div class="control-group">
    <label for="region-select" class="control-label">Region</label>
    <select
      id="region-select"
      class="control-input select-input"
      :value="modelValue"
      @change="emit('update:modelValue', ($event.target as HTMLSelectElement).value)"
    >
      <option v-for="loc in locales" :key="loc.code" :value="loc.code">
        {{ loc.displayName }}
      </option>
    </select>
  </div>
</template>

<style scoped>
.control-group {
  display: flex;
  flex-direction: column;
  gap: 3px;
  flex-shrink: 0;
}

.control-label {
  font-size: 0.68rem;
  text-transform: uppercase;
  letter-spacing: 0.08em;
  color: var(--text-dim);
  font-weight: 600;
}

.control-input {
  height: 34px;
  min-width: 146px;
  background: var(--bg-elevated);
  border: 1px solid var(--border);
  border-radius: var(--radius-sm);
  padding: 0 10px;
  font-size: 0.86rem;
  outline: none;
  cursor: pointer;
}

.control-input:focus {
  border-color: var(--accent);
}
</style>
