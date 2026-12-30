<script setup lang="ts">
import type { LocaleInfo, ViewMode } from '../types/movie'

const props = defineProps<{
  locales: LocaleInfo[]
  region: string
  seed: string
  likes: number
  reviews: number
  viewMode: ViewMode
  loading: boolean
}>()

const emit = defineEmits<{
  'update:region': [value: string]
  'update:seed': [value: string]
  'update:likes': [value: number]
  'update:reviews': [value: number]
  'update:viewMode': [value: ViewMode]
  'randomize-seed': []
}>()

function onNumberInput(raw: string, event: 'update:likes' | 'update:reviews') {
  const parsed = Number.parseFloat(raw)
  if (Number.isNaN(parsed)) return
  const clamped = Math.max(0, Math.min(10, Math.round(parsed * 10) / 10))
  if (event === 'update:likes') {
    emit('update:likes', clamped)
  } else {
    emit('update:reviews', clamped)
  }
}
</script>

<template>
  <header class="toolbar-shell">
    <div class="toolbar">
      <div class="brand">
        <span class="brand-dot" :class="{ spinning: props.loading }" />
        <span class="brand-name">CinemaTIC</span>
      </div>

      <div class="control-group region-group">
        <label for="region-select" class="control-label">Region</label>
        <select
          id="region-select"
          class="control-input select-input"
          :value="props.region"
          @change="emit('update:region', ($event.target as HTMLSelectElement).value)"
        >
          <option v-for="loc in props.locales" :key="loc.code" :value="loc.code">
            {{ loc.displayName }}
          </option>
        </select>
      </div>

      <div class="control-group seed-group">
        <label for="seed-input" class="control-label">Seed</label>
        <div class="seed-row">
          <input
            id="seed-input"
            type="text"
            class="control-input seed-input"
            :value="props.seed"
            placeholder="42"
            spellcheck="false"
            @input="emit('update:seed', ($event.target as HTMLInputElement).value)"
          />
          <button
            type="button"
            class="icon-btn"
            title="Generate random 64-bit seed"
            @click="emit('randomize-seed')"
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

      <div class="control-group metric-group">
        <div class="metric-head">
          <label for="likes-range" class="control-label">Likes</label>
          <input
            type="number"
            min="0"
            max="10"
            step="0.1"
            class="metric-number"
            :value="props.likes"
            @input="onNumberInput(($event.target as HTMLInputElement).value, 'update:likes')"
          />
        </div>
        <input
          id="likes-range"
          type="range"
          min="0"
          max="10"
          step="0.1"
          class="slider"
          :value="props.likes"
          @input="onNumberInput(($event.target as HTMLInputElement).value, 'update:likes')"
        />
      </div>

      <div class="control-group metric-group">
        <div class="metric-head">
          <label for="reviews-range" class="control-label">Reviews</label>
          <input
            type="number"
            min="0"
            max="10"
            step="0.1"
            class="metric-number"
            :value="props.reviews"
            @input="onNumberInput(($event.target as HTMLInputElement).value, 'update:reviews')"
          />
        </div>
        <input
          id="reviews-range"
          type="range"
          min="0"
          max="10"
          step="0.1"
          class="slider"
          :value="props.reviews"
          @input="onNumberInput(($event.target as HTMLInputElement).value, 'update:reviews')"
        />
      </div>

      <div class="view-toggle" role="group" aria-label="View mode">
        <button
          type="button"
          class="toggle-btn"
          :class="{ active: props.viewMode === 'table' }"
          @click="emit('update:viewMode', 'table')"
        >
          Table
        </button>
        <button
          type="button"
          class="toggle-btn"
          :class="{ active: props.viewMode === 'gallery' }"
          @click="emit('update:viewMode', 'gallery')"
        >
          Gallery
        </button>
      </div>
    </div>
  </header>
</template>

<style scoped>
.toolbar-shell {
  position: sticky;
  top: 0;
  z-index: 40;
  background: rgba(11, 14, 20, 0.88);
  backdrop-filter: blur(14px);
  border-bottom: 1px solid var(--border);
}

.toolbar {
  max-width: 1440px;
  margin: 0 auto;
  padding: 12px 20px;
  display: flex;
  flex-direction: row;
  align-items: center;
  gap: 16px;
  overflow-x: auto;
  flex-wrap: nowrap;
}

.brand {
  display: flex;
  align-items: center;
  gap: 9px;
  padding-right: 8px;
  flex-shrink: 0;
}

.brand-dot {
  width: 10px;
  height: 10px;
  border-radius: 999px;
  background: var(--accent);
  box-shadow: 0 0 12px rgba(56, 189, 248, 0.8);
}

.brand-dot.spinning {
  animation: pulse 0.9s ease-in-out infinite alternate;
}

@keyframes pulse {
  from {
    transform: scale(0.8);
    opacity: 0.55;
  }
  to {
    transform: scale(1.25);
    opacity: 1;
  }
}

.brand-name {
  font-weight: 700;
  font-size: 1rem;
  letter-spacing: 0.03em;
  color: var(--text);
}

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
  background: var(--bg-elevated);
  border: 1px solid var(--border);
  border-radius: var(--radius-sm);
  padding: 0 10px;
  font-size: 0.86rem;
  outline: none;
  transition: border-color 0.15s ease;
}

.control-input:focus {
  border-color: var(--accent);
}

.select-input {
  min-width: 146px;
  cursor: pointer;
}

.seed-group {
  flex: 1 1 210px;
  min-width: 190px;
  max-width: 300px;
}

.seed-row {
  display: flex;
  align-items: center;
  gap: 6px;
}

.seed-input {
  width: 100%;
  font-variant-numeric: tabular-nums;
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
  transition: background 0.15s ease, border-color 0.15s ease;
}

.icon-btn:hover {
  background: var(--accent-soft);
  border-color: var(--accent);
}

.metric-group {
  width: 138px;
}

.metric-head {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 6px;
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
  transition: background 0.15s ease, color 0.15s ease;
}

.toggle-btn.active {
  background: var(--accent);
  color: #06131f;
}
</style>
