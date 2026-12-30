<script setup lang="ts">
import { onMounted, ref, watch } from 'vue'
import { watchDebounced } from '@vueuse/core'
import { fetchLocales, fetchMovies, generateRandomSeed64 } from './api/movieApi'
import type { LocaleInfo, MovieItem, ViewMode } from './types/movie'
import ToolbarControls from './components/ToolbarControls.vue'
import MovieTableView from './components/MovieTableView.vue'
import MovieGalleryView from './components/MovieGalleryView.vue'

const PAGE_SIZE = 20

const locales = ref<LocaleInfo[]>([])
const region = ref('')
const seed = ref(generateRandomSeed64())
const likes = ref(3.7)
const reviews = ref(2.3)
const viewMode = ref<ViewMode>('table')

const tablePage = ref(1)
const galleryPage = ref(1)
const tableItems = ref<MovieItem[]>([])
const galleryItems = ref<MovieItem[]>([])
const expandedId = ref<string | null>(null)
const previewMovie = ref<MovieItem | null>(null)

const loading = ref(false)
const loadingMore = ref(false)
const error = ref<string | null>(null)

let activeController: AbortController | null = null

async function loadTablePage() {
  if (!region.value) return
  activeController?.abort()
  activeController = new AbortController()

  loading.value = true
  error.value = null
  try {
    const res = await fetchMovies(
      {
        region: region.value,
        seed: seed.value || '0',
        likes: likes.value,
        reviews: reviews.value,
        page: tablePage.value,
        pageSize: PAGE_SIZE,
      },
      activeController.signal
    )
    tableItems.value = res.items
  } catch (err) {
    if ((err as Error).name !== 'AbortError') {
      error.value = (err as Error).message
    }
  } finally {
    loading.value = false
  }
}

async function loadGalleryPage(reset: boolean) {
  if (!region.value) return
  if (reset) {
    activeController?.abort()
    activeController = new AbortController()
    galleryPage.value = 1
    loading.value = true
    window.scrollTo({ top: 0, behavior: 'auto' })
  } else {
    loadingMore.value = true
  }

  error.value = null
  try {
    const res = await fetchMovies(
      {
        region: region.value,
        seed: seed.value || '0',
        likes: likes.value,
        reviews: reviews.value,
        page: galleryPage.value,
        pageSize: PAGE_SIZE,
      },
      reset ? activeController?.signal : undefined
    )
    if (reset) {
      galleryItems.value = res.items
    } else {
      galleryItems.value = [...galleryItems.value, ...res.items]
    }
  } catch (err) {
    if ((err as Error).name !== 'AbortError') {
      error.value = (err as Error).message
    }
  } finally {
    loading.value = false
    loadingMore.value = false
  }
}

function reloadFromStart() {
  expandedId.value = null
  tablePage.value = 1
  if (viewMode.value === 'table') {
    void loadTablePage()
  } else {
    void loadGalleryPage(true)
  }
}

function handleToggleExpand(id: string) {
  expandedId.value = expandedId.value === id ? null : id
}

function handlePageChange(nextPage: number) {
  tablePage.value = Math.max(1, nextPage)
  expandedId.value = null
  void loadTablePage()
  window.scrollTo({ top: 0, behavior: 'smooth' })
}

function handleLoadMore() {
  if (loading.value || loadingMore.value) return
  galleryPage.value += 1
  void loadGalleryPage(false)
}

function handleRandomizeSeed() {
  seed.value = generateRandomSeed64()
}

watch([region], () => {
  reloadFromStart()
})

watchDebounced(
  [seed, likes, reviews],
  () => {
    reloadFromStart()
  },
  { debounce: 300 }
)

watch(viewMode, (mode) => {
  expandedId.value = null
  if (mode === 'table') {
    void loadTablePage()
  } else if (galleryItems.value.length === 0) {
    void loadGalleryPage(true)
  }
})

onMounted(async () => {
  loading.value = true
  try {
    const loaded = await fetchLocales()
    locales.value = loaded
    if (loaded.length > 0) {
      region.value = loaded[0].code
    }
  } catch (err) {
    error.value = (err as Error).message
    loading.value = false
  }
})
</script>

