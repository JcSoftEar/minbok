<template>
  <view class="login-page">
    <!-- Hero 品牌头部 -->
    <view class="hero">
      <view class="hero-inner">
        <view class="logo">
          <text class="logo-text">{{ brandChar }}</text>
        </view>
        <text class="brand-name">{{ brandName }}</text>
        <text class="slogan">{{ isLoginTab ? '欢迎回来' : '门店预约，一站搞定' }}</text>
      </view>
    </view>

    <!-- 内容区（圆角上翘） -->
    <view class="content">
      <!-- Auth Tabs -->
      <view class="auth-tabs">
        <view class="auth-tab" :class="{ on: !isLoginTab }" @click="switchTab(false)">注册</view>
        <view class="auth-tab" :class="{ on: isLoginTab }" @click="switchTab(true)">登录</view>
      </view>

      <!-- 注册表单 -->
      <view class="form" :class="{ show: !isLoginTab }">
        <view class="field">
          <text class="prefix">+86</text>
          <input
            v-model="regPhone"
            type="number"
            maxlength="11"
            placeholder="请输入手机号"
            class="field-input"
          />
        </view>
        <view class="field code-field">
          <input
            v-model="regCode"
            type="number"
            maxlength="6"
            placeholder="请输入验证码"
            class="field-input"
          />
          <text
            class="suffix"
            :class="{ disable: codeCountdown > 0 || regPhone.length !== 11 }"
            @click="onSendCode"
          >{{ codeCountdown > 0 ? `${codeCountdown}s后重发` : '获取验证码' }}</text>
        </view>

        <view class="agree" @click="agreed = !agreed">
          <view class="cb" :class="{ checked: agreed }">
            <text class="cb-icon">✓</text>
          </view>
          <text class="agree-txt">我已阅读并同意 <text class="link">《用户协议》</text> 和 <text class="link">《隐私政策》</text></text>
        </view>

        <button
          class="btn-main"
          :disabled="regPhone.length !== 11 || regCode.length === 0 || !agreed"
          @click="onRegister"
        >{{ regLoading ? '注册中...' : '注册并登录' }}</button>

        <view class="divider">
          <text class="divider-text">其他登录方式</text>
        </view>
        <button class="btn-wechat" @click="onWechatLogin">
          <text class="wechat-icon">微</text>
          <text>微信一键登录</text>
        </button>
        <text class="agree-hint">未注册的手机号验证后将自动创建账号</text>
        <view class="auth-foot">
          <text>已有账号？</text>
          <text class="link" @click="switchTab(true)">去登录</text>
        </view>
      </view>

      <!-- 登录表单 -->
      <view class="form" :class="{ show: isLoginTab }">
        <view class="field">
          <text class="prefix">+86</text>
          <input
            v-model="loginPhone"
            type="number"
            maxlength="11"
            placeholder="请输入手机号"
            class="field-input"
          />
        </view>
        <view class="field">
          <input
            v-model="loginPassword"
            :type="pwdVisible ? 'text' : 'password'"
            placeholder="请输入密码"
            class="field-input"
          />
          <text class="eye" @click="pwdVisible = !pwdVisible">
            {{ pwdVisible ? '👁' : '👁‍🗨' }}
          </text>
        </view>
        <view class="forgot">
          <text class="link" @click="showForgot = true">忘记密码？</text>
        </view>

        <button
          class="btn-main"
          :disabled="loginPhone.length !== 11 || loginPassword.length < 6"
          @click="onPasswordLogin"
        >{{ loginLoading ? '登录中...' : '登录' }}</button>

        <view class="divider">
          <text class="divider-text">其他登录方式</text>
        </view>
        <button class="btn-wechat" @click="onWechatLogin">
          <text class="wechat-icon">微</text>
          <text>微信一键登录</text>
        </button>
        <view class="auth-foot">
          <text>没有账号？</text>
          <text class="link" @click="switchTab(false)">去注册</text>
        </view>
      </view>
    </view>

    <!-- 忘记密码弹窗 -->
    <view class="overlay" v-if="showForgot" @click="showForgot = false">
      <view class="forgot-sheet" @click.stop>
        <text class="sheet-title">重置密码</text>
        <view class="field">
          <text class="prefix">+86</text>
          <input
            v-model="resetPhone"
            type="number"
            maxlength="11"
            placeholder="请输入手机号"
            class="field-input"
          />
        </view>
        <view class="field code-field">
          <input
            v-model="resetCode"
            type="number"
            maxlength="6"
            placeholder="请输入验证码"
            class="field-input"
          />
          <text
            class="suffix"
            :class="{ disable: resetCodeCountdown > 0 || resetPhone.length !== 11 }"
            @click="onSendResetCode"
          >{{ resetCodeCountdown > 0 ? `${resetCodeCountdown}s后重发` : '获取验证码' }}</text>
        </view>
        <view class="field">
          <input
            v-model="resetPassword"
            :type="resetPwdVisible ? 'text' : 'password'"
            placeholder="请输入新密码（至少6位）"
            class="field-input"
          />
          <text class="eye" @click="resetPwdVisible = !resetPwdVisible">
            {{ resetPwdVisible ? '👁' : '👁‍🗨' }}
          </text>
        </view>
        <button
          class="btn-main"
          :disabled="resetPhone.length !== 11 || resetCode.length === 0 || resetPassword.length < 6"
          @click="onResetPassword"
        >{{ resetLoading ? '重置中...' : '确认重置' }}</button>
        <text class="sheet-close" @click="showForgot = false">取消</text>
      </view>
    </view>
  </view>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { useAuthStore } from '@/store/auth'
