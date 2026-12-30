import { ref } from 'vue'
import { getExportZipUrl, type MoviesQueryParams } from '../api/movieApi'

export function useZipExport() {
  const exporting = ref(false)
  const exportError = ref<string | null>(null)

  async function downloadPageZip(params: MoviesQueryParams) {
    exporting.value = true
    exportError.value = null

    try {
      const url = getExportZipUrl(params)
      const response = await fetch(url)
      if (!response.ok) {
        let message = `ZIP export failed (${response.status})`
        try {
          const body = (await response.json()) as { error?: string }
          if (body.error) message = body.error
        } catch {
          // ignore non-JSON body
        }
        throw new Error(message)
      }

      const blob = await response.blob()
      const objectUrl = URL.createObjectURL(blob)
      const link = document.createElement('a')
      link.href = objectUrl
      link.download = `trailers_${params.region}_p${params.page}.zip`
      document.body.appendChild(link)
      link.click()
      link.remove()
      URL.revokeObjectURL(objectUrl)
    } catch (err) {
      exportError.value = (err as Error).message
    } finally {
      exporting.value = false
    }
  }

  return {
    exporting,
    exportError,
    downloadPageZip,
  }
}
