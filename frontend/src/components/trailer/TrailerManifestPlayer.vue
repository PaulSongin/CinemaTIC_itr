<script setup lang="ts">
import { computed, onBeforeUnmount, onMounted, ref } from 'vue'
import type { MovieItem } from '../../types/movie'
import { getTrailerVideoUrl } from '../../api/movieApi'

const props = defineProps<{
  movie: MovieItem
  region: string
  seed: string
  videoRenderingReady: boolean
}>()

const elapsed = ref(0)
const playing = ref(true)
const muted = ref(true)
const mp4Ready = ref(false)
const mp4Failed = ref(false)

let rafId: number | null = null
let lastTimestamp = 0
let audioCtx: AudioContext | null = null
let gainNode: GainNode | null = null

const manifest = computed(() => props.movie.trailerManifest)
const duration = computed(() => manifest.value.durationSeconds)
const progress = computed(() => Math.min(1, elapsed.value / Math.max(1, duration.value)))

const activeCard = computed(() => {
  const t = elapsed.value
  return (
    manifest.value.titleCards.find((c) => t >= c.startSeconds && t < c.endSeconds) ??
    manifest.value.titleCards[manifest.value.titleCards.length - 1]
  )
})

const sceneIndex = computed(() => {
  const count = Math.max(1, manifest.value.clipIds.length)
  return Math.min(count - 1, Math.floor(progress.value * count))
})

const currentZoom = computed(() => {
  const start = manifest.value.zoomStart
  const end = manifest.value.zoomEnd
  return start + (end - start) * progress.value
})

const colorGradeFilter = computed(() => {
  switch (manifest.value.colorGradePreset) {
    case 'noir-cyan':
      return 'contrast(1.18) saturate(0.6) brightness(0.94)'
    case 'amber-teal':
      return 'contrast(1.1) saturate(1.18) hue-rotate(-6deg)'
    case 'crimson-dusk':
      return 'contrast(1.15) saturate(1.1) sepia(0.16)'
    case 'emerald-mist':
      return 'contrast(1.06) saturate(0.9) hue-rotate(12deg)'
    case 'vintage-kodak':
      return 'contrast(1.08) sepia(0.24) saturate(0.92)'
    default:
      return 'contrast(1.1) saturate(0.88)'
  }
})

const videoUrl = computed(() => getTrailerVideoUrl(props.region, props.seed, props.movie.index))

const stageBackground = computed(() => {
  const { primary, secondary, accent } = manifest.value.palette
  const positions = ['25% 28%', '76% 32%', '52% 72%']
  const pos = positions[sceneIndex.value % positions.length]
  return `radial-gradient(circle at ${pos}, ${accent}66 0%, transparent 48%), linear-gradient(${120 + sceneIndex.value * 28}deg, ${primary} 0%, ${secondary} 60%, #05070c 100%)`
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
    if (!muted.value) startAmbientSound()
  } else {
    if (gainNode && audioCtx) gainNode.gain.setTargetAtTime(0, audioCtx.currentTime, 0.1)
  }
}

function replay() {
  elapsed.value = 0
  playing.value = true
  lastTimestamp = performance.now()
  if (!muted.value) startAmbientSound()
}

function tick(now: number) {
  if (!lastTimestamp) lastTimestamp = now
  const delta = (now - lastTimestamp) / 1000
  lastTimestamp = now

  if (playing.value && !mp4Ready.value) {
    elapsed.value += delta * manifest.value.speedFactor
    if (elapsed.value >= duration.value) {
      elapsed.value = duration.value
      playing.value = false
      stopAmbientSound()
    }
  }

  rafId = requestAnimationFrame(tick)
}

function onVideoReady() {
  mp4Ready.value = true
  stopAmbientSound()
}