import { useTenantStore } from '@/store/tenant'

const auth = useAuthStore()
const tenantStore = useTenantStore()

const brandName = computed(() => tenantStore.info?.name || 'MinBok')
const brandChar = computed(() => brandName.value.charAt(0))

// Tab switching
const isLoginTab = ref(false)
function switchTab(login: boolean) {
  isLoginTab.value = login
}

// Register form
const regPhone = ref('')
const regCode = ref('')
const regLoading = ref(false)
const agreed = ref(true)

// Login form
const loginPhone = ref('')
const loginPassword = ref('')
const loginLoading = ref(false)
const pwdVisible = ref(false)

// SMS code countdown (register)
const codeCountdown = ref(0)
let codeTimer: ReturnType<typeof setInterval> | null = null

// Forgot password
const showForgot = ref(false)
const resetPhone = ref('')
const resetCode = ref('')
const resetPassword = ref('')
const resetLoading = ref(false)
const resetPwdVisible = ref(false)
const resetCodeCountdown = ref(0)
let resetCodeTimer: ReturnType<typeof setInterval> | null = null

function startCountdown(cd: ReturnType<typeof ref>) {
  if (cd.value > 0) return
  cd.value = 60
  const timer = setInterval(() => {
    cd.value -= 1
    if (cd.value <= 0) clearInterval(timer)
  }, 1000)
  // Store timer reference to prevent double triggers
  return timer
}

function clearTimer(timer: ReturnType<typeof setInterval> | null) {
  if (timer) { clearInterval(timer); timer = null }
}

async function onSendCode() {
  if (regPhone.value.length !== 11) {
    uni.showToast({ title: '请输入正确的手机号', icon: 'none' })
    return
  }
  try {
    await auth.sendSmsCode(regPhone.value)
    uni.showToast({ title: '验证码已发送', icon: 'success' })
    startCountdown(codeCountdown)
  } catch { /* handled by interceptor */ }
}

async function onRegister() {
  regLoading.value = true
  try {
    await auth.login(regPhone.value, regCode.value)
    uni.showToast({ title: '注册成功', icon: 'success' })
    setTimeout(() => uni.reLaunch({ url: '/pages/index/index' }), 500)
  } catch { /* handled by interceptor */ }
  finally { regLoading.value = false }
}

async function onPasswordLogin() {
  loginLoading.value = true
  try {
    await auth.passwordLogin(loginPhone.value, loginPassword.value)
    uni.showToast({ title: '登录成功', icon: 'success' })
    setTimeout(() => uni.reLaunch({ url: '/pages/index/index' }), 500)
  } catch { /* handled by interceptor */ }
  finally { loginLoading.value = false }
}

async function onWechatLogin() {
  try {
    await auth.wechatLogin()
    uni.showToast({ title: '登录成功', icon: 'success' })
    setTimeout(() => uni.reLaunch({ url: '/pages/index/index' }), 500)
  } catch { /* handled by interceptor */ }
}

