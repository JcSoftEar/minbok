import { http } from '@/utils/request'
import type { Staff, Schedule } from '@/types/models'

export function getStaff(params?: { storeId?: string }) {
  return http.get<Staff[]>('/api/v1/client/staff', { params, skipAuth: true })
}

export function getSchedules(params?: { staffId?: string; date?: string }) {
  return http.get<Schedule[]>('/api/v1/client/staff/schedules', { params, skipAuth: true })
}
