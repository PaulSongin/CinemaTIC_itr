export function getColorGradeFilter(preset: string): string {
  switch (preset) {
    case 'noir-cyan':
      return 'contrast(1.16) saturate(0.65) brightness(0.95)'
    case 'amber-teal':
      return 'contrast(1.1) saturate(1.16) hue-rotate(-5deg)'
    case 'crimson-dusk':
      return 'contrast(1.14) saturate(1.08) sepia(0.14)'
    case 'emerald-mist':
      return 'contrast(1.06) saturate(0.9) hue-rotate(10deg)'
    case 'vintage-kodak':
      return 'contrast(1.08) sepia(0.22) saturate(0.92)'
    case 'arctic-steel':
      return 'contrast(1.12) saturate(0.75) brightness(0.98) hue-rotate(175deg)'
    default:
      return 'contrast(1.08) saturate(0.9)'
  }
}