async function onSendResetCode() {
  if (resetPhone.value.length !== 11) {
    uni.showToast({ title: '请输入正确的手机号', icon: 'none' })
    return
  }
  try {
    await auth.sendSmsCode(resetPhone.value)
    uni.showToast({ title: '验证码已发送', icon: 'success' })
    startCountdown(resetCodeCountdown)
  } catch { /* handled by interceptor */ }
}

async function onResetPassword() {
  resetLoading.value = true
  try {
    await auth.resetPassword(resetPhone.value, resetCode.value, resetPassword.value)
    uni.showToast({ title: '密码重置成功', icon: 'success' })
    showForgot.value = false
    // Switch to login tab
    isLoginTab.value = true
    loginPhone.value = resetPhone.value
    // Clear reset form
    resetPhone.value = ''
    resetCode.value = ''
    resetPassword.value = ''
  } catch { /* handled by interceptor */ }
  finally { resetLoading.value = false }
}
</script>

<style scoped>
.login-page {
  min-height: 100vh;
  display: flex;
  flex-direction: column;
  background: var(--bg);
}

/* ===== Hero ===== */
.hero {
  flex: 0 0 auto;
  background: linear-gradient(135deg, var(--banner-start) 0%, var(--banner-end) 100%);
  padding: 60rpx 0 80rpx;
  color: #fff;
  position: relative;
  overflow: hidden;
}
.hero::after {
  content: '';
  position: absolute;
  right: -60rpx;
  top: -60rpx;
  width: 280rpx;
  height: 280rpx;
  background: rgba(255,255,255,0.13);
  border-radius: 50%;
}
.hero::before {
  content: '';
  position: absolute;
  left: -40rpx;
  bottom: -80rpx;
  width: 200rpx;
  height: 200rpx;
  background: rgba(255,255,255,0.1);
  border-radius: 50%;
}
.hero-inner {
  display: flex;
  flex-direction: column;
  align-items: center;
  text-align: center;
  position: relative;
  z-index: 1;
}
.logo {
  width: 100rpx;
  height: 100rpx;
  border-radius: 24rpx;
  background: rgba(255,255,255,0.95);
  display: flex;
  align-items: center;
  justify-content: center;
  box-shadow: 0 8rpx 32rpx rgba(0,0,0,0.18);
  margin-bottom: 20rpx;
}
.logo-text {
  font-size: 48rpx;
  font-weight: 800;
  color: var(--brand);
}
.brand-name {
  font-size: 36rpx;
  font-weight: 800;
  letter-spacing: 2rpx;
}
.slogan {
  font-size: 24rpx;
  opacity: 0.9;
  margin-top: 8rpx;
}

/* ===== Content ===== */
.content {
  flex: 1;
  background: var(--bg);
  border-radius: 48rpx 48rpx 0 0;
  margin-top: -48rpx;
  position: relative;
  z-index: 2;
  padding: 32rpx 32rpx 0;
}

/* ===== Auth Tabs ===== */
.auth-tabs {
  display: flex;
  gap: 48rpx;
  position: relative;
  margin-bottom: 36rpx;
}
.auth-tab {
  font-size: 32rpx;
  font-weight: 600;
  color: var(--ink-3);
  padding-bottom: 12rpx;
  position: relative;
}
.auth-tab.on {
  color: var(--ink);
  font-weight: 700;
}
.auth-tab.on::after {
  content: '';
  position: absolute;
  left: 50%;
  transform: translateX(-50%);
  bottom: 0;
  width: 36rpx;
  height: 6rpx;
  border-radius: 4rpx;
  background: var(--brand);
}

