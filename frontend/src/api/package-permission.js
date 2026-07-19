import request from '../utils/request'

export function getPackagePermissions(packageId) {
  return request.get('/api/v1/system/package-permissions', { params: { packageId } })
}

export function updatePackagePermissions(packageId, permissionCodes) {
  return request.put(`/api/v1/system/package-permissions/${packageId}`, { permissionCodes })
}
