<script setup lang="ts">
import type { MovieItem } from '../types/movie'
import TrailerPoster from './TrailerPoster.vue'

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
      <div class="manifest-meta">
        <span>Clips: {{ movie.trailerManifest.clipIds.join(', ') }}</span>
        <span>Transition: {{ movie.trailerManifest.transitionType }}</span>
        <span>Speed: {{ movie.trailerManifest.speedFactor }}x</span>
        <span>Audio: {{ movie.trailerManifest.audioTrackId }}</span>
      </div>
    </div>

    <div class="detail-info">
      <div class="detail-header">
        <div>
          <h3 class="detail-title">{{ movie.title }}</h3>
          <div class="detail-subtitle">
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

      <div class="credits">
        <div>
          <span class="credit-label">Director</span>
          <span class="credit-value">{{ movie.director }}</span>
        </div>
        <div>
          <span class="credit-label">Cast</span>
          <span class="credit-value">{{ movie.actors.join(', ') }}</span>
        </div>
      </div>

      <div class="reviews-section">
        <div class="reviews-head">Reviews ({{ movie.reviewsCount }})</div>
        <div v-if="movie.reviews.length === 0" class="no-reviews">
          No reviews generated for this item.
        </div>
        <div v-else class="reviews-list">
          <article v-for="review in movie.reviews" :key="review.id" class="review-card">
            <div class="review-top">
              <strong class="review-author">{{ review.author }}</strong>
              <span class="review-meta">★ {{ review.rating.toFixed(1) }} · {{ review.publishedDate }}</span>
            </div>
            <p class="review-text">{{ review.text }}</p>
          </article>
        </div>
      </div>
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

.manifest-meta {
  display: flex;
  flex-wrap: wrap;
  gap: 6px;
  font-size: 0.72rem;
  color: var(--text-dim);
}

.manifest-meta span {
  padding: 2px 8px;
  border-radius: 5px;
  background: rgba(255, 255, 255, 0.04);
  border: 1px solid var(--border);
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

.credits {
  display: grid;
  gap: 5px;
  font-size: 0.86rem;
}

.credit-label {
  display: inline-block;
  min-width: 72px;
  color: var(--text-dim);
  font-weight: 600;
}

.credit-value {
  color: var(--text);
}

.reviews-section {
  border-top: 1px solid var(--border);
  padding-top: 10px;
}

.reviews-head {
  font-size: 0.78rem;
  text-transform: uppercase;
  letter-spacing: 0.08em;
  color: var(--text-dim);
  font-weight: 700;
  margin-bottom: 8px;
}

.no-reviews {
  font-size: 0.85rem;
  color: var(--text-dim);
  font-style: italic;
}

.reviews-list {
  display: grid;
  gap: 8px;
  max-height: 220px;
  overflow-y: auto;
  padding-right: 4px;
}

.review-card {
  background: rgba(255, 255, 255, 0.03);
  border: 1px solid var(--border);
  border-radius: var(--radius-sm);
  padding: 9px 11px;
}

.review-top {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 10px;
  margin-bottom: 4px;
  font-size: 0.8rem;
}

.review-author {
  color: var(--text);
}

.review-meta {
  color: var(--text-dim);
  font-variant-numeric: tabular-nums;
}

.review-text {
  margin: 0;
  font-size: 0.84rem;
  color: var(--text-muted);
}
</style>
