import { http } from '@/utils/request'
import type { ServiceItem } from '@/types/models'

export interface PublicTenantInfo {
  id: string
  tenantName: string
  contactPhone?: string
}

export interface PublicStore {
  id: string
  storeName: string
  address?: string
  businessHours?: string
}

export interface PublicStaff {
  id: string
  storeId: string
  name: string
  avatar?: string
  title?: string
  description?: string
}

export interface PublicBookingInfo {
  tenant: PublicTenantInfo
  stores: PublicStore[]
  serviceItems: ServiceItem[]
  staffList: PublicStaff[]
}

export interface PublicReservationItemPayload {
  serviceItemId: string
  staffId?: string
  startTime: string
}

export interface PublicReservationPayload {
  storeId: string
  customerName: string
  customerPhone: string
  appointmentDate: string
  remark?: string
  items: PublicReservationItemPayload[]
}

export function getBookingInfo(tenantId: string) {
  return http.get<PublicBookingInfo>(`/api/v1/public/booking/${tenantId}/info`, { skipAuth: true })
}

export function createPublicReservation(tenantId: string, payload: PublicReservationPayload) {
  return http.post<{ id: string }>(`/api/v1/public/booking/${tenantId}/reservation`, payload, { skipAuth: true })
}
