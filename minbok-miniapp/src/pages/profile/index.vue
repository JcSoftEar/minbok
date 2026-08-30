<template>
  <view class="mine">
    <scroll-view scroll-y class="screen">
      <!-- 渐变头部 -->
      <view class="mine-head">
        <view class="user-row">
          <view v-if="auth.isLoggedIn" class="user-block" @click="editProfile">
            <image v-if="auth.customer?.avatar" :src="auth.customer.avatar" class="ava-img" />
            <view v-else class="ava">{{ (auth.customer?.name || 'U').charAt(0) }}</view>
            <view class="user-info">
              <text class="nick">{{ auth.customer?.name || '用户' }}</text>
              <view class="level">
                <Icon name="crown" :size="12" color="#fff" />
                <text class="level-text">会员</text>
              </view>
            </view>
          </view>
          <view v-else class="user-block" @click="goLogin">
            <view class="ava">?</view>
            <view class="user-info">
              <text class="nick">点击登录</text>
              <view class="level">
                <text class="level-text">享受更多权益</text>
              </view>
            </view>
          </view>
          <view class="edit-icon" @click="editProfile">
            <Icon name="edit" :size="20" color="rgba(255,255,255,0.85)" />
          </view>
        </view>

        <!-- 会员卡 -->
        <view class="member-card">
          <view class="mc-label">MINBOK 会员卡</view>
          <view class="mc-no">NO. {{ auth.customer?.id || '00000000' }}</view>
          <view class="mc-foot">
            <text class="mc-item">积分 0</text>
            <text class="mc-item">成长值 0</text>
          </view>
        </view>
      </view>

      <!-- 资产区（浮于头部之上） -->
      <view class="assets">
        <view class="asset" @click="goCardPkg">
          <Icon name="card" :size="22" color="var(--brand)" />
          <text class="asset-num">0</text>
          <text class="asset-label">卡包</text>
        </view>
        <view class="asset" @click="goCoupons">
          <Icon name="ticket" :size="22" color="var(--brand)" />
          <text class="asset-num">0</text>
          <text class="asset-label">优惠券</text>
        </view>
        <view class="asset">
          <Icon name="coin" :size="22" color="var(--brand)" />
          <text class="asset-num">0</text>
          <text class="asset-label">积分</text>
        </view>
        <view class="asset">
          <Icon name="wallet" :size="22" color="var(--brand)" />
          <text class="asset-num">¥0</text>
          <text class="asset-label">余额</text>
        </view>
      </view>

      <!-- 我的订单快捷入口 -->
      <view class="mine-section">
        <view class="sec-title">我的订单</view>
        <view class="order-shortcut">
          <view class="os-item" @click="goOrdersTab(0)">
            <Icon name="clock" :size="23" color="var(--ink-2)" />
            <text class="os-label">待服务</text>
            <view v-if="pendingCount > 0" class="os-badge">{{ pendingCount }}</view>
          </view>
          <view class="os-item" @click="goOrdersTab(3)">
            <Icon name="star" :size="23" color="var(--ink-2)" />
            <text class="os-label">待评价</text>
          </view>
          <view class="os-item" @click="goOrders">
            <Icon name="order" :size="23" color="var(--ink-2)" />
            <text class="os-label">全部订单</text>
          </view>
          <view class="os-item">
            <Icon name="ticket" :size="23" color="var(--ink-2)" />
            <text class="os-label">退款/售后</text>
          </view>
        </view>
      </view>

      <!-- 服务功能区 -->
      <view class="mine-section">
        <view class="mine-row" @click="goAddress">
          <view class="row-ico"><Icon name="loc" :size="19" color="var(--brand)" /></view>
          <text class="row-txt">收货地址</text>
          <view class="row-chev"><Icon name="chevron-right" :size="17" color="var(--ink-3)" /></view>
        </view>
        <view class="mine-row" @click="goMyStaff">
          <view class="row-ico"><Icon name="users" :size="19" color="var(--brand)" /></view>
          <text class="row-txt">我的技师</text>
          <view class="row-chev"><Icon name="chevron-right" :size="17" color="var(--ink-3)" /></view>
        </view>
        <view class="mine-row" @click="goInvite">
          <view class="row-ico"><Icon name="gift" :size="19" color="var(--brand)" /></view>
          <text class="row-txt">邀请有礼</text>
          <text class="row-val">得 200 积分</text>
          <view class="row-chev"><Icon name="chevron-right" :size="17" color="var(--ink-3)" /></view>
        </view>
      </view>

      <!-- 其他设置 -->
      <view class="mine-section">
        <view class="mine-row" @click="goService">
          <view class="row-ico"><Icon name="headset" :size="19" color="var(--brand)" /></view>
          <text class="row-txt">联系客服</text>
          <text class="row-val">9:00 - 22:00</text>
          <view class="row-chev"><Icon name="chevron-right" :size="17" color="var(--ink-3)" /></view>
        </view>
        <view class="mine-row" @click="goSettings">
          <view class="row-ico"><Icon name="gear" :size="19" color="var(--brand)" /></view>
          <text class="row-txt">设置</text>
          <view class="row-chev"><Icon name="chevron-right" :size="17" color="var(--ink-3)" /></view>
        </view>
      </view>

      <view v-if="auth.isLoggedIn" class="logout-wrap" @click="onLogout">
        <text class="logout-text">退出登录</text>
      </view>

      <view style="height: 140rpx" />
    </scroll-view>

    <TabBar :current="3" />
  </view>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useAuthStore } from '@/store/auth'
import Icon from '@/components/Icon.vue'
import TabBar from '@/components/TabBar.vue'

const auth = useAuthStore()
const pendingCount = ref(0)

