import axios from 'axios'

// 独立的 axios 实例，不携带 token，不跳转登录
const publicRequest = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || '',
  timeout: 15000
})

publicRequest.interceptors.response.use(
  (response) => {
    const res = response.data
    if (res.code !== 200) {
      return Promise.reject(new Error(res.message || '请求失败'))
    }
    return res
  },
  (error) => {
    if (error.response) {
      const { data } = error.response
      return Promise.reject(new Error(data?.message || `请求失败(${error.response.status})`))
    }
    return Promise.reject(new Error('网络错误'))
  }
)

export function getBookingInfo(tenantId) {
  return publicRequest.get(`/api/v1/public/booking/${tenantId}/info`)
}

export function createPublicReservation(tenantId, data) {
  return publicRequest.post(`/api/v1/public/booking/${tenantId}/reservation`, data)
}

export function sendBookingCode(tenantId, data) {
  return publicRequest.post(`/api/v1/public/booking/${tenantId}/send-code`, data)
}
