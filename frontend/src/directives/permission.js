import { useAuthStore } from '../stores/auth'

export default {
  mounted(el, binding) {
    const authStore = useAuthStore()
    const { value } = binding

    if (value && !authStore.hasPermission(value)) {
      el.parentNode?.removeChild(el)
    }
  }
}
