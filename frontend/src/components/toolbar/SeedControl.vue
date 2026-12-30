<script setup lang="ts">
defineProps<{
  modelValue: string
}>()

const emit = defineEmits<{
  'update:modelValue': [value: string]
  randomize: []
}>()
</script>

<template>
  <div class="control-group seed-group">
    <label for="seed-input" class="control-label">Seed</label>
    <div class="seed-row">
      <input
        id="seed-input"
        type="text"
        class="seed-input"
        :value="modelValue"
        placeholder="42"
        spellcheck="false"
        @input="emit('update:modelValue', ($event.target as HTMLInputElement).value)"
      />
      <button
        type="button"
        class="icon-btn"
        title="Generate random 64-bit seed"
        @click="emit('randomize')"
      >
        <svg width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2">
          <path d="M16 3h5v5" />
          <path d="M4 20 21 3" />
          <path d="M21 16v5h-5" />
          <path d="M15 15 21 21" />
          <path d="M4 4 9 9" />
        </svg>
      </button>
    </div>
  </div>
</template>

<style scoped>
.seed-group {
  display: flex;
  flex-direction: column;
  gap: 3px;
  flex: 1 1 210px;
  min-width: 190px;
  max-width: 300px;
}

.control-label {
  font-size: 0.68rem;
  text-transform: uppercase;
  letter-spacing: 0.08em;
  color: var(--text-dim);
  font-weight: 600;
}

.seed-row {
  display: flex;
  align-items: center;
  gap: 6px;
}

.seed-input {
  width: 100%;
  height: 34px;
  background: var(--bg-elevated);
  border: 1px solid var(--border);
  border-radius: var(--radius-sm);
  padding: 0 10px;
  font-size: 0.86rem;
  font-variant-numeric: tabular-nums;
  outline: none;
}

.seed-input:focus {
  border-color: var(--accent);
}

.icon-btn {
  height: 34px;
  width: 34px;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  border-radius: var(--radius-sm);
  border: 1px solid var(--border);
  background: var(--bg-elevated);
  color: var(--accent);
  cursor: pointer;
  flex-shrink: 0;
}

.icon-btn:hover {
  background: var(--accent-soft);
  border-color: var(--accent);
}
</style>
