<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref, watch } from 'vue'
import type { MovieItem } from '../../types/movie'
import { getTrailerAudioUrl, getTrailerClipUrl } from '../../api/movieApi'
import { getColorGradeFilter } from '../../utils/colorGrade'

const props = defineProps<{
  movie: MovieItem
  region: string
  seed: string
  videoRenderingReady: boolean
}>()

const elapsed = ref(0)
const playing = ref(true)
const muted = ref(true)
const videoRefs = ref<Array<HTMLVideoElement | null>>([])
const audioEl = ref<HTMLAudioElement | null>(null)

let rafId: number | null = null
let lastTimestamp = 0

const manifest = computed(() => props.movie.trailerManifest)
const duration = computed(() => manifest.value.durationSeconds)
const progress = computed(() => Math.min(1, elapsed.value / Math.max(1, duration.value)))

const sceneIndex = computed(() => {
  const count = Math.max(1, manifest.value.clipIds.length)
  return Math.min(count - 1, Math.floor(progress.value * count))
})

const currentZoom = computed(() => {
  const start = manifest.value.zoomStart
  const end = manifest.value.zoomEnd
  return start + (end - start) * progress.value
})

const colorGradeFilter = computed(() => getColorGradeFilter(manifest.value.colorGradePreset))

const audioUrl = computed(() =>
  manifest.value.audioTrackId ? getTrailerAudioUrl(manifest.value.audioTrackId) : null
)

const showTitleBadge = computed(() => elapsed.value >= Math.max(0, duration.value - 3))

const transitionClass = computed(() => {
  switch (manifest.value.transitionType) {
    case 'dip-to-black':
      return 'tx-dip'
    case 'flash-cut':
      return 'tx-flash'
    case 'slide-left':
      return 'tx-slide'
    case 'zoom-blur':
      return 'tx-zoom'
    default:
      return 'tx-crossfade'
  }
})

function setVideoRef(index: number, el: unknown) {
  videoRefs.value[index] = el instanceof HTMLVideoElement ? el : null
}

function syncPlayback() {
  const activeIdx = sceneIndex.value
  videoRefs.value.forEach((vid, idx) => {
    if (!vid) return
    if (playing.value && idx === activeIdx) {
      void vid.play().catch(() => {})
    } else {
      vid.pause()
    }
  })

  if (audioEl.value) {
    audioEl.value.muted = muted.value
    if (playing.value && !muted.value) {
      void audioEl.value.play().catch(() => {})
    } else {
      audioEl.value.pause()
    }
  }
}

function toggleMute() {
  muted.value = !muted.value
  syncPlayback()
}

function togglePlay() {
  playing.value = !playing.value
  if (playing.value && elapsed.value >= duration.value) {
    elapsed.value = 0
    videoRefs.value.forEach((vid) => {
      if (vid) vid.currentTime = 0
    })
    if (audioEl.value) audioEl.value.currentTime = 0
  }
  lastTimestamp = performance.now()
  syncPlayback()
}

function replay() {
  elapsed.value = 0
  playing.value = true
  lastTimestamp = performance.now()
  videoRefs.value.forEach((vid) => {
    if (vid) vid.currentTime = 0
  })
  if (audioEl.value) audioEl.value.currentTime = 0
  syncPlayback()
}

function tick(now: number) {
  if (!lastTimestamp) lastTimestamp = now
  const delta = (now - lastTimestamp) / 1000
  lastTimestamp = now

  if (playing.value) {
    elapsed.value += delta * manifest.value.speedFactor
    if (elapsed.value >= duration.value) {
      elapsed.value = duration.value
      playing.value = false
      syncPlayback()
    }
  }

  rafId = requestAnimationFrame(tick)
}

watch(sceneIndex, (nextIdx) => {
  const nextVid = videoRefs.value[nextIdx]
  if (nextVid) {
    nextVid.currentTime = 0
  }
  syncPlayback()
})

onMounted(() => {
  lastTimestamp = performance.now()
  syncPlayback()
  rafId = requestAnimationFrame(tick)
})

onBeforeUnmount(() => {
  if (rafId !== null) cancelAnimationFrame(rafId)
  videoRefs.value.forEach((vid) => vid?.pause())
  audioEl.value?.pause()
})
</script>

