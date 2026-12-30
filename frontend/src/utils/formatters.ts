export function clampMetric(raw: string): number | null {
  const parsed = Number.parseFloat(raw)
  if (Number.isNaN(parsed)) return null
  return Math.max(0, Math.min(10, Math.round(parsed * 10) / 10))
}
