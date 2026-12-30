import { ref } from 'vue'
import { fetchLocales, generateRandomSeed64 } from '../api/movieApi'
import type { LocaleInfo, ViewMode } from '../types/movie'

export function useShowcaseFilters() {
  const locales = ref<LocaleInfo[]>([])
  const region = ref('')
  const seed = ref(generateRandomSeed64())
  const likes = ref(3.7)
  const reviews = ref(2.3)
  const viewMode = ref<ViewMode>('table')

  function randomizeSeed() {
    seed.value = generateRandomSeed64()
  }

  async function initLocales() {
    const loaded = await fetchLocales()
    locales.value = loaded
    if (loaded.length > 0 && !region.value) {
      region.value = loaded[0].code
    }
  }

  return {
    locales,
    region,
    seed,
    likes,
    reviews,
    viewMode,
    randomizeSeed,
    initLocales,
  }
}
