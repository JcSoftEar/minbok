import request from '../utils/request'

export function getPublicPackages() {
  return request({
    url: '/api/v1/public/packages',
    method: 'get'
  })
}