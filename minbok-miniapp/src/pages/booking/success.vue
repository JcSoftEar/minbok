<template>
  <view class="page">
    <view class="result">
      <u-icon name="checkmark-circle" size="160rpx" color="#10B981" />
      <view class="title">预约提交成功</view>
      <view class="desc">请等待商家确认</view>
      <view v-if="reservationId" class="order-id">预约编号：{{ reservationId }}</view>
      <view class="actions">
        <u-button text="查看我的预约" type="primary" shape="circle" @click="goOrders" />
        <u-button text="返回首页" type="default" shape="circle" custom-style="margin-top: 24rpx" @click="goHome" />
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { onLoad } from '@dcloudio/uni-app'

const reservationId = ref('')

onLoad((q) => {
  reservationId.value = String(q?.id || '')
})

function goOrders() {
  uni.switchTab({ url: '/pages/order/list' })
}
function goHome() {
  uni.switchTab({ url: '/pages/index/index' })
}
</script>

<style lang="scss" scoped>
.page { min-height: 100vh; background: #F8FAFC; display: flex; align-items: center; justify-content: center; }
.result { display: flex; flex-direction: column; align-items: center; padding: 64rpx;
  .title { margin-top: 32rpx; font-size: 40rpx; font-weight: 600; color: #1E293B; }
  .desc { margin-top: 12rpx; font-size: 28rpx; color: #64748B; }
  .order-id { margin-top: 16rpx; font-size: 24rpx; color: #94A3B8; }
  .actions { margin-top: 48rpx; width: 100%; }
}
</style>
