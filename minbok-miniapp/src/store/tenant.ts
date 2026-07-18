import { defineStore } from 'pinia'
import { ref } from 'vue'
import * as tenantApi from '@/api/tenant'
import type { ClientTenant } from '@/types/models'

export const useTenantStore = defineStore('tenant', () => {
  const info = ref<ClientTenant | null>(null)
  const loaded = ref(false)

  async function fetchInfo() {
    info.value = await tenantApi.getInfo()
    loaded.value = true
    return info.value
  }

  function clear() {
    info.value = null
    loaded.value = false
  }

  return { info, loaded, fetchInfo, clear }
})