<template>
  <div class="app-shell">
    <ToolbarControls
      v-model:region="region"
      v-model:seed="seed"
      v-model:likes="likes"
      v-model:reviews="reviews"
      v-model:view-mode="viewMode"
      :locales="locales"
      :loading="loading || loadingMore"
      @randomize-seed="handleRandomizeSeed"
    />

    <main class="content">
      <div v-if="error" class="error-banner">
        {{ error }}
      </div>

      <MovieTableView
        v-if="viewMode === 'table'"
        :items="tableItems"
        :expanded-id="expandedId"
        :page="tablePage"
        :page-size="PAGE_SIZE"
        :loading="loading"
        @toggle-expand="handleToggleExpand"
        @update:page="handlePageChange"
        @preview-trailer="previewMovie = $event"
      />

      <MovieGalleryView
        v-else
        :items="galleryItems"
        :expanded-id="expandedId"
        :loading-more="loadingMore"
        @toggle-expand="handleToggleExpand"
        @load-more="handleLoadMore"
        @preview-trailer="previewMovie = $event"
      />
    </main>

    <div v-if="previewMovie" class="modal-backdrop" @click="previewMovie = null">
      <div class="modal-card" @click.stop>
        <div class="modal-header">
          <div>
            <h3>{{ previewMovie.title }}</h3>
            <span class="modal-sub">
              Trailer Manifest · {{ previewMovie.trailerManifest.durationSeconds }}s ·
              {{ previewMovie.trailerManifest.colorGradePreset }} ·
              {{ previewMovie.trailerManifest.transitionType }}
            </span>
          </div>
          <button type="button" class="close-btn" @click="previewMovie = null">×</button>
        </div>
        <div
          class="modal-stage"
          :style="{
            background: `linear-gradient(135deg, ${previewMovie.trailerManifest.palette.primary}, ${previewMovie.trailerManifest.palette.secondary})`
          }"
        >
          <p class="stage-tagline">{{ previewMovie.trailerManifest.tagline }}</p>
          <h2 class="stage-title">{{ previewMovie.trailerManifest.title }}</h2>
          <p class="stage-actor">{{ previewMovie.trailerManifest.featuredActor }}</p>
          <p class="stage-note">
            Clips: {{ previewMovie.trailerManifest.clipIds.join(' → ') }} · Audio: {{ previewMovie.trailerManifest.audioTrackId }}
          </p>
        </div>
      </div>
    </div>
  </div>
</template>

<style scoped>
.app-shell {
  min-height: 100vh;
  display: flex;
  flex-direction: column;
}

.content {
  width: 100%;
  max-width: 1440px;
  margin: 0 auto;
  padding: 20px;
  flex: 1;
}

.error-banner {
  margin-bottom: 14px;
  padding: 10px 14px;
  border-radius: var(--radius-sm);
  background: rgba(244, 63, 94, 0.14);
  border: 1px solid rgba(244, 63, 94, 0.45);
  color: #fecdd3;
  font-size: 0.88rem;
}

.modal-backdrop {
  position: fixed;
  inset: 0;
  z-index: 60;
  background: rgba(4, 7, 12, 0.82);
  backdrop-filter: blur(6px);
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 20px;
}

.modal-card {
  width: min(840px, 100%);
  background: var(--bg-elevated);
  border: 1px solid var(--border-strong);
  border-radius: var(--radius);
  overflow: hidden;
  box-shadow: var(--shadow);
}

.modal-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 14px 18px;
  border-bottom: 1px solid var(--border);
}

.modal-header h3 {
  margin: 0;
  font-size: 1.05rem;
}

.modal-sub {
  font-size: 0.78rem;
  color: var(--text-dim);
}

.close-btn {
  width: 32px;
  height: 32px;
  border-radius: 999px;
  border: 1px solid var(--border);
  background: var(--bg-card);
  color: var(--text);
  font-size: 1.2rem;
  cursor: pointer;
}

.modal-stage {
  aspect-ratio: 16 / 9;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  text-align: center;
  padding: 32px;
  gap: 10px;
}

.stage-tagline {
  margin: 0;
  font-size: 1rem;
  color: rgba(255, 255, 255, 0.86);
}

.stage-title {
  margin: 0;
  font-size: clamp(1.8rem, 4vw, 3rem);
  font-weight: 800;
  letter-spacing: 0.02em;
  color: #fff;
}

.stage-actor {
  margin: 0;
  font-size: 1.05rem;
  font-weight: 600;
  color: var(--accent);
}

.stage-note {
  margin: 12px 0 0;
  font-size: 0.8rem;
  color: rgba(255, 255, 255, 0.65);
}
</style>
