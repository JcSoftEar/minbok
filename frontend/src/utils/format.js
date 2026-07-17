export function formatTime(val) {
  if (!val) return ''
  const d = new Date(val)
  const y = d.getFullYear()
  const M = d.getMonth() + 1
  const day = d.getDate()
  const h = String(d.getHours()).padStart(2, '0')
  const m = String(d.getMinutes()).padStart(2, '0')
  return `${y}年${M}月${day}日 ${h}:${m}`
}
