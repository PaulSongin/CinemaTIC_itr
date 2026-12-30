import { ref } from 'vue'
import { fetchTrailerStatus } from '../api/movieApi'
import type { TrailerStatusResponse } from '../types/movie'

const status = ref<TrailerStatusResponse | null>(null)
let loaded = false

export function useTrailerStatus() {
  async function ensureLoaded() {
    if (loaded) return status.value
    try {
      status.value = await fetchTrailerStatus()
      loaded = true
    } catch {
      status.value = null
    }
    return status.value
  }

  return {
    trailerStatus: status,
    ensureLoaded,
  }
}
