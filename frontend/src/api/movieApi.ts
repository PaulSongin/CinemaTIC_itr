import type { LocaleInfo, MoviesPageResponse, TrailerStatusResponse } from '../types/movie'

export interface MoviesQueryParams {
  region: string
  seed: string
  likes: number
  reviews: number
  page: number
  pageSize: number
}

export async function fetchLocales(signal?: AbortSignal): Promise<LocaleInfo[]> {
  const response = await fetch('/api/locales', { signal })
  if (!response.ok) {
    throw new Error(`Failed to load locales (${response.status})`)
  }
  return response.json() as Promise<LocaleInfo[]>
}

export async function fetchMovies(
  params: MoviesQueryParams,
  signal?: AbortSignal
): Promise<MoviesPageResponse> {
  const query = new URLSearchParams({
    region: params.region,
    seed: params.seed,
    likes: params.likes.toFixed(1),
    reviews: params.reviews.toFixed(1),
    page: String(params.page),
    pageSize: String(params.pageSize),
  })

  const response = await fetch(`/api/movies?${query.toString()}`, { signal })
  if (!response.ok) {
    let message = `Failed to load movies (${response.status})`
    try {
      const body = (await response.json()) as { error?: string }
      if (body.error) message = body.error
    } catch {
      // ignore non-JSON error bodies
    }
    throw new Error(message)
  }

  return response.json() as Promise<MoviesPageResponse>
}

export async function fetchTrailerStatus(signal?: AbortSignal): Promise<TrailerStatusResponse> {
  const response = await fetch('/api/trailers/status', { signal })
  if (!response.ok) {
    throw new Error(`Failed to load trailer status (${response.status})`)
  }
  return response.json() as Promise<TrailerStatusResponse>
}

export function getTrailerPosterUrl(region: string, seed: string, index: number): string {
  const query = new URLSearchParams({ region, seed, index: String(index) })
  return `/api/trailers/poster?${query.toString()}`
}

export function getTrailerClipUrl(clipId: string): string {
  return `/api/trailers/clip/${encodeURIComponent(clipId)}`
}

export function getTrailerClipThumbUrl(clipId: string): string {
  return `/api/trailers/clip-thumb/${encodeURIComponent(clipId)}`
}

export function getTrailerAudioUrl(audioTrackId: string): string {
  return `/api/trailers/audio/${encodeURIComponent(audioTrackId)}`
}

export function getTrailerVideoUrl(region: string, seed: string, index: number): string {
  const query = new URLSearchParams({ region, seed, index: String(index) })
  return `/api/trailers/video?${query.toString()}`
}

export function getExportZipUrl(params: MoviesQueryParams): string {
  const query = new URLSearchParams({
    region: params.region,
    seed: params.seed,
    likes: params.likes.toFixed(1),
    reviews: params.reviews.toFixed(1),
    page: String(params.page),
    pageSize: String(params.pageSize),
  })
  return `/api/movies/export-zip?${query.toString()}`
}

export function generateRandomSeed64(): string {
  const buffer = new Uint32Array(2)
  crypto.getRandomValues(buffer)
  const high = BigInt(buffer[0])
  const low = BigInt(buffer[1])
  return ((high << 32n) | low).toString(10)
}
