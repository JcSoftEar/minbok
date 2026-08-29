import { http } from '@/utils/request'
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

// Re-export for typing convenience
export type { ApiResponse }
