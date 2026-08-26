<template>
  <view class="custom-tabbar safe-bottom">
    <view
      v-for="(tab, idx) in tabs"
      :key="idx"
      :class="['tab', { on: current === idx }, { 'has-plus': tab.isPlus }]"
      @click="onTab(idx)"
    >
      <!-- 凸起扫一扫按钮 -->
      <view v-if="tab.isPlus" class="plus-btn">
        <Icon name="plus" :size="22" color="#fff" />
      </view>
      <!-- 普通图标 -->
      <Icon v-else :name="tab.icon" :size="22" :color="current === idx ? 'var(--brand)' : 'var(--ink-3)'" />
      <text :class="['tab-label', { on: current === idx }]">{{ tab.label }}</text>
    </view>
  </view>
</template>

<script setup lang="ts">
import { ref, watch } from 'vue'
import Icon from '@/components/Icon.vue'

const props = defineProps<{
  current: number
}>()

const emit = defineEmits<{
  (e: 'change', index: number): void
}>()

const tabs = [
  { label: '首页', icon: 'home', url: '/pages/index/index' },
  { label: '预约', icon: 'book', url: '/pages/service/list' },
  { label: '扫一扫', icon: 'plus', isPlus: true, url: '' },
  { label: '订单', icon: 'order', url: '/pages/order/list' },
  { label: '我的', icon: 'user', url: '/pages/profile/index' }
]

function onTab(idx: number) {
  if (idx === 2) {
    // 扫一扫
    uni.scanCode?.({
      success: (res: any) => {
        console.log('scan result:', res.result)
      },
      fail: () => {
        uni.showToast({ title: '扫码功能不可用', icon: 'none' })
      }
    })
    return
  }
  if (idx === props.current) return
  emit('change', idx)
  const tab = tabs[idx]
  if (tab.url) {
    uni.switchTab({ url: tab.url })
  }
}
</script>

<style scoped>
.custom-tabbar {
  position: fixed;
  left: 0;
  right: 0;
  bottom: 0;
  height: 100rpx;
  background: var(--card);
  border-top: 1px solid var(--line);
  display: flex;
  align-items: center;
  justify-content: space-around;
  z-index: 999;
}

.tab {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 6rpx;
  flex: 1;
}

.tab-label {
  font-size: 20rpx;
  color: var(--ink-3);
  font-weight: 500;
}

.tab-label.on {
  color: var(--brand);
  font-weight: 600;
}

/* 凸起扫一扫按钮 */
.plus-btn {
  width: 84rpx;
  height: 84rpx;
  border-radius: 50%;
  background: var(--brand);
  display: flex;
  align-items: center;
  justify-content: center;
  margin-top: -28rpx;
  box-shadow: 0 6rpx 14rpx var(--brand-soft);
}

.has-plus .tab-label {
  margin-top: -8rpx;
}
</style>