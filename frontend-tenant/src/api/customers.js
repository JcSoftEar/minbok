import request from '../utils/request'

export function getCustomerList(params) {
  return request.get('/api/v1/tenant/customers', { params })
}

export function createCustomer(data) {
  return request.post('/api/v1/tenant/customers', data)
}

export function updateCustomer(id, data) {
  return request.put(`/api/v1/tenant/customers/${id}`, data)
}

export function deleteCustomer(id) {
  return request.delete(`/api/v1/tenant/customers/${id}`)
}
