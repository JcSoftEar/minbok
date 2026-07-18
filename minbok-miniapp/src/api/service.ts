import { http } from '@/utils/request'
import type { ServiceCategory, ServiceItem } from '@/types/models'

export function getCategories() {
  return http.get<ServiceCategory[]>('/api/v1/client/services/categories', { skipAuth: true })
}

export function getItems(params?: { categoryId?: string; storeId?: string }) {
  return http.get<ServiceItem[]>('/api/v1/client/services/items', { params, skipAuth: true })
}
