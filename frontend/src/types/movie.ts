export interface LocaleInfo {
  code: string
  displayName: string
  nativeName: string
}

export interface MovieReview {
  id: number
  author: string
  rating: number
  text: string
  publishedDate: string
}

export interface TrailerPalette {
  primary: string
  secondary: string
  accent: string
}

export interface TrailerTitleCard {
  role: string
  text: string
  startSeconds: number
  endSeconds: number
}

export interface TrailerManifest {
  manifestVersion: string
  seedKey: string
  durationSeconds: number
  tagline: string
  featuredActor: string
  title: string
  colorGradePreset: string
  zoomStart: number
  zoomEnd: number
  speedFactor: number
  transitionType: string
  audioTrackId: string
  clipIds: string[]
  titleCards: TrailerTitleCard[]
  palette: TrailerPalette
}

export interface TrailerStatusResponse {
  ffmpegAvailable: boolean
  clipAssetsCount: number
  audioAssetsCount: number
  videoRenderingReady: boolean
  clipIds: string[]
  audioTrackIds: string[]
}

export interface MovieItem {
  index: number
  id: string
  title: string
  mediaType: 'movie' | 'series'
  mediaTypeLabel: string
  seasonsCount: number | null
  seasonsLabel: string | null
  genre: string
  year: number
  ageRating: string
  runtimeMinutes: number
  score: number
  director: string
  actors: string[]
  synopsis: string
  likesCount: number
  reviewsCount: number
  reviews: MovieReview[]
  trailerManifest: TrailerManifest
}

export interface MoviesPageResponse {
  region: string
  seed: string
  likesAvg: number
  reviewsAvg: number
  page: number
  pageSize: number
  startIndex: number
  items: MovieItem[]
}

export type ViewMode = 'table' | 'gallery'
