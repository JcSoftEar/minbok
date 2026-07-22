<template>
  <view class="login-page">
    <view class="brand">
      <view class="brand-logo">{{ tenantName ? tenantName.charAt(0) : 'M' }}</view>
      <view class="brand-name">{{ tenantName || 'MinBok' }}</view>
      <view class="brand-sub">预约小程序</view>
    </view>

    <view class="form">
      <u-input
        v-model="phone"
        placeholder="请输入手机号"
        type="number"
        maxlength="11"
        border="surround"
        clearable
      />
      <view class="code-row">
        <u-input
          v-model="code"
          placeholder="验证码"
          type="number"
          maxlength="6"
          border="surround"
          clearable
        />
        <u-button
          :text="countdown > 0 ? `${countdown}s 后重试` : '获取验证码'"
          :disabled="countdown > 0 || phone.length !== 11"
          type="primary"
          @click="onSendCode"
        />
      </view>

      <u-button
        text="登录"
        type="primary"
        shape="circle"
        :loading="loading"
        :disabled="phone.length !== 11 || code.length === 0"
        custom-style="margin-top: 32rpx"
        @click="onLogin"
      />

      <u-button
        text="微信一键登录"
        type="success"
        shape="circle"
        :loading="wechatLoading"
        class="wechat-btn"
        @click="onWechatLogin"
      />

      <view class="divider">
        <text class="divider-text">其他登录方式</text>
      </view>

      <view class="tips">开发环境验证码固定 1234</view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { useAuthStore } from '@/store/auth'
import { useTenantStore } from '@/store/tenant'

const auth = useAuthStore()
const tenantStore = useTenantStore()

const phone = ref('')
const code = ref('')
const loading = ref(false)
const wechatLoading = ref(false)
const countdown = ref(0)
let timer: ReturnType<typeof setInterval> | null = null

const tenantName = computed(() => tenantStore.info?.name || '')

async function onSendCode() {
  if (phone.value.length !== 11) {
    uni.showToast({ title: '请输入正确的手机号', icon: 'none' })
    return
  }
  try {
    await auth.sendSmsCode(phone.value)
    uni.showToast({ title: '验证码已发送', icon: 'success' })
    countdown.value = 60
    timer = setInterval(() => {
      countdown.value -= 1
      if (countdown.value <= 0 && timer) {
        clearInterval(timer)
        timer = null
      }
    }, 1000)
  } catch {
    // 错误已在拦截器提示
  }
}

async function onLogin() {
  loading.value = true
  try {
    await auth.login(phone.value, code.value)
    uni.showToast({ title: '登录成功', icon: 'success' })
    setTimeout(() => {
      uni.reLaunch({ url: '/pages/index/index' })
    }, 500)
  } catch {
    // 错误已在拦截器提示
  } finally {
    loading.value = false
  }
}

async function onWechatLogin() {
  wechatLoading.value = true
  try {
    await auth.wechatLogin()
    uni.showToast({ title: '登录成功', icon: 'success' })
    setTimeout(() => {
      uni.reLaunch({ url: '/pages/index/index' })
    }, 500)
  } catch {
    // 错误已在拦截器提示
  } finally {
    wechatLoading.value = false
  }
}
</script>

<style lang="scss" scoped>
.login-page {
  min-height: 100vh;
  padding: 64rpx 48rpx;
  background: linear-gradient(180deg, #EEF2FF 0%, #F8FAFC 40%);
}

.brand {
  display: flex;
  flex-direction: column;
  align-items: center;
  padding: 48rpx 0 64rpx;

  &-logo {
    width: 120rpx;
    height: 120rpx;
    border-radius: 30rpx;
    background: #6366F1;
    color: #fff;
    font-size: 56rpx;
    font-weight: 600;
    display: flex;
    align-items: center;
    justify-content: center;
    box-shadow: 0 8rpx 24rpx rgba(99, 102, 241, 0.3);
  }

  &-name {
    margin-top: 24rpx;
    font-size: 40rpx;
    font-weight: 600;
    color: #1E293B;
  }

  &-sub {
    margin-top: 8rpx;
    font-size: 26rpx;
    color: #94A3B8;
  }
}

.form {
  background: #fff;
  border-radius: 24rpx;
  padding: 32rpx;
  box-shadow: 0 4rpx 16rpx rgba(0, 0, 0, 0.04);
}

.code-row {
  display: flex;
  align-items: center;
  gap: 16rpx;
  margin-top: 24rpx;

  :deep(.u-input) {
    flex: 1;
  }
}

.tips {
  margin-top: 32rpx;
  text-align: center;
  font-size: 24rpx;
  color: #94A3B8;
}

.wechat-btn {
  margin-top: 24rpx;
  --u-button-bg-color: #07C160;
  --u-button-border-color: #07C160;
  --u-button-text-color: #fff;
}

.divider {
  margin-top: 48rpx;
  margin-bottom: 24rpx;
  display: flex;
  align-items: center;
  justify-content: center;

  &::before,
  &::after {
    content: '';
    flex: 1;
    height: 1px;
    background: #E2E8F0;
  }

  &-text {
    padding: 0 24rpx;
    font-size: 24rpx;
    color: #94A3B8;
  }
}
</style>
