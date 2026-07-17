import request from '../utils/request'

export function getConfig() {
  return request.get('/api/v1/config')
}
