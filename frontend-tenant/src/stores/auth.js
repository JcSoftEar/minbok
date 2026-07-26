import { defineStore } from 'pinia'
import { tenantLogin as tenantLoginApi, getProfile, logout as logoutApi, getUserMenus } from '../api/auth'

function transformMenuPaths(menus) {
  return menus.map(m => {
    const item = { ...m }
    if (item.path && !item.path.startsWith('/app')) {
      item.path = '/app' + item.path
    }
    if (item.children?.length) {
      item.children = transformMenuPaths(item.children)
    }
    return item
  })
}

export const useAuthStore = defineStore('auth', {
  state: () => ({
    token: localStorage.getItem('token') || '',
    userInfo: JSON.parse(localStorage.getItem('userInfo') || 'null'),
    menus: []
  }),

  getters: {
    isLoggedIn: (state) => !!state.token,
    permissions: (state) => state.userInfo?.permissions || [],
    roles: (state) => state.userInfo?.roles || [],
    tenantName: (state) => state.userInfo?.tenantName || '',
    packageId: (state) => state.userInfo?.packageId || 0,
    packageName: (state) => state.userInfo?.packageName || '',
    realName: (state) => state.userInfo?.realName || state.userInfo?.nickname || ''
  },

  actions: {
    async tenantLogin(credentials) {
      const res = await tenantLoginApi(credentials)
      const { token, user } = res.data
      this.token = token
      this.userInfo = user
      localStorage.setItem('token', token)
      localStorage.setItem('userInfo', JSON.stringify(user))
      return res
    },

    async fetchProfile() {
      try {
        const res = await getProfile()
        this.userInfo = res.data
        localStorage.setItem('userInfo', JSON.stringify(res.data))
      } catch {
        this.logout()
      }
    },

    async fetchMenus() {
      try {
        const res = await getUserMenus()
        const menus = res.data || []
        // Transform backend paths (/xxx -> /app/xxx) to match new route structure
        this.menus = transformMenuPaths(menus)
      } catch {
        this.menus = []
      }
    },

    async logout() {
      try {
        await logoutApi()
      } catch {
        // ignore
      }
      this.token = ''
      this.userInfo = null
      this.menus = []
      localStorage.removeItem('token')
      localStorage.removeItem('userInfo')
    },

    hasPermission(code) {
      if (this.permissions.includes('*:*:*')) return true
      return this.permissions.includes(code)
    }
  }
})
