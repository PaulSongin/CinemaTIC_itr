<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref } from 'vue'
import type { MovieItem } from '../../types/movie'
import { getTrailerClipUrl } from '../../api/movieApi'

const props = defineProps<{
  movie: MovieItem
  region: string
  seed: string
  videoRenderingReady: boolean
}>()

const elapsed = ref(0)
const playing = ref(true)
const muted = ref(true)
const videoEl = ref<HTMLVideoElement | null>(null)

let rafId: number | null = null
let lastTimestamp = 0
let audioCtx: AudioContext | null = null
let gainNode: GainNode | null = null

const manifest = computed(() => props.movie.trailerManifest)
const duration = computed(() => manifest.value.durationSeconds)
const progress = computed(() => Math.min(1, elapsed.value / Math.max(1, duration.value)))

const sceneIndex = computed(() => {
  const count = Math.max(1, manifest.value.clipIds.length)
  return Math.min(count - 1, Math.floor(progress.value * count))
})

const activeClipId = computed(() => manifest.value.clipIds[sceneIndex.value] ?? manifest.value.clipIds[0])
const activeClipUrl = computed(() =>
  activeClipId.value ? getTrailerClipUrl(activeClipId.value) : null
)

const currentZoom = computed(() => {
  const start = manifest.value.zoomStart
  const end = manifest.value.zoomEnd
  return start + (end - start) * progress.value
})

const colorGradeFilter = computed(() => {
  switch (manifest.value.colorGradePreset) {
    case 'noir-cyan':
      return 'contrast(1.16) saturate(0.65) brightness(0.95)'
    case 'amber-teal':
      return 'contrast(1.1) saturate(1.16) hue-rotate(-5deg)'
    case 'crimson-dusk':
      return 'contrast(1.14) saturate(1.08) sepia(0.14)'
    case 'emerald-mist':
      return 'contrast(1.06) saturate(0.9) hue-rotate(10deg)'
    case 'vintage-kodak':
      return 'contrast(1.08) sepia(0.22) saturate(0.92)'
    default:
      return 'contrast(1.08) saturate(0.9)'
  }
})

function startAmbientSound() {
  if (audioCtx || muted.value) return
  try {
    const ctx = new AudioContext()
    const osc = ctx.createOscillator()
    const osc2 = ctx.createOscillator()
    const gain = ctx.createGain()

    const baseFreq = 65 + (parseInt(manifest.value.seedKey.slice(0, 4), 16) % 45)
    osc.type = 'sine'
    osc2.type = 'triangle'
    osc.frequency.value = baseFreq
    osc2.frequency.value = baseFreq * 1.5
    gain.gain.value = 0.035

    osc.connect(gain)
    osc2.connect(gain)
    gain.connect(ctx.destination)
    osc.start()
    osc2.start()

    audioCtx = ctx
    gainNode = gain
  } catch {
    // ignore Web Audio errors on restricted browsers
  }
}

function stopAmbientSound() {
  if (audioCtx) {
    void audioCtx.close()
    audioCtx = null
    gainNode = null
  }
}

function toggleMute() {
  muted.value = !muted.value
  if (muted.value) {
    stopAmbientSound()
  } else if (playing.value) {
    startAmbientSound()
  }
}

function togglePlay() {
  playing.value = !playing.value
  if (playing.value) {
    if (elapsed.value >= duration.value) elapsed.value = 0
    lastTimestamp = performance.now()
    void videoEl.value?.play()
    if (!muted.value) startAmbientSound()
  } else {
    videoEl.value?.pause()
    if (gainNode && audioCtx) {
      gainNode.gain.setTargetAtTime(0, audioCtx.currentTime, 0.1)
    }
  }
}

function replay() {
  elapsed.value = 0
  playing.value = true
  lastTimestamp = performance.now()
  if (videoEl.value) {
    videoEl.value.currentTime = 0
    void videoEl.value.play()
  }
  if (!muted.value) startAmbientSound()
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
      videoEl.value?.pause()
      stopAmbientSound()
    }
  }

  rafId = requestAnimationFrame(tick)
}

onMounted(() => {
  lastTimestamp = performance.now()
  rafId = requestAnimationFrame(tick)
})

onBeforeUnmount(() => {
  if (rafId !== null) cancelAnimationFrame(rafId)
  stopAmbientSound()
})
</script>

<template>
  <div class="player-shell">
    <video
      v-if="videoRenderingReady && activeClipUrl"
      ref="videoEl"
      :key="activeClipUrl"
      class="clip-video"
      :src="activeClipUrl"
      :style="{
        filter: colorGradeFilter,
        transform: `scale(${currentZoom.toFixed(3)})`,
      }"
      autoplay
      loop
      muted
      playsinline
    />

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
  will-change: transform;
  pointer-events: none;
}

.controls {
  position: relative;
  z-index: 3;
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 12px 18px;
  background: linear-gradient(180deg, transparent, rgba(0, 0, 0, 0.82));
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