<template>
  <div class="player-shell" :class="transitionClass">
    <video
      v-for="(clipId, idx) in manifest.clipIds"
      :key="clipId"
      :ref="(el) => setVideoRef(idx, el)"
      class="clip-video"
      :class="{ active: idx === sceneIndex }"
      :src="getTrailerClipUrl(clipId)"
      :style="{
        filter: colorGradeFilter,
        transform: `scale(${currentZoom.toFixed(3)})`,
      }"
      preload="auto"
      :autoplay="idx === 0"
      loop
      muted
      playsinline
    />

    <audio
      v-if="audioUrl"
      ref="audioEl"
      :src="audioUrl"
      loop
      preload="auto"
      :muted="muted"
    />

    <transition name="badge-fade">
      <div v-if="showTitleBadge" class="title-badge">
        {{ manifest.title }}
      </div>
    </transition>

    <div class="controls">
      <button type="button" class="ctrl-btn" @click="togglePlay">
        {{ playing ? 'Pause' : 'Play' }}
      </button>
      <button type="button" class="ctrl-btn" @click="replay">Replay</button>
      <div class="progress-track">
        <div class="progress-fill" :style="{ width: `${progress * 100}%` }" />
      </div>
      <span class="time-label">{{ elapsed.toFixed(1) }}s / {{ duration }}s</span>
      <button type="button" class="ctrl-btn" @click="toggleMute">
        {{ muted ? 'Unmute' : 'Mute' }}
      </button>
    </div>
  </div>
</template>

<style scoped>
.player-shell {
  aspect-ratio: 16 / 9;
  width: 100%;
  background: #000000;
  position: relative;
  overflow: hidden;
  display: flex;
  flex-direction: column;
  justify-content: flex-end;
}

.clip-video {
  position: absolute;
  inset: 0;
  width: 100%;
  height: 100%;
  object-fit: cover;
  opacity: 0;
  will-change: transform, opacity;
  pointer-events: none;
  z-index: 0;
}

.clip-video.active {
  opacity: 1;
  z-index: 1;
}

.tx-crossfade .clip-video {
  transition: opacity 0.45s ease;
}

.tx-dip .clip-video {
  transition: opacity 0.65s ease-in-out;
}

.tx-flash .clip-video {
  transition: opacity 0.12s linear;
}

.tx-slide .clip-video {
  transition: opacity 0.35s ease, transform 0.35s ease;
}

.tx-zoom .clip-video {
  transition: opacity 0.4s ease, filter 0.35s ease;
}

.title-badge {
  position: absolute;
  left: 18px;
  bottom: 60px;
  z-index: 3;
  padding: 5px 12px;
  border-radius: 6px;
  background: rgba(0, 0, 0, 0.62);
  border: 1px solid rgba(255, 255, 255, 0.18);
  color: #ffffff;
  font-size: 0.9rem;
  font-weight: 700;
  letter-spacing: 0.02em;
  pointer-events: none;
}

.badge-fade-enter-active,
.badge-fade-leave-active {
  transition: opacity 0.35s ease;
}

.badge-fade-enter-from,
.badge-fade-leave-to {
  opacity: 0;
}

.controls {
  position: relative;
  z-index: 4;
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 12px 18px;
  background: linear-gradient(180deg, transparent, rgba(0, 0, 0, 0.85));
}

.ctrl-btn {
  padding: 5px 11px;
  border-radius: 6px;
  border: 1px solid rgba(255, 255, 255, 0.28);
  background: rgba(15, 15, 19, 0.78);
  color: #f8fafc;
  font-size: 0.78rem;
  font-weight: 600;
  cursor: pointer;
}

.ctrl-btn:hover {
  border-color: var(--accent);
}

.progress-track {
  flex: 1;
  height: 5px;
  border-radius: 999px;
  background: rgba(255, 255, 255, 0.24);
  overflow: hidden;
}

.progress-fill {
  height: 100%;
  background: var(--accent);
}

.time-label {
  font-size: 0.76rem;
  color: rgba(255, 255, 255, 0.85);
  font-variant-numeric: tabular-nums;
  min-width: 72px;
  text-align: right;
}
</style>