/* ===== Form ===== */
.form {
  display: none;
}
.form.show {
  display: block;
}
.field {
  display: flex;
  align-items: center;
  gap: 16rpx;
  background: var(--card);
  border-radius: var(--radius-sm);
  box-shadow: var(--shadow);
  padding: 0 24rpx;
  height: 88rpx;
  margin-bottom: 20rpx;
  border: 3rpx solid transparent;
  transition: border 0.15s;
}
.field:focus-within {
  border-color: var(--brand);
}
.field .prefix {
  font-size: 28rpx;
  color: var(--ink);
  font-weight: 600;
  padding-right: 16rpx;
  border-right: 2rpx solid var(--line);
  flex: 0 0 auto;
}
.field-input {
  flex: 1;
  border: none;
  outline: none;
  font-size: 28rpx;
  color: var(--ink);
  background: transparent;
  height: 100%;
}
.field-input::placeholder {
  color: var(--ink-3);
}
.code-field .field-input {
  flex: 1;
}
.suffix {
  flex: 0 0 auto;
  font-size: 24rpx;
  color: var(--brand);
  font-weight: 600;
  padding: 8rpx 0;
  white-space: nowrap;
}
.suffix.disable {
  color: var(--ink-3);
  pointer-events: none;
}
.eye {
  font-size: 32rpx;
  color: var(--ink-3);
  flex: 0 0 auto;
  padding: 8rpx 0;
}

/* ===== Agreement ===== */
.agree {
  display: flex;
  align-items: center;
  gap: 12rpx;
  margin: 8rpx 0 28rpx;
}
.cb {
  width: 32rpx;
  height: 32rpx;
  border-radius: 8rpx;
  border: 3rpx solid var(--ink-3);
  display: flex;
  align-items: center;
  justify-content: center;
  flex: 0 0 auto;
  transition: all 0.15s;
}
.cb.checked {
  background: var(--brand);
  border-color: var(--brand);
}
.cb-icon {
  font-size: 20rpx;
  color: #fff;
  font-weight: 700;
}
.agree-txt {
  font-size: 22rpx;
  color: var(--ink-2);
}
.link {
  color: var(--brand);
  font-weight: 600;
}

/* ===== Main Button ===== */
.btn-main {
  width: 100%;
  height: 88rpx;
  line-height: 88rpx;
  border-radius: 44rpx;
  background: var(--brand);
  color: #fff;
  font-size: 30rpx;
  font-weight: 600;
  border: none;
  text-align: center;
  box-shadow: 0 12rpx 36rpx var(--brand-soft);
  letter-spacing: 2rpx;
}
.btn-main:active {
  transform: scale(0.98);
}
.btn-main[disabled] {
  opacity: 0.5;
}

/* ===== Divider & WeChat ===== */
.divider {
  display: flex;
  align-items: center;
  gap: 20rpx;
  margin: 36rpx 0 24rpx;
}
.divider::before,
.divider::after {
  content: '';
  flex: 1;
  height: 2rpx;
  background: var(--line);
}
.divider-text {
  font-size: 22rpx;
  color: var(--ink-3);
  white-space: nowrap;
}
.btn-wechat {
  width: 100%;
  height: 88rpx;
  line-height: 88rpx;
  border-radius: 44rpx;
  background: #07C160;
  color: #fff;
  font-size: 28rpx;
  font-weight: 600;
  border: none;
  text-align: center;
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 12rpx;
}
.btn-wechat:active {
  transform: scale(0.98);
}
.wechat-icon {
  width: 40rpx;
  height: 40rpx;
  line-height: 40rpx;
  border-radius: 10rpx;
  background: rgba(255,255,255,0.2);
  font-size: 24rpx;
  text-align: center;
}
.agree-hint {
  font-size: 20rpx;
  color: var(--ink-3);
  text-align: center;
  margin-top: 20rpx;
}
.auth-foot {
  text-align: center;
  margin-top: 28rpx;
  font-size: 24rpx;
  color: var(--ink-3);
  padding-bottom: 40rpx;
}

/* ===== Forgot Password Modal ===== */
.overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: rgba(0,0,0,0.4);
  z-index: 100;
  display: flex;
  align-items: flex-end;
  justify-content: center;
}
.forgot-sheet {
  width: 100%;
  background: var(--card);
  border-radius: 32rpx 32rpx 0 0;
  padding: 48rpx 32rpx 60rpx;
}
.sheet-title {
  font-size: 34rpx;
  font-weight: 700;
  color: var(--ink);
  margin-bottom: 32rpx;
  text-align: center;
}
.sheet-close {
  display: block;
  text-align: center;
  margin-top: 24rpx;
  font-size: 26rpx;
  color: var(--ink-3);
}
.forgot {
  text-align: right;
  margin: -8rpx 4rpx 24rpx;
}
.forgot .link {
  font-size: 24rpx;
  color: var(--ink-2);
  font-weight: 400;
}
</style>