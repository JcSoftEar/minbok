import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { getToken, setToken, clearToken, setTenantId, getTenantId } from '@/utils/request'
import * as authApi from '@/api/auth'
import type { Customer } from '@/types/models'

export const useAuthStore = defineStore('auth', () => {
  const token = ref<string>(getToken())
  const customer = ref<Customer | null>(null)
  const tenantId = ref<string>(getTenantId())

  const isLoggedIn = computed(() => !!token.value)

  async function sendSmsCode(phone: string) {
    return authApi.sendSmsCode(phone)
  }

  async function login(phone: string, code: string) {
    const res = await authApi.login(phone, code)
    token.value = res.token
    customer.value = res.customer
    setToken(res.token)
    if (res.customer.tenantId) {
      tenantId.value = String(res.customer.tenantId)
      setTenantId(tenantId.value)
    }
    return res
  }

  async function wechatLogin() {
    const { code } = await uni.login({ provider: 'weixin' })
    if (!code) {
      uni.showToast({ title: '微信登录失败', icon: 'none' })
      throw new Error('微信登录失败')
    }
    const res = await authApi.wechatLogin(code)
    token.value = res.token
    customer.value = res.customer
    setToken(res.token)
    if (res.customer.tenantId) {
      tenantId.value = String(res.customer.tenantId)
      setTenantId(tenantId.value)
    }
  }

  async function passwordLogin(phone: string, password: string) {
    const res = await authApi.passwordLogin(phone, password)
    token.value = res.token
    customer.value = res.customer
    setToken(res.token)
    if (res.customer.tenantId) {
      tenantId.value = String(res.customer.tenantId)
      setTenantId(tenantId.value)
    }
    return res
  }

  async function setPassword(password: string) {
    return authApi.setPassword(password)
  }

  async function resetPassword(phone: string, code: string, password: string) {
    const res = await authApi.resetPassword(phone, code, password)
    token.value = res.token
    customer.value = res.customer
    setToken(res.token)
    if (res.customer.tenantId) {
      tenantId.value = String(res.customer.tenantId)
      setTenantId(tenantId.value)
    }
    return res
  }

  async function fetchProfile() {
    const data = await authApi.getProfile()
    customer.value = data
    return data
  }

  async function updateProfile(payload: { name?: string; avatar?: string; gender?: number }) {
    const data = await authApi.updateProfile(payload)
    customer.value = data
    return data
  }

  function logout() {
    token.value = ''
    customer.value = null
    clearToken()
  }

  function setTenant(tid: string) {
    tenantId.value = tid
    setTenantId(tid)
  }

  return {
    token,
    customer,
    tenantId,
    isLoggedIn,
    sendSmsCode,
    login,
    wechatLogin,
    passwordLogin,
    setPassword,
    resetPassword,
    fetchProfile,
    updateProfile,
    logout,
    setTenant
  }
})
