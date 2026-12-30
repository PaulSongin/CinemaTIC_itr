import { ref, type Ref } from 'vue'
import { fetchMovies } from '../api/movieApi'
import type { MovieItem, ViewMode } from '../types/movie'

export interface UseMoviesLoaderOptions {
  region: Ref<string>
  seed: Ref<string>
  likes: Ref<number>
  reviews: Ref<number>
  viewMode: Ref<ViewMode>
  pageSize: number
}

export function useMoviesLoader(options: UseMoviesLoaderOptions) {
  const tablePage = ref(1)
  const galleryPage = ref(1)
  const tableItems = ref<MovieItem[]>([])
  const galleryItems = ref<MovieItem[]>([])
  const expandedId = ref<string | null>(null)

  const loading = ref(false)
  const loadingMore = ref(false)
  const error = ref<string | null>(null)

  let activeController: AbortController | null = null

  function buildParams(page: number) {
    return {
      region: options.region.value,
      seed: options.seed.value || '0',
      likes: options.likes.value,
      reviews: options.reviews.value,
      page,
      pageSize: options.pageSize,
    }
  }

  async function loadTablePage() {
    if (!options.region.value) return
    activeController?.abort()
    activeController = new AbortController()

    loading.value = true
    error.value = null
    try {
      const res = await fetchMovies(buildParams(tablePage.value), activeController.signal)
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
    if (!options.region.value) return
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
        buildParams(galleryPage.value),
        reset ? activeController?.signal : undefined
      )
      galleryItems.value = reset ? res.items : [...galleryItems.value, ...res.items]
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
    if (options.viewMode.value === 'table') {
      void loadTablePage()
    } else {
      void loadGalleryPage(true)
    }
  }

  function changeTablePage(nextPage: number) {
    tablePage.value = Math.max(1, nextPage)
    expandedId.value = null
    void loadTablePage()
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  function loadMoreGallery() {
    if (loading.value || loadingMore.value) return
    galleryPage.value += 1
    void loadGalleryPage(false)
  }

  function toggleExpand(id: string) {
    expandedId.value = expandedId.value === id ? null : id
  }

  return {
    tablePage,
    galleryPage,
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
  }
}
