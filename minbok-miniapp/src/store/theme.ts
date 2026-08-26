import { defineStore } from 'pinia'
import { ref, watch } from 'vue'

type ThemeName = 'emerald' | 'blue' | 'coral' | 'violet'

const STORAGE_KEY = 'mb_theme'

export const useThemeStore = defineStore('theme', () => {
  const current = ref<ThemeName>('emerald')

  function apply(name: ThemeName) {
    current.value = name
    uni.setStorageSync(STORAGE_KEY, name)
    // 设置到 document 根元素
    // #ifdef H5
    document.documentElement.setAttribute('data-theme', name)
    // #endif
    // #ifdef MP-WEIXIN
    // 小程序端通过 page-meta 或全局样式切换
    // #endif
  }

  function init() {
    const saved = uni.getStorageSync(STORAGE_KEY) as ThemeName | ''
    if (saved && ['emerald', 'blue', 'coral', 'violet'].includes(saved)) {
      apply(saved)
    } else {
      apply('emerald')
    }
  }

  return { current, apply, init }
})