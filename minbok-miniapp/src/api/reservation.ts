import { http } from '@/utils/request'
import type { Reservation } from '@/types/models'

export interface CreateReservationItemPayload {
  serviceItemId: string
  staffId?: string
  startTime: string
}

export interface CreateReservationPayload {
  storeId: string
  customerName?: string
  customerPhone?: string
  appointmentDate: string
  remark?: string
  items: CreateReservationItemPayload[]
}

export function getMine(status?: number) {
  return http.get<Reservation[]>('/api/v1/client/reservations/mine', {
    params: status !== undefined ? { status } : undefined
  })
}

export function getDetail(id: string) {
  return http.get<Reservation>(`/api/v1/client/reservations/${id}`)
}

export function create(payload: CreateReservationPayload) {
  return http.post<{ id: string }>('/api/v1/client/reservations', payload)
}

export function cancel(id: string, reason: string) {
  return http.put<unknown>(`/api/v1/client/reservations/${id}/cancel`, { reason, cancelBy: 'customer' })
}

export function reschedule(id: string, data: { appointmentDate: string; startTime?: string }) {
  return http.put<unknown>(`/api/v1/client/reservations/${id}/reschedule`, data)
}
