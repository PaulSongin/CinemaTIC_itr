<script setup lang="ts">
import type { LocaleInfo, ViewMode } from '../types/movie'
import RegionSelect from './toolbar/RegionSelect.vue'
import SeedControl from './toolbar/SeedControl.vue'
import MetricSlider from './toolbar/MetricSlider.vue'
import ViewModeToggle from './toolbar/ViewModeToggle.vue'

defineProps<{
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
</script>

<template>
  <header class="toolbar-shell">
    <div class="toolbar">
      <div class="brand">
        <span class="brand-dot" :class="{ spinning: loading }" />
        <span class="brand-name">CinemaTIC</span>
      </div>

      <RegionSelect
        :locales="locales"
        :model-value="region"
        @update:model-value="emit('update:region', $event)"
      />

      <SeedControl
        :model-value="seed"
        @update:model-value="emit('update:seed', $event)"
        @randomize="emit('randomize-seed')"
      />

      <MetricSlider
        id="likes-range"
        label="Likes"
        :model-value="likes"
        @update:model-value="emit('update:likes', $event)"
      />

      <MetricSlider
        id="reviews-range"
        label="Reviews"
        :model-value="reviews"
        @update:model-value="emit('update:reviews', $event)"
      />

      <ViewModeToggle
        :model-value="viewMode"
        @update:model-value="emit('update:viewMode', $event)"
      />
    </div>
  </header>
</template>

<style scoped>
.toolbar-shell {
  position: sticky;
  top: 0;
  z-index: 40;
  background: rgba(7, 7, 9, 0.92);
  backdrop-filter: blur(18px);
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
  box-shadow: 0 0 14px rgba(229, 9, 20, 0.9);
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
  font-family: 'Bebas Neue', 'Inter', sans-serif;
  font-weight: 400;
  font-size: 1.55rem;
  line-height: 1;
  letter-spacing: 0.1em;
  color: #ffffff;
}
</style>
