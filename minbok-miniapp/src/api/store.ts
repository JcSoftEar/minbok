import { http } from '@/utils/request'
import type { Store } from '@/types/models'

export function getStores() {
  return http.get<Store[]>('/api/v1/client/stores', { skipAuth: true })
}

export function getStoreDetail(id: string) {
  return http.get<Store>(`/api/v1/client/stores/${id}`, { skipAuth: true })
}
