import request from '../utils/request'

export function getConfig() {
  return request.get('/api/v1/config')
}

export function updateConfig(data) {
  return request.put('/api/v1/config', data)
}

export function getOssConfig() {
  return request.get('/api/v1/admin/config/oss')
}

export function saveOssConfig(data) {
  return request.put('/api/v1/admin/config/oss', data)
}

export function testOssConnection() {
  return request.post('/api/v1/admin/config/oss/test')
}
