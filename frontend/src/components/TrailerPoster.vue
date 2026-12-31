<script setup lang="ts">
import { computed } from 'vue'
import type { TrailerManifest } from '../types/movie'
import { getTrailerClipThumbUrl } from '../api/movieApi'
import { getColorGradeFilter } from '../utils/colorGrade'

const props = defineProps<{
  manifest: TrailerManifest
  compact?: boolean
}>()

const emit = defineEmits<{
  play: []
}>()

const thumbUrl = computed(() => {
  const firstClip = props.manifest.clipIds[0]
  return firstClip ? getTrailerClipThumbUrl(firstClip) : null
})

const colorFilter = computed(() => getColorGradeFilter(props.manifest.colorGradePreset))
</script>

<template>
  <div
    class="poster"
    :class="{ compact: props.compact }"
    :style="{ '--poster-accent': props.manifest.palette.accent }"
    @click.stop="emit('play')"
  >
    <img
      v-if="thumbUrl"
      class="poster-img"
      :src="thumbUrl"
      :alt="props.manifest.title"
      :style="{ filter: colorFilter }"
      loading="lazy"
    />
    <div class="poster-vignette" />
    <div class="poster-top">
      <span class="poster-badge">{{ props.manifest.durationSeconds }}s</span>
      <span class="poster-grade">{{ props.manifest.colorGradePreset }}</span>
    </div>

    <div class="poster-center">
      <button type="button" class="play-btn" title="Play trailer" @click.stop="emit('play')">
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
  background: #09090c;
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
  border-color: var(--accent);
}

.poster.compact {
  padding: 10px;
}

.poster-img {
  position: absolute;
  inset: 0;
  width: 100%;
  height: 100%;
  object-fit: cover;
  pointer-events: none;
  transition: transform 0.35s ease;
}

.poster:hover .poster-img {
  transform: scale(1.04);
}

.poster-vignette {
  position: absolute;
  inset: 0;
  background: linear-gradient(180deg, rgba(0, 0, 0, 0.32) 0%, rgba(0, 0, 0, 0.08) 40%, rgba(0, 0, 0, 0.88) 100%);
  pointer-events: none;
  z-index: 1;
}

.poster-top,
.poster-center,
.poster-bottom {
  position: relative;
  z-index: 2;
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
  background: rgba(0, 0, 0, 0.58);
  border: 1px solid rgba(255, 255, 255, 0.22);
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
  border: 1px solid rgba(255, 255, 255, 0.5);
  background: rgba(0, 0, 0, 0.56);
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
  text-shadow: 0 2px 10px rgba(0, 0, 0, 0.9);
}

.poster.compact .poster-title {
  font-size: 0.92rem;
}

.poster-tagline {
  font-size: 0.78rem;
  color: rgba(255, 255, 255, 0.85);
  display: -webkit-box;
  -webkit-line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
  text-shadow: 0 1px 6px rgba(0, 0, 0, 0.85);
}

.poster-actor {
  font-size: 0.72rem;
  color: var(--star);
  font-weight: 600;
  text-shadow: 0 1px 6px rgba(0, 0, 0, 0.85);
}
</style>
