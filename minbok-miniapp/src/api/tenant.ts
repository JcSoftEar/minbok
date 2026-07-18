import { http } from '@/utils/request'
import type { ClientTenant } from '@/types/models'

export function getInfo() {
  return http.get<ClientTenant>('/api/v1/client/tenant/info', { skipAuth: true })
}
