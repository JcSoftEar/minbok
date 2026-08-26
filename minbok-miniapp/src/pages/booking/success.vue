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
import { ref, onMounted } from 'vue'
import { onLoad } from '@dcloudio/uni-app'
import { subscribeBookingSuccess, subscribeBookingRemind } from '@/utils/notify'

const reservationId = ref('')

onLoad((q) => {
  reservationId.value = String(q?.id || '')
})

onMounted(() => {
  subscribeTemplates()
})

async function subscribeTemplates() {
  const successTmpl = import.meta.env.VITE_TMPL_BOOKING_SUCCESS as string
  const remindTmpl = import.meta.env.VITE_TMPL_BOOKING_REMIND as string

  if (!successTmpl) return

  const successAccepted = await subscribeBookingSuccess(successTmpl)

  if (successAccepted && remindTmpl) {
    await subscribeBookingRemind(remindTmpl)
    uni.showToast({ title: '已订阅通知，预约状态变化时将提醒您', icon: 'none' })
  } else if (successAccepted) {
    uni.showToast({ title: '已订阅预约成功通知', icon: 'none' })
  } else {
    uni.showToast({ title: '订阅通知后可及时获取预约状态变化', icon: 'none' })
  }
}

function goOrders() {
  uni.switchTab({ url: '/pages/order/list' })
}
function goHome() {
  uni.switchTab({ url: '/pages/index/index' })
}
</script>

<style lang="scss" scoped>
.page { min-height: 100vh; background: var(--bg); display: flex; align-items: center; justify-content: center; }
.result { display: flex; flex-direction: column; align-items: center; padding: 64rpx;
  .title { margin-top: 32rpx; font-size: 40rpx; font-weight: 600; color: var(--ink); }
  .desc { margin-top: 12rpx; font-size: 28rpx; color: var(--ink-2); }
  .order-id { margin-top: 16rpx; font-size: 24rpx; color: var(--ink-3); }
  .actions { margin-top: 48rpx; width: 100%; }
}
</style>
