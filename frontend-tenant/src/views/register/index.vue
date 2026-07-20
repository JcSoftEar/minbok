<template>
  <div class="register-page">
    <div class="register-card">
      <div class="register-brand">
        <div class="brand-icon">
          <svg width="40" height="40" viewBox="0 0 40 40" fill="none">
            <rect width="40" height="40" rx="10" fill="#6366F1"/>
            <path d="M12 26V14L20 20L28 14V26" stroke="white" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"/>
          </svg>
        </div>
        <h2 class="brand-title">注册 MinBok</h2>
        <p class="brand-desc">个体服务者的私域经营好帮手</p>
      </div>

      <el-form v-if="!registered" ref="formRef" :model="form" :rules="rules" class="register-form" @submit.prevent="handleRegister">
        <el-form-item prop="realName">
          <el-input v-model="form.realName" placeholder="姓名" size="large" />
        </el-form-item>
        <el-form-item prop="phone">
          <el-input v-model="form.phone" placeholder="手机号" size="large" maxlength="11" @input="onPhoneInput" />
        </el-form-item>
        <el-form-item prop="username">
          <el-input v-model="form.username" placeholder="用户名（用于登录）" size="large" maxlength="20" @blur="onUsernameBlur" />
        </el-form-item>
        <el-form-item prop="password">
          <el-input v-model="form.password" type="password" placeholder="密码" size="large" show-password @input="onPasswordInput" />
        </el-form-item>
        <div class="password-strength" v-if="form.password">
          <el-progress :percentage="strengthPercent" :color="strengthColor" :stroke-width="6" :show-text="false" />
          <span class="strength-label" :style="{ color: strengthColor }">{{ strengthLabel }}</span>
        </div>
        <el-form-item prop="confirmPassword">
          <el-input v-model="form.confirmPassword" type="password" placeholder="确认密码" size="large" show-password />
        </el-form-item>
        <el-form-item prop="agreement">
          <el-checkbox v-model="form.agreement">
            我已阅读并同意 <el-link type="primary" :underline="false" href="#" @click.prevent>《用户协议》</el-link>和<el-link type="primary" :underline="false" href="#" @click.prevent>《隐私政策》</el-link>
          </el-checkbox>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :loading="loading" size="large" class="register-btn" native-type="submit">
            {{ loading ? '注册中...' : '注册 / 立即开通' }}
          </el-button>
        </el-form-item>
      </el-form>

      <div v-if="registered" class="register-success">
        <div class="success-icon">🎉</div>
        <h3>注册成功</h3>
        <p>正在跳转到后台...</p>
      </div>

      <div class="register-footer" v-if="!registered">
        <span>已有账号？</span>
        <router-link to="/login">登录</router-link>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useAuthStore } from '../../stores/auth'
import { register as registerApi, checkPhone, checkUsername } from '../../api/auth'

const router = useRouter()
const route = useRoute()
const authStore = useAuthStore()
const formRef = ref(null)
const loading = ref(false)
const registered = ref(false)

const form = reactive({
  realName: '',
  phone: '',
  username: '',
  password: '',
  confirmPassword: '',
  agreement: false,
  plan: ''
})

onMounted(() => {
  if (authStore.isLoggedIn) {
    router.replace('/app/dashboard')
  }
  // Get plan from query params
  if (route.query.plan) {
    form.plan = route.query.plan
  }
})

// Password strength
const strengthPercent = ref(0)
const strengthColor = ref('#F56C6C')
const strengthLabel = ref('')

function calcStrength(pwd) {
  if (!pwd) {
    strengthPercent.value = 0
    strengthLabel.value = ''
    return
  }
  let score = 0
  if (pwd.length >= 6) score += 15
  if (pwd.length >= 10) score += 10
  if (/[a-z]/.test(pwd) && /[A-Z]/.test(pwd)) score += 20
  else if (/[a-zA-Z]/.test(pwd)) score += 10
  if (/\d/.test(pwd)) score += 15
  if (/[^a-zA-Z0-9]/.test(pwd)) score += 20

  if (pwd.length >= 8 && /[a-zA-Z]/.test(pwd) && /\d/.test(pwd) && /[^a-zA-Z0-9]/.test(pwd)) {
    strengthPercent.value = 100
    strengthColor.value = '#67C23A'
    strengthLabel.value = '强'
  } else if (/[a-zA-Z]/.test(pwd) && /\d/.test(pwd)) {
    strengthPercent.value = 60
    strengthColor.value = '#E6A23C'
    strengthLabel.value = '中'
  } else {
    strengthPercent.value = 30
    strengthColor.value = '#F56C6C'
    strengthLabel.value = '弱'
  }
}

function onPasswordInput() {
  calcStrength(form.password)
}

// Phone validation
let phoneTimer = null
function onPhoneInput() {
  if (phoneTimer) clearTimeout(phoneTimer)
  const phone = form.phone
  if (/^1[3-9]\d{9}$/.test(phone)) {
    phoneTimer = setTimeout(async () => {
      try {
        const res = await checkPhone(phone)
        if (res.data?.exists) {
          formRef.value?.validateField('phone')
        }
      } catch { /* ignore */ }
    }, 300)
  }
}

