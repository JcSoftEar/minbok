<template>
  <view class="page">
    <view v-if="loading" class="loading">加载中...</view>
    <view v-else-if="items.length === 0" class="empty">暂无服务项目</view>
    <view v-else class="list">
      <view v-for="it in items" :key="it.id" class="item-card" @click="goBooking(it.id)">
        <view class="name">{{ it.name }}</view>
        <view class="meta">
          <text class="duration">{{ it.duration }}分钟</text>
          <text class="price">¥{{ formatPrice(it.price) }}</text>
        </view>
        <view v-if="it.description" class="desc">{{ it.description }}</view>
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { onLoad } from '@dcloudio/uni-app'
import { getItems } from '@/api/service'
import { formatPrice } from '@/utils/format'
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
.page { min-height: 100vh; background: #F8FAFC; padding-bottom: 32rpx; }
.list { padding: 24rpx 32rpx; }
.item-card { background: #fff; border-radius: 20rpx; padding: 24rpx; margin-bottom: 24rpx;
  .name { font-size: 32rpx; font-weight: 600; color: #1E293B; }
  .meta { display: flex; justify-content: space-between; margin-top: 12rpx;
    .duration { font-size: 26rpx; color: #94A3B8; }
    .price { font-size: 30rpx; color: #EF4444; font-weight: 600; }
  }
  .desc { margin-top: 12rpx; font-size: 26rpx; color: #64748B; }
}
.loading, .empty { text-align: center; padding: 80rpx 0; color: #94A3B8; }
</style>
