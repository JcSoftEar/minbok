import { http } from '@/utils/request'
import type { ServiceItem } from '@/types/models'

export interface PublicTenantInfo {
  id: string
  tenantName: string
  contactPhone?: string
  theme?: string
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

export interface PublicBookingRule {
  storeId: string
  weekday: number // 1=周一 ... 7=周日
  isAvailable: boolean
  timeSlots: string[][] // 形如 [["09:00","12:00"]]，空数组表示使用门店营业时间
}

export interface PublicBookingInfo {
  tenant: PublicTenantInfo
  stores: PublicStore[]
  serviceItems: ServiceItem[]
  staffList: PublicStaff[]
  bookingRules?: PublicBookingRule[]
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
  code: string
  agreeToTerms: boolean
  items: PublicReservationItemPayload[]
}

export function getBookingInfo(tenantId: string) {
  return http.get<PublicBookingInfo>(`/api/v1/public/booking/${tenantId}/info`, { skipAuth: true })
}

export function createPublicReservation(tenantId: string, payload: PublicReservationPayload) {
  return http.post<PublicReservationResponse>(`/api/v1/public/booking/${tenantId}/reservation`, payload, { skipAuth: true })
}

export interface PublicReservationResponse {
  id: string
  token: string
  customer: {
    id: string
    tenantId: string
    name: string
    phone: string
    avatar?: string
    gender?: number
    lastLoginTime?: string
  }
}

export function sendBookingCode(tenantId: string, phone: string) {
  return http.post(`/api/v1/public/booking/${tenantId}/send-code`, { phone }, { skipAuth: true })
}

/**
 * 已登录客户提交预约（无需验证码）
 */
export function createAuthReservation(tenantId: string, payload: ClientCreateReservationPayload) {
  return http.post<PublicReservationResponse>(`/api/v1/client/booking/reservation`, payload)
}

export interface ClientCreateReservationPayload {
  storeId: string
  customerName?: string
  customerPhone?: string
  code?: string
  appointmentDate: string
  remark?: string
  items: { serviceItemId: string; staffId?: string; startTime: string }[]
}
