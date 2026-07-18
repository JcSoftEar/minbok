import type { ApiResponse } from '@/types/api'

const STORAGE_KEY_TOKEN = 'mb_token'
const STORAGE_KEY_TENANT = 'mb_tenant_id'

export function getToken(): string {
  return uni.getStorageSync(STORAGE_KEY_TOKEN) || ''
}

export function setToken(token: string): void {
  uni.setStorageSync(STORAGE_KEY_TOKEN, token)
}

export function clearToken(): void {
  uni.removeStorageSync(STORAGE_KEY_TOKEN)
}

export function getTenantId(): string {
  return uni.getStorageSync(STORAGE_KEY_TENANT) || ''
}

export function setTenantId(tenantId: string): void {
  uni.setStorageSync(STORAGE_KEY_TENANT, tenantId)
}

interface RequestOptions {
  url: string
  method?: 'GET' | 'POST' | 'PUT' | 'DELETE'
  data?: Record<string, unknown> | unknown
  header?: Record<string, string>
  skipAuth?: boolean
}

function getBaseUrl(): string {
  // 微信小程序需配置 request 合法域名；H5 走 vite 代理
  return (import.meta as Record<string, any>).env.VITE_API_BASE || ''
}

export function request<T = unknown>(opts: RequestOptions): Promise<T> {
  const baseURL = getBaseUrl()
  const url = opts.url.startsWith('http') ? opts.url : `${baseURL}${opts.url}`

  const header: Record<string, string> = {
    'Content-Type': 'application/json',
    ...(opts.header || {})
  }

  const token = getToken()
  if (token && !opts.skipAuth) {
    header['Authorization'] = `Bearer ${token}`
  }

  const tenantId = getTenantId()
  if (tenantId) {
    header['X-Tenant-Id'] = tenantId
  }

  return new Promise<T>((resolve, reject) => {
    uni.request({
      url,
      method: opts.method || 'GET',
      data: opts.data as never,
      header,
      success: (res) => {
        const body = res.data as ApiResponse<T>
        if (res.statusCode === 401) {
          clearToken()
          uni.reLaunch({ url: '/pages/login/index' })
          reject(new Error('未登录'))
          return
        }
        if (res.statusCode >= 400 || !body || typeof body.code !== 'number') {
          uni.showToast({ title: '网络错误', icon: 'none' })
          reject(new Error(`HTTP ${res.statusCode}`))
          return
        }
        if (body.code === 410) {
          // 商家套餐到期
          uni.showModal({
            title: '提示',
            content: body.message || '商家套餐已到期',
            showCancel: false
          })
          reject(new Error(body.message))
          return
        }
        if (body.code !== 200) {
          uni.showToast({ title: body.message || '请求失败', icon: 'none' })
          reject(new Error(body.message))
          return
        }
        resolve(body.data)
      },
      fail: (err) => {
        uni.showToast({ title: '网络错误', icon: 'none' })
        reject(new Error(err.errMsg || 'network error'))
      }
    })
  })
}

export const http = {
  get: <T = unknown>(url: string, opts?: { params?: Record<string, unknown>; skipAuth?: boolean }) => {
    const qs = opts?.params
      ? '?' + Object.entries(opts.params)
          .filter(([, v]) => v !== undefined && v !== null && v !== '')
          .map(([k, v]) => `${encodeURIComponent(k)}=${encodeURIComponent(String(v))}`)
          .join('&')
      : ''
    return request<T>({ url: `${url}${qs}`, method: 'GET', skipAuth: opts?.skipAuth })
  },
  post: <T = unknown>(url: string, data?: unknown, opts?: { skipAuth?: boolean }) =>
    request<T>({ url, method: 'POST', data, skipAuth: opts?.skipAuth }),
  put: <T = unknown>(url: string, data?: unknown) =>
    request<T>({ url, method: 'PUT', data }),
  delete: <T = unknown>(url: string) =>
    request<T>({ url, method: 'DELETE' })
}
