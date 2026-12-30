<script setup lang="ts">
import { clampMetric } from '../../utils/formatters'

defineProps<{
  id: string
  label: string
  modelValue: number
}>()

const emit = defineEmits<{
  'update:modelValue': [value: number]
}>()

function onInput(raw: string) {
  const next = clampMetric(raw)
  if (next !== null) emit('update:modelValue', next)
}
</script>

<template>
  <div class="metric-group">
    <div class="metric-head">
      <label :for="id" class="control-label">{{ label }}</label>
      <input
        type="number"
        min="0"
        max="10"
        step="0.1"
        class="metric-number"
        :value="modelValue"
        @input="onInput(($event.target as HTMLInputElement).value)"
      />
    </div>
    <input
      :id="id"
      type="range"
      min="0"
      max="10"
      step="0.1"
      class="slider"
      :value="modelValue"
      @input="onInput(($event.target as HTMLInputElement).value)"
    />
  </div>
</template>

<style scoped>
.metric-group {
  display: flex;
  flex-direction: column;
  gap: 3px;
  width: 138px;
  flex-shrink: 0;
}

.metric-head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 6px;
}

.control-label {
  font-size: 0.68rem;
  text-transform: uppercase;
  letter-spacing: 0.08em;
  color: var(--text-dim);
  font-weight: 600;
}

.metric-number {
  width: 52px;
  height: 20px;
  padding: 0 4px;
  background: transparent;
  border: 1px solid var(--border);
  border-radius: 5px;
  font-size: 0.78rem;
  text-align: right;
  font-variant-numeric: tabular-nums;
  outline: none;
}

.metric-number:focus {
  border-color: var(--accent);
}

.slider {
  width: 100%;
  accent-color: var(--accent);
  cursor: pointer;
  margin: 4px 0 2px;
}
</style>
