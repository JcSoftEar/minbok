import { http } from '@/utils/request'

export interface BannerItem {
  title: string
  subtitle?: string
  imageUrl?: string
  link?: string
  type: number // 0=纯文字, 1=图文
}

export function getBanners(storeId?: string): Promise<BannerItem[]> {
  const params: Record<string, string> = {}
  if (storeId) params.storeId = storeId
  return http.get('/api/v1/client/banners', { params })
}