import { http, getToken } from '@/utils/request'
import type { ApiResponse } from '@/types/api'
import type { Customer } from '@/types/models'

interface SendSmsResponse {}
interface LoginResponse {
  token: string
  customer: Customer
}

export function sendSmsCode(phone: string) {
  return http.post<SendSmsResponse>('/api/v1/client/auth/send-sms', { phone }, { skipAuth: true })
}

export function login(phone: string, code: string) {
  return http.post<LoginResponse>('/api/v1/client/auth/login', { phone, code }, { skipAuth: true })
}

export function wechatLogin(code: string) {
  return http.post<LoginResponse>('/api/v1/client/auth/wechat-login', { code }, { skipAuth: true })
}

export function getProfile() {
  return http.get<Customer>('/api/v1/client/auth/me')
}

export function updateProfile(payload: { name?: string; avatar?: string; gender?: number }) {
  return http.put<Customer>('/api/v1/client/auth/me', payload)
}

export function passwordLogin(phone: string, password: string) {
  return http.post<LoginResponse>('/api/v1/client/auth/password-login', { phone, password }, { skipAuth: true })
}

export function setPassword(password: string) {
  return http.post<LoginResponse>('/api/v1/client/auth/set-password', { password })
}

export function resetPassword(phone: string, code: string, password: string) {
  return http.post<LoginResponse>('/api/v1/client/auth/reset-password', { phone, code, password }, { skipAuth: true })
}

/**
 * Upload a file via multipart form.
 * Uses uni.uploadFile directly (not the http wrapper) for multipart support.
 */
export function uploadFile(filePath: string): Promise<string> {
  const baseURL = (import.meta as Record<string, any>).env.VITE_API_BASE || ''
  const url = `${baseURL}/api/v1/client/upload`
  const token = getToken()

  return new Promise((resolve, reject) => {
    uni.uploadFile({
      url,
      filePath,
      name: 'file',
      header: {
        Authorization: token ? `Bearer ${token}` : ''
      },
      success: (res) => {
        try {
          const body = JSON.parse(res.data as string)
          if (body.code === 200) {
            resolve(body.data.url)
          } else {
            uni.showToast({ title: body.message || '上传失败', icon: 'none' })
            reject(new Error(body.message))
          }
        } catch {
          reject(new Error('upload parse error'))
        }
      },
      fail: (err) => {
        uni.showToast({ title: '上传失败', icon: 'none' })
        reject(new Error(err.errMsg || 'upload error'))
      }
    })
  })
}

// Re-export for typing convenience
export type { ApiResponse }
