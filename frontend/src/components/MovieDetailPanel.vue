<script setup lang="ts">
import type { MovieItem } from '../types/movie'
import TrailerPoster from './TrailerPoster.vue'
import TrailerManifestBadges from './detail/TrailerManifestBadges.vue'
import MovieCredits from './detail/MovieCredits.vue'
import MovieReviewsList from './detail/MovieReviewsList.vue'

defineProps<{
  movie: MovieItem
}>()

const emit = defineEmits<{
  'preview-trailer': [movie: MovieItem]
}>()
</script>

<template>
  <div class="detail-grid">
    <div class="detail-media">
      <TrailerPoster
        :manifest="movie.trailerManifest"
        @play="emit('preview-trailer', movie)"
      />
      <TrailerManifestBadges :manifest="movie.trailerManifest" />
    </div>

    <div class="detail-info">
      <div class="detail-header">
        <div>
          <h3 class="detail-title">{{ movie.title }}</h3>
          <div class="detail-subtitle">
            <span>{{ movie.mediaTypeLabel }}</span>
            <template v-if="movie.seasonsLabel">
              <span class="dot">•</span>
              <span class="series-chip">{{ movie.seasonsLabel }}</span>
            </template>
            <span class="dot">•</span>
            <span>{{ movie.genre }}</span>
            <span class="dot">•</span>
            <span>{{ movie.year }}</span>
            <span class="dot">•</span>
            <span>{{ movie.runtimeMinutes }} min</span>
            <span class="dot">•</span>
            <span class="chip">{{ movie.ageRating }}</span>
          </div>
        </div>
        <div class="stats">
          <span class="stat-pill star">★ {{ movie.score.toFixed(1) }}</span>
          <span class="stat-pill like">♥ {{ movie.likesCount }}</span>
        </div>
      </div>

      <p class="synopsis">{{ movie.synopsis }}</p>

      <MovieCredits :director="movie.director" :actors="movie.actors" />

      <MovieReviewsList :reviews-count="movie.reviewsCount" :reviews="movie.reviews" />
    </div>
  </div>
</template>

<style scoped>
.detail-grid {
  display: grid;
  grid-template-columns: minmax(260px, 380px) 1fr;
  gap: 20px;
  align-items: start;
}

@media (max-width: 900px) {
  .detail-grid {
    grid-template-columns: 1fr;
  }
}

.detail-media {
  display: flex;
  flex-direction: column;
  gap: 10px;
}

.detail-info {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.detail-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  gap: 12px;
  flex-wrap: wrap;
}

.detail-title {
  margin: 0;
  font-size: 1.25rem;
  font-weight: 700;
}

.detail-subtitle {
  margin-top: 4px;
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 7px;
  font-size: 0.85rem;
  color: var(--text-muted);
}

.dot {
  opacity: 0.45;
}

.chip {
  font-size: 0.72rem;
  font-weight: 700;
  padding: 1px 6px;
  border: 1px solid var(--border-strong);
  border-radius: 4px;
}

.series-chip {
  color: #d8b4fe;
  font-weight: 600;
}

.stats {
  display: flex;
  gap: 8px;
}

.stat-pill {
  padding: 4px 10px;
  border-radius: 999px;
  font-size: 0.82rem;
  font-weight: 700;
  background: rgba(255, 255, 255, 0.05);
  border: 1px solid var(--border);
}

.stat-pill.star {
  color: var(--star);
}

.stat-pill.like {
  color: var(--like);
}

.synopsis {
  margin: 0;
  color: #cfd9ea;
  font-size: 0.92rem;
}
</style>
