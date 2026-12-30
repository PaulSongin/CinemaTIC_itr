<script setup lang="ts">
import { onMounted, ref, watch } from 'vue'
import { watchDebounced } from '@vueuse/core'
import type { MovieItem } from './types/movie'
import { useShowcaseFilters } from './composables/useShowcaseFilters'
import { useMoviesLoader } from './composables/useMoviesLoader'
import { useTrailerStatus } from './composables/useTrailerStatus'
import { useZipExport } from './composables/useZipExport'
import ToolbarControls from './components/ToolbarControls.vue'
import MovieTableView from './components/MovieTableView.vue'
import MovieGalleryView from './components/MovieGalleryView.vue'
import TrailerPreviewModal from './components/trailer/TrailerPreviewModal.vue'

const PAGE_SIZE = 20

const { locales, region, seed, likes, reviews, viewMode, randomizeSeed, initLocales } =
  useShowcaseFilters()

const {
  tablePage,
  tableItems,
  galleryItems,
  expandedId,
  loading,
  loadingMore,
  error,
  loadTablePage,
  loadGalleryPage,
  reloadFromStart,
  changeTablePage,
  loadMoreGallery,
  toggleExpand,
} = useMoviesLoader({
  region,
  seed,
  likes,
  reviews,
  viewMode,
  pageSize: PAGE_SIZE,
})

const { trailerStatus, ensureLoaded: ensureTrailerStatus } = useTrailerStatus()
const { exporting, exportError, downloadPageZip } = useZipExport()
const previewMovie = ref<MovieItem | null>(null)

function handleExportZip() {
  void downloadPageZip({
    region: region.value,
    seed: seed.value || '0',
    likes: likes.value,
    reviews: reviews.value,
    page: tablePage.value,
    pageSize: PAGE_SIZE,
  })
}

watch(region, () => reloadFromStart())
watchDebounced([seed, likes, reviews], () => reloadFromStart(), { debounce: 300 })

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
    await Promise.all([initLocales(), ensureTrailerStatus()])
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
      @randomize-seed="randomizeSeed"
    />

    <main class="content">
      <div v-if="error || exportError" class="error-banner">
        {{ error || exportError }}
      </div>

      <MovieTableView
        v-if="viewMode === 'table'"
        :items="tableItems"
        :expanded-id="expandedId"
        :page="tablePage"
        :page-size="PAGE_SIZE"
        :loading="loading"
        :exporting="exporting"
        @toggle-expand="toggleExpand"
        @update:page="changeTablePage"
        @preview-trailer="previewMovie = $event"
        @export-zip="handleExportZip"
      />

      <MovieGalleryView
        v-else
        :items="galleryItems"
        :expanded-id="expandedId"
        :loading-more="loadingMore"
        @toggle-expand="toggleExpand"
        @load-more="loadMoreGallery"
        @preview-trailer="previewMovie = $event"
      />
    </main>

    <TrailerPreviewModal
      v-if="previewMovie"
      :movie="previewMovie"
      :region="region"
      :seed="seed"
      :video-rendering-ready="trailerStatus?.videoRenderingReady ?? false"
      @close="previewMovie = null"
    />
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
</style>
