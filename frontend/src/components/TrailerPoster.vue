<script setup lang="ts">
import { computed } from 'vue'
import type { TrailerManifest } from '../types/movie'

const props = defineProps<{
  manifest: TrailerManifest
  compact?: boolean
}>()

const emit = defineEmits<{
  play: []
}>()

const bgStyle = computed(() => {
  const { primary, secondary, accent } = props.manifest.palette
  return {
    background: `radial-gradient(circle at 75% 22%, ${accent}44 0%, transparent 48%), linear-gradient(135deg, ${primary} 0%, ${secondary} 58%, #070a0f 100%)`,
    '--poster-accent': accent,
  }
})
</script>

<template>
  <div
    class="poster"
    :class="{ compact: props.compact }"
    :style="bgStyle"
    @click.stop="emit('play')"
  >
    <div class="poster-vignette" />
    <div class="poster-top">
      <span class="poster-badge">{{ props.manifest.durationSeconds }}s</span>
      <span class="poster-grade">{{ props.manifest.colorGradePreset }}</span>
    </div>

    <div class="poster-center">
      <button type="button" class="play-btn" title="Preview trailer" @click.stop="emit('play')">
        <svg width="20" height="20" viewBox="0 0 24 24" fill="currentColor">
          <path d="M8 5v14l11-7z" />
        </svg>
      </button>
    </div>

    <div class="poster-bottom">
      <div class="poster-title">{{ props.manifest.title }}</div>
      <div v-if="!props.compact" class="poster-tagline">{{ props.manifest.tagline }}</div>
      <div class="poster-actor">{{ props.manifest.featuredActor }}</div>
    </div>
  </div>
</template>

<style scoped>
.poster {
  position: relative;
  aspect-ratio: 16 / 9;
  width: 100%;
  border-radius: var(--radius);
  overflow: hidden;
  border: 1px solid rgba(255, 255, 255, 0.12);
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  padding: 14px;
  cursor: pointer;
  transition: transform 0.2s ease, border-color 0.2s ease;
}

.poster:hover {
  transform: translateY(-1px);
  border-color: var(--poster-accent);
}

.poster.compact {
  padding: 10px;
}

.poster-vignette {
  position: absolute;
  inset: 0;
  background: linear-gradient(180deg, rgba(0, 0, 0, 0.22) 0%, transparent 40%, rgba(0, 0, 0, 0.84) 100%);
  pointer-events: none;
}

.poster-top,
.poster-center,
.poster-bottom {
  position: relative;
  z-index: 1;
}

.poster-top {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 8px;
}

.poster-badge,
.poster-grade {
  font-size: 0.68rem;
  font-weight: 700;
  letter-spacing: 0.05em;
  text-transform: uppercase;
  padding: 2px 7px;
  border-radius: 999px;
  background: rgba(0, 0, 0, 0.45);
  border: 1px solid rgba(255, 255, 255, 0.18);
  color: #f8fafc;
}

.poster-center {
  display: flex;
  align-items: center;
  justify-content: center;
}

.play-btn {
  width: 48px;
  height: 48px;
  border-radius: 999px;
  border: 1px solid rgba(255, 255, 255, 0.45);
  background: rgba(0, 0, 0, 0.48);
  color: #fff;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  padding-left: 3px;
  cursor: pointer;
  transition: transform 0.15s ease, background 0.15s ease;
}

.poster:hover .play-btn {
  transform: scale(1.08);
  background: var(--accent);
  color: #ffffff;
  border-color: transparent;
  box-shadow: 0 0 24px rgba(229, 9, 20, 0.75);
}

.poster-bottom {
  display: flex;
  flex-direction: column;
  gap: 2px;
}

.poster-title {
  font-size: 1.05rem;
  font-weight: 800;
  color: #ffffff;
  text-shadow: 0 2px 10px rgba(0, 0, 0, 0.8);
}

.poster.compact .poster-title {
  font-size: 0.92rem;
}

.poster-tagline {
  font-size: 0.78rem;
  color: rgba(255, 255, 255, 0.82);
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

.poster-actor {
  font-size: 0.72rem;
  color: var(--poster-accent);
  font-weight: 600;
}
</style>