function onVideoError() {
  mp4Failed.value = true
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
    <!-- Preload FFmpeg MP4 in background; swap in cleanly once ready so user never waits on a black screen -->
    <video
      v-if="videoRenderingReady && !mp4Failed"
      class="real-video"
      :class="{ visible: mp4Ready }"
      :src="videoUrl"
      preload="auto"
      controls
      autoplay
      playsinline
      @canplay="onVideoReady"
      @error="onVideoError"
    />

    <div v-if="!mp4Ready" class="manifest-player">
      <div
        class="scene-layer"
        :style="{
          background: stageBackground,
          filter: colorGradeFilter,
          transform: `scale(${currentZoom.toFixed(3)})`,
        }"
      />
      <div class="letterbox top" />
      <div class="letterbox bottom" />

      <div class="hud-top">
        <span class="hud-chip">SCENE {{ sceneIndex + 1 }} / {{ manifest.clipIds.length }}</span>
        <span class="hud-chip">{{ manifest.clipIds[sceneIndex] }}</span>
        <span class="hud-chip">{{ manifest.transitionType }}</span>
        <span v-if="videoRenderingReady && !mp4Failed" class="hud-chip rendering">Rendering MP4…</span>
      </div>

      <div class="card-stage">
        <transition name="card-fade" mode="out-in">
          <div :key="activeCard?.role" class="title-card" :class="activeCard?.role">
            <span v-if="activeCard?.role === 'actor'" class="card-kicker">Starring</span>
            <p class="card-text">{{ activeCard?.text }}</p>
          </div>
        </transition>
      </div>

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
  </div>
</template>

<style scoped>
.player-shell {
  aspect-ratio: 16 / 9;
  width: 100%;
  background: #05070c;
  position: relative;
  overflow: hidden;
}

.real-video {
  position: absolute;
  inset: 0;
  width: 100%;
  height: 100%;
  display: block;
  object-fit: cover;
  opacity: 0;
  pointer-events: none;
  transition: opacity 0.25s ease;
}

.real-video.visible {
  opacity: 1;
  pointer-events: auto;
  z-index: 10;
}

.hud-chip.rendering {
  color: var(--accent);
  border-color: var(--accent);
}

.manifest-player {
  position: relative;
  width: 100%;
  height: 100%;
  overflow: hidden;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
}

.scene-layer {
  position: absolute;
  inset: -4%;
  transition: background 0.6s ease;
  will-change: transform;
}

.letterbox {
  position: absolute;
  left: 0;
  right: 0;
  height: 8%;
  background: #000;
  z-index: 2;
  pointer-events: none;
}

.letterbox.top {
  top: 0;
}

.letterbox.bottom {
  bottom: 0;
}

.hud-top,
.card-stage,
.controls {
  position: relative;
  z-index: 3;
}

.hud-top {
  display: flex;
  gap: 8px;
  padding: 14px 18px;
  margin-top: 4%;
}

.hud-chip {
  font-size: 0.68rem;
  font-weight: 700;
  text-transform: uppercase;
  letter-spacing: 0.08em;
  padding: 3px 8px;
  border-radius: 999px;
  background: rgba(0, 0, 0, 0.52);
  border: 1px solid rgba(255, 255, 255, 0.2);
  color: rgba(255, 255, 255, 0.85);
}

.card-stage {
  flex: 1;
  display: flex;
  align-items: center;
  justify-content: center;
  text-align: center;
  padding: 0 40px;
}

.card-kicker {
  display: block;
  font-size: 0.8rem;
  letter-spacing: 0.2em;
  text-transform: uppercase;
  color: var(--accent);
  margin-bottom: 6px;
}

.card-text {
  margin: 0;
  color: #fff;
  text-shadow: 0 4px 20px rgba(0, 0, 0, 0.85);
}

.title-card.tagline .card-text {
  font-size: clamp(1.05rem, 2.2vw, 1.45rem);
  font-weight: 400;
  max-width: 680px;
}

.title-card.actor .card-text {
  font-size: clamp(1.3rem, 3vw, 2.1rem);
  font-weight: 700;
}

.title-card.title .card-text {
  font-size: clamp(1.9rem, 4.4vw, 3.2rem);
  font-weight: 800;
  letter-spacing: 0.03em;
}

.card-fade-enter-active,
.card-fade-leave-active {
  transition: opacity 0.35s ease, transform 0.35s ease;
}

.card-fade-enter-from {
  opacity: 0;
  transform: scale(0.96);
}

.card-fade-leave-to {
  opacity: 0;
  transform: scale(1.04);
}

.controls {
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
  background: rgba(15, 23, 42, 0.72);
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
  background: rgba(255, 255, 255, 0.22);
  overflow: hidden;
}

.progress-fill {
  height: 100%;
  background: var(--accent);
}

.time-label {
  font-size: 0.76rem;
  color: rgba(255, 255, 255, 0.82);
  font-variant-numeric: tabular-nums;
  min-width: 72px;
  text-align: right;
}
</style>
