<template>
  <view class="custom-tabbar safe-bottom">
    <view
      v-for="(tab, idx) in tabs"
      :key="idx"
      :class="['tab', { on: current === idx }]"
      @click="onTab(idx)"
    >
      <Icon :name="tab.icon" :size="22" :color="current === idx ? 'var(--brand)' : 'var(--ink-3)'" />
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
  { label: '预约', icon: 'book', url: '/pages/public/book' },
  { label: '订单', icon: 'order', url: '/pages/order/list' },
  { label: '我的', icon: 'user', url: '/pages/profile/index' }
]

function onTab(idx: number) {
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

</style>