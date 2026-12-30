<script setup lang="ts">
defineProps<{
  director: string
  actors: string[]
}>()
</script>

<template>
  <div class="credits">
    <div>
      <span class="credit-label">Director</span>
      <span class="credit-value">{{ director }}</span>
    </div>
    <div>
      <span class="credit-label">Cast</span>
      <span class="credit-value">{{ actors.join(', ') }}</span>
    </div>
  </div>
</template>

<style scoped>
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
</style>