function goLogin() {
  uni.navigateTo({ url: '/pages/login/index' })
}

function goOrders() {
  uni.switchTab({ url: '/pages/order/list' })
}

function goOrdersTab(status: number) {
  uni.switchTab({ url: '/pages/order/list' })
}

function goCardPkg() {}
function goCoupons() {}
function goAddress() {}
function goMyStaff() {}
function goInvite() {}
function goService() {}
function goSettings() {}
function editProfile() {
  uni.navigateTo({ url: '/pages/profile/edit' })
}

function onLogout() {
  uni.showModal({
    title: '提示',
    content: '确定退出登录吗？',
    success: (res) => {
      if (res.confirm) {
        auth.logout()
        uni.showToast({ title: '已退出', icon: 'success' })
      }
    }
  })
}
</script>

<style lang="scss" scoped>
.mine {
  display: flex;
  flex-direction: column;
  height: 100vh;
  background: var(--bg);
}

.screen {
  flex: 1;
}

/* 渐变头部 */
.mine-head {
  background: linear-gradient(135deg, var(--brand), var(--brand-2));
  padding: 52rpx 36rpx 120rpx;
  color: #fff;
  position: relative;
  overflow: hidden;

  &::after {
    content: '';
    position: absolute;
    right: -80rpx;
    top: -60rpx;
    width: 300rpx;
    height: 300rpx;
    background: rgba(255, 255, 255, 0.12);
    border-radius: 50%;
  }
}

.user-row {
  display: flex;
  align-items: center;
  gap: 24rpx;
  position: relative;
  z-index: 1;
}

.user-block {
  display: flex;
  align-items: center;
  gap: 24rpx;
  flex: 1;
}

.ava,
.ava-img {
  width: 108rpx;
  height: 108rpx;
  border-radius: 50%;
  flex-shrink: 0;
}

.ava {
  background: rgba(255, 255, 255, 0.28);
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 44rpx;
  font-weight: 700;
  border: 4rpx solid rgba(255, 255, 255, 0.5);
}

.ava-img {
  object-fit: cover;
  border: 4rpx solid rgba(255, 255, 255, 0.5);
}

.user-info {
  display: flex;
  flex-direction: column;
  gap: 10rpx;
}

.nick {
  font-size: 34rpx;
  font-weight: 700;
}

.level {
  display: inline-flex;
  align-items: center;
  gap: 8rpx;
  font-size: 22rpx;
  background: rgba(255, 255, 255, 0.22);
  padding: 6rpx 20rpx;
  border-radius: 40rpx;
  font-weight: 600;
}

.level-text {
  font-size: 22rpx;
}

.edit-icon {
  flex-shrink: 0;
}

/* 会员卡 */
.member-card {
  margin-top: 36rpx;
  background: rgba(255, 255, 255, 0.16);
  border: 2rpx solid rgba(255, 255, 255, 0.28);
  border-radius: 32rpx;
  padding: 26rpx 30rpx;
  position: relative;
  z-index: 1;
}

.mc-label {
  font-size: 21rpx;
  opacity: 0.85;
  letter-spacing: 2rpx;
}

.mc-no {
  font-size: 30rpx;
  font-weight: 700;
  margin-top: 8rpx;
  letter-spacing: 2rpx;
}

.mc-foot {
  display: flex;
  justify-content: space-between;
  margin-top: 20rpx;
}

.mc-item {
  font-size: 23rpx;
  opacity: 0.9;
}

/* 资产区 */
.assets {
  margin: -72rpx 32rpx 0;
  background: var(--card);
  border-radius: var(--radius);
  box-shadow: var(--shadow);
  padding: 32rpx 16rpx;
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  position: relative;
  z-index: 2;
}

.asset {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 12rpx;
}

.asset-num {
  font-size: 32rpx;
  font-weight: 700;
  color: var(--ink);
}

.asset-label {
  font-size: 22rpx;
  color: var(--ink-3);
}

/* 通用 section */
.mine-section {
  margin: 28rpx 32rpx 0;
  background: var(--card);
  border-radius: var(--radius);
  box-shadow: var(--shadow);
  padding: 8rpx 0;
}

.sec-title {
  font-size: 26rpx;
  font-weight: 700;
  color: var(--ink);
  padding: 24rpx 32rpx 12rpx;
}

/* 订单快捷入口 */
.order-shortcut {
  display: grid;
  grid-template-columns: repeat(4, 1fr);
  padding: 28rpx 8rpx;
}

.os-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 14rpx;
  position: relative;
}

.os-label {
  font-size: 23rpx;
  color: var(--ink-2);
}

.os-badge {
  position: absolute;
  top: -8rpx;
  right: 32rpx;
  min-width: 32rpx;
  height: 32rpx;
  border-radius: 16rpx;
  background: var(--danger);
  color: #fff;
  font-size: 20rpx;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 0 8rpx;
}

/* 菜单行 */
.mine-row {
  display: flex;
  align-items: center;
  gap: 24rpx;
  padding: 28rpx 32rpx;
}

.row-ico {
  width: 72rpx;
  height: 72rpx;
  border-radius: 20rpx;
  background: var(--brand-soft);
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
}

.row-txt {
  flex: 1;
  font-size: 28rpx;
  color: var(--ink);
  font-weight: 500;
}

.row-val {
  font-size: 24rpx;
  color: var(--ink-3);
}

.row-chev {
  flex-shrink: 0;
}

/* 退出 */
.logout-wrap {
  margin: 40rpx 32rpx 0;
  text-align: center;
  padding: 28rpx 0;
  background: var(--card);
  border-radius: var(--radius);
  box-shadow: var(--shadow);
}

.logout-text {
  font-size: 28rpx;
  color: var(--danger);
  font-weight: 500;
}
</style>