<script setup lang="ts">
import type { MovieReview } from '../../types/movie'

defineProps<{
  reviewsCount: number
  reviews: MovieReview[]
}>()
</script>

<template>
  <div class="reviews-section">
    <div class="reviews-head">Reviews ({{ reviewsCount }})</div>
    <div v-if="reviews.length === 0" class="no-reviews">
      No reviews generated for this item.
    </div>
    <div v-else class="reviews-list">
      <article v-for="review in reviews" :key="review.id" class="review-card">
        <div class="review-top">
          <strong class="review-author">{{ review.author }}</strong>
          <span class="review-meta">★ {{ review.rating.toFixed(1) }} · {{ review.publishedDate }}</span>
        </div>
        <p class="review-text">{{ review.text }}</p>
      </article>
    </div>
  </div>
</template>

<style scoped>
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
