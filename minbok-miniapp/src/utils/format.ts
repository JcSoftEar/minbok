export function formatDate(date: string | Date, pattern = 'YYYY-MM-DD HH:mm'): string {
  const d = typeof date === 'string' ? new Date(date) : date
  if (isNaN(d.getTime())) return ''
  const pad = (n: number, len = 2) => String(n).padStart(len, '0')
  return pattern
    .replace('YYYY', String(d.getFullYear()))
    .replace('MM', pad(d.getMonth() + 1))
    .replace('DD', pad(d.getDate()))
    .replace('HH', pad(d.getHours()))
    .replace('mm', pad(d.getMinutes()))
    .replace('ss', pad(d.getSeconds()))
}

export function formatPrice(price: number): string {
  if (typeof price !== 'number') return '0.00'
  return price.toFixed(2)
}

export const ReservationStatus = {
  Pending: 0,
  Confirmed: 1,
  Arrived: 2,
  Completed: 3,
  Cancelled: 4
} as const

export function statusText(status: number): string {
  const map: Record<number, string> = {
    0: '待确认',
    1: '已确认',
    2: '已上门',
    3: '已完成',
    4: '已取消'
  }
  return map[status] ?? '未知'
}

export function statusColor(status: number): string {
  const map: Record<number, string> = {
    0: '#F59E0B',
    1: '#3B82F6',
    2: '#8B5CF6',
    3: '#10B981',
    4: '#94A3B8'
  }
  return map[status] ?? '#94A3B8'
}
