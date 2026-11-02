// Semester codes at OsloMet: year + H (autumn / høst) or V (spring / vår).

/** Returns e.g. ["2025V", "2025H", "2026V", ...] around the current year. */
export function semesterOptions(yearsBack = 1, yearsForward = 1) {
  const currentYear = new Date().getFullYear()
  const options = []
  for (let year = currentYear - yearsBack; year <= currentYear + yearsForward; year++) {
    options.push(`${year}V`, `${year}H`)
  }
  return options
}

/** "2026H" → "Autumn 2026" */
export function formatSemester(code) {
  if (!code || code.length < 5) return code
  const season = code.endsWith('H') ? 'Autumn' : 'Spring'
  return `${season} ${code.slice(0, 4)}`
}