// Username validation on blur
async function onUsernameBlur() {
  const username = form.username
  if (username.length >= 2 && username.length <= 20) {
    try {
      const res = await checkUsername(username)
      if (res.data?.exists) {
        formRef.value?.validateField('username')
      }
    } catch { /* ignore */ }
  }
}

// Form rules
const validatePhone = (_rule, value, callback) => {
  if (!value) callback(new Error('请输入手机号'))
  else if (!/^1[3-9]\d{9}$/.test(value)) callback(new Error('请输入正确的手机号'))
  else callback()
}

const validateUsername = async (_rule, value, callback) => {
  if (!value) callback(new Error('请输入用户名'))
  else if (value.length < 2 || value.length > 20) callback(new Error('用户名长度 2-20 个字符'))
  else if (!/^[一-龥a-zA-Z0-9_]+$/.test(value)) callback(new Error('用户名只能包含中英文、数字和下划线'))
  else callback()
}

const validatePassword = (_rule, value, callback) => {
  if (!value) callback(new Error('请输入密码'))
  else if (value.length < 6) callback(new Error('密码长度不能少于 6 位'))
  else if (!/[a-zA-Z]/.test(value)) callback(new Error('密码必须包含字母'))
  else if (!/\d/.test(value)) callback(new Error('密码必须包含数字'))
  else callback()
}

const validateConfirm = (_rule, value, callback) => {
  if (!value) callback(new Error('请确认密码'))
  else if (value !== form.password) callback(new Error('两次密码不一致'))
  else callback()
}

const rules = {
  realName: [
    { required: true, message: '请输入姓名', trigger: 'blur' },
    { min: 2, max: 20, message: '姓名长度 2-20 个字符', trigger: 'blur' }
  ],
  phone: [
    { required: true, validator: validatePhone, trigger: 'blur' }
  ],
  username: [
    { required: true, validator: validateUsername, trigger: 'blur' }
  ],
  password: [
    { required: true, validator: validatePassword, trigger: 'blur' }
  ],
  confirmPassword: [
    { required: true, validator: validateConfirm, trigger: 'blur' }
  ],
  agreement: [
    { required: true, message: '请阅读并同意用户协议', trigger: 'change' }
  ]
}

async function handleRegister() {
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid) return

  loading.value = true
  try {
    const res = await registerApi({
      realName: form.realName,
      phone: form.phone,
      username: form.username,
      password: form.password,
      plan: form.plan || undefined
    })
    const { token } = res.data
    authStore.token = token
    localStorage.setItem('token', token)
    registered.value = true
    setTimeout(() => {
      router.push('/app/dashboard')
    }, 1500)
  } catch {
    // error handled by interceptor
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
.register-page {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 100vh;
  background: #FAFBFC;
  padding: 24px;
}

.register-card {
  width: 420px;
  padding: 48px 40px 32px;
  background: #fff;
  border-radius: 16px;
  box-shadow: 0 1px 3px rgba(0,0,0,0.04), 0 4px 16px rgba(0,0,0,0.04);
}

.register-brand {
  text-align: center;
  margin-bottom: 36px;
}

.brand-icon {
  display: inline-flex;
  margin-bottom: 16px;
}

.brand-title {
  font-size: 24px;
  font-weight: 700;
  color: #1E293B;
  margin: 0 0 8px;
}

.brand-desc {
  font-size: 14px;
  color: #94A3B8;
  margin: 0;
}

.register-form :deep(.el-form-item) {
  margin-bottom: 20px;
}

.register-form :deep(.el-input__wrapper) {
  background: transparent !important;
  box-shadow: none !important;
  border: 1px solid #E2E8F0;
  border-radius: 10px;
  padding: 4px 12px;
  transition: border-color 0.2s, box-shadow 0.2s;
}

.register-form :deep(.el-input__wrapper:hover) {
  border-color: #A5B4FC;
}

.register-form :deep(.el-input__wrapper.is-focus) {
  border-color: #6366F1;
  box-shadow: 0 0 0 3px rgba(99, 102, 241, 0.1);
}

.register-form :deep(.el-input__inner) {
  height: 44px;
  background: transparent;
}

.register-form :deep(.el-input__inner:-webkit-autofill) {
  -webkit-box-shadow: 0 0 0 1000px #fff inset !important;
  -webkit-text-fill-color: #1E293B !important;
}

.register-btn {
  width: 100%;
  height: 44px;
  font-size: 15px;
  font-weight: 600;
  border-radius: 10px;
  margin-top: 4px;
}

.password-strength {
  display: flex;
  align-items: center;
  gap: 10px;
  margin: -12px 0 20px;
}

.password-strength .el-progress {
  flex: 1;
}

.strength-label {
  font-size: 12px;
  min-width: 20px;
  text-align: right;
}

.register-footer {
  text-align: center;
  margin-top: 24px;
  font-size: 14px;
  color: #94A3B8;
}

.register-footer a {
  color: #6366F1;
  text-decoration: none;
  font-weight: 500;
}

.register-success {
  text-align: center;
  padding: 40px 0;
}

.success-icon {
  font-size: 48px;
  margin-bottom: 16px;
}

.register-success h3 {
  font-size: 20px;
  font-weight: 600;
  color: #1E293B;
  margin: 0 0 8px;
}

.register-success p {
  color: #94A3B8;
  margin: 0;
}

.register-form :deep(.el-checkbox) {
  font-size: 13px;
  color: #64748B;
}
</style>