<template>
  <view class="page page-container">
    <view v-if="loading" class="loading-state">加载中...</view>
    <view v-else-if="items.length === 0" class="empty-state">暂无服务项目</view>
    <view v-else class="list-wrap">
      <view v-for="it in items" :key="it.id" class="svc-card card" @click="goBooking(it.id)">
        <view class="svc-header">
          <view class="svc-icon" :style="{ background: 'var(--brand-soft)' }">
            <Icon name="cut" :size="28" color="var(--brand)" />
          </view>
          <view class="svc-info">
            <text class="svc-name">{{ it.name }}</text>
            <text v-if="it.description" class="svc-desc">{{ it.description }}</text>
          </view>
        </view>
        <view class="svc-meta">
          <view class="meta-item">
            <Icon name="clock" :size="14" color="var(--ink-2)" />
            <text class="svc-duration">{{ it.duration }}分钟</text>
          </view>
          <text class="svc-price">¥{{ it.price }}</text>
        </view>
        <view class="svc-action">
          <view class="btn-primary" style="padding: 12rpx 32rpx; font-size: 24rpx;">立即预约</view>
        </view>
      </view>
    </view>
    <view style="height: 120rpx" />
    <TabBar :current="1" />
  </view>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { onLoad } from '@dcloudio/uni-app'
import { getItems } from '@/api/service'
import Icon from '@/components/Icon.vue'
import TabBar from '@/components/TabBar.vue'
import type { ServiceItem } from '@/types/models'

const items = ref<ServiceItem[]>([])
const loading = ref(true)
const storeId = ref('')

onLoad((q) => {
  storeId.value = String(q?.storeId || '')
})

onMounted(async () => {
  try {
    items.value = await getItems(storeId.value ? { storeId: storeId.value } : undefined)
  } catch {
    // ignore
  } finally {
    loading.value = false
  }
})

function goBooking(serviceItemId: string) {
  uni.navigateTo({ url: `/pages/booking/create?storeId=${storeId.value}&serviceItemId=${serviceItemId}` })
}
</script>

<style lang="scss" scoped>
.list-wrap {
  padding: 32rpx;
  display: flex;
  flex-direction: column;
  gap: 24rpx;
}

.svc-card {
  padding: 24rpx;
}

.svc-header {
  display: flex;
  gap: 20rpx;
  margin-bottom: 16rpx;
}

.svc-icon {
  width: 80rpx;
  height: 80rpx;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}

.svc-info {
  flex: 1;
}

.svc-name {
  font-size: 30rpx;
  font-weight: 700;
  color: var(--ink);
  display: block;
  margin-bottom: 6rpx;
}

.svc-desc {
  font-size: 24rpx;
  color: var(--ink-3);
  display: block;
}

.svc-meta {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 16rpx;
}

.meta-item {
  display: flex;
  align-items: center;
  gap: 6rpx;
}

.svc-duration {
  font-size: 24rpx;
  color: var(--ink-2);
}

.svc-price {
  font-size: 32rpx;
  font-weight: 700;
  color: var(--brand);
}

.svc-action {
  display: flex;
  justify-content: flex-end;
}
</style>