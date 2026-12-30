import type { LocaleInfo, MoviesPageResponse } from '../types/movie'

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

export function generateRandomSeed64(): string {
  const buffer = new Uint32Array(2)
  crypto.getRandomValues(buffer)
  const high = BigInt(buffer[0])
  const low = BigInt(buffer[1])
  // Full 64-bit unsigned integer (> 48 bits guaranteed in entropy)
  return ((high << 32n) | low).toString(10)
}
