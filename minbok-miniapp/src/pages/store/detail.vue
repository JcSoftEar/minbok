<template>
  <view class="page">
    <view v-if="loading" class="loading">加载中...</view>
    <view v-else-if="!store" class="empty">门店不存在</view>
    <view v-else class="detail">
      <view class="hero">
        <view class="name">{{ store.storeName }}</view>
        <view class="contact">联系人：{{ store.contactName }}</view>
      </view>
      <view class="info-card">
        <view class="row">
          <text class="label">地址</text>
          <text class="value">{{ store.address || '暂无' }}</text>
        </view>
        <view class="row">
          <text class="label">营业时间</text>
          <text class="value">{{ store.businessHours || '09:00-21:00' }}</text>
        </view>
        <view class="row">
          <text class="label">联系电话</text>
          <text class="value">{{ store.contactPhone || '暂无' }}</text>
        </view>
      </view>
      <view class="actions">
        <u-button text="查看服务项目" type="primary" shape="circle" @click="goService" />
        <u-button text="立即预约" type="success" shape="circle" custom-style="margin-top: 24rpx" @click="goBooking" />
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { onLoad } from '@dcloudio/uni-app'
import { getStoreDetail } from '@/api/store'
import type { Store } from '@/types/models'

const store = ref<Store | null>(null)
const loading = ref(true)
const storeId = ref('')

onLoad((q) => {
  storeId.value = String(q?.id || '')
})

onMounted(async () => {
  if (!storeId.value) {
    loading.value = false
    return
  }
  try {
    store.value = await getStoreDetail(storeId.value)
  } catch {
    // ignore
  } finally {
    loading.value = false
  }
})

function goService() {
  uni.navigateTo({ url: `/pages/service/list?storeId=${storeId.value}` })
}

function goBooking() {
  uni.navigateTo({ url: `/pages/booking/create?storeId=${storeId.value}` })
}
</script>

<style lang="scss" scoped>
.page { min-height: 100vh; background: #F8FAFC; padding-bottom: 32rpx; }
.hero { padding: 48rpx 32rpx; background: linear-gradient(135deg, #6366F1 0%, #818CF8 100%); color: #fff;
  .name { font-size: 44rpx; font-weight: 600; }
  .contact { margin-top: 12rpx; font-size: 26rpx; opacity: 0.9; }
}
.info-card { margin: 24rpx 32rpx; background: #fff; border-radius: 20rpx; padding: 24rpx; }
.row { display: flex; justify-content: space-between; padding: 16rpx 0; border-bottom: 1rpx solid #F1F5F9;
  &:last-child { border-bottom: none; }
  .label { color: #94A3B8; font-size: 26rpx; }
  .value { color: #475569; font-size: 28rpx; }
}
.actions { margin: 24rpx 32rpx; }
.loading, .empty { text-align: center; padding: 80rpx 0; color: #94A3B8; }
</style>
