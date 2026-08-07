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
        <h2 class="brand-title">注册 敏约</h2>
        <p class="brand-desc">个体服务者的私域经营好帮手</p>
        <!-- Step indicator -->
        <div class="step-indicator">
          <div class="step" :class="{ active: step === 1, done: step === 2 }">
            <span class="step-num">{{ step > 1 ? '✓' : '1' }}</span>
            <span class="step-label">账号信息</span>
          </div>
          <div class="step-line" :class="{ active: step === 2 }"></div>
          <div class="step" :class="{ active: step === 2 }">
            <span class="step-num">2</span>
            <span class="step-label">门店信息</span>
          </div>
        </div>
      </div>

      <!-- Step 1: 账号信息 -->
      <el-form v-if="step === 1" ref="formRef" :model="form" :rules="rules" class="register-form" @submit.prevent="nextStep">
        <el-form-item prop="username">
          <el-input v-model="form.username" placeholder="用户名（用于登录）" size="large" maxlength="20" @blur="onUsernameBlur" />
        </el-form-item>
        <el-form-item prop="phone">
          <el-input v-model="form.phone" placeholder="手机号" size="large" maxlength="11" @input="onPhoneInput" />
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
        <el-form-item prop="realName">
          <el-input v-model="form.realName" placeholder="姓名" size="large" />
        </el-form-item>

        <!-- 套餐选择 -->
        <div class="plan-select" v-if="!selectedPlan">
          <label class="plan-label">选择套餐</label>
          <div class="plan-options">
            <div
              v-for="plan in availablePlans"
              :key="plan.id"
              class="plan-option"
              :class="{ active: form.plan === plan.id }"
              @click="selectPlan(plan.id)"
            >
              <div class="plan-name">{{ plan.name }}</div>
              <div class="plan-price">{{ plan.price }}</div>
              <div v-if="plan.trial" class="plan-trial">7天免费试用</div>
            </div>
          </div>
        </div>
        <div class="selected-plan" v-else>
          <div class="selected-plan-info">
            <span class="selected-plan-label">已选套餐</span>
            <span class="selected-plan-name">{{ selectedPlanName }}</span>
            <span class="selected-plan-price">{{ selectedPlanPrice }}</span>
            <el-button type="primary" link @click="clearPlan">更换</el-button>
          </div>
        </div>

        <el-form-item>
          <el-button type="primary" size="large" class="register-btn" native-type="submit">
            下一步
          </el-button>
        </el-form-item>
      </el-form>

      <!-- Step 2: 门店信息 -->
      <el-form v-if="step === 2" ref="formRef2" :model="form" :rules="rules2" class="register-form" @submit.prevent="handleRegister">
        <el-form-item prop="storeName">
          <el-input v-model="form.storeName" placeholder="门店名称 *" size="large" />
        </el-form-item>
        <div class="form-grid">
          <el-form-item prop="industryType">
            <el-select v-model="form.industryType" placeholder="行业类型 *" size="large" style="width:100%">
              <el-option v-for="item in industryOptions" :key="item.value" :label="item.label" :value="item.value" />
            </el-select>
          </el-form-item>
          <el-form-item prop="businessHours">
            <el-time-picker
              v-model="businessHoursRange"
              is-range
              range-separator="至"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
              format="HH:mm"
              value-format="HH:mm"
              size="large"
              style="width:100%"
              @change="onBusinessHoursChange"
            />
          </el-form-item>
        </div>
        <el-form-item prop="storeAddress">
          <el-input v-model="form.storeAddress" placeholder="门店地址（选填）" size="large" />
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
        <div class="skip-row">
          <el-button type="primary" link @click="handleRegisterSkipStore" :disabled="loading">
            稍后填写门店信息，直接注册
          </el-button>
        </div>
        <el-form-item>
          <el-button size="large" class="back-btn" @click="step = 1">
            返回上一步
          </el-button>
        </el-form-item>
      </el-form>

      <div class="register-footer">
        <span>已有账号？</span>
        <router-link to="/login">登录</router-link>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { register as registerApi, checkPhone, checkUsername } from '../../api/auth'
import { pricingPlans } from '../../config/pricing'

const router = useRouter()
const route = useRoute()
const formRef = ref(null)
const formRef2 = ref(null)
const loading = ref(false)
const step = ref(1)

const form = reactive({
  realName: '',
  phone: '',
  username: '',
  password: '',
  confirmPassword: '',
  agreement: false,
  plan: '',
  storeName: '',
  industryType: '',
  storeAddress: '',
  businessHours: '10:00-22:00'
})

const industryOptions = [
  { value: 1, label: '美容美发' },
  { value: 2, label: '教育培训' },
  { value: 3, label: '健身运动' },
  { value: 4, label: '医疗诊所' },
  { value: 5, label: '宠物服务' },
  { value: 6, label: '摄影写真' },
  { value: 7, label: '汽车服务' },
  { value: 8, label: '家政保洁' },
  { value: 99, label: '其他行业' }
]

const businessHoursRange = ref(['10:00', '22:00'])

function onBusinessHoursChange(val) {
  if (val && val.length === 2) {
    form.businessHours = `${val[0]}-${val[1]}`
  } else {
    form.businessHours = '10:00-22:00'
  }
}

onMounted(() => {
  if (route.query.plan) {
    form.plan = route.query.plan
    const plan = pricingPlans.find(p => p.id === route.query.plan)
    if (plan) {
      selectedPlan.value = plan.id
      selectedPlanName.value = plan.title
      selectedPlanPrice.value = plan.price === 0 ? '永久免费' : `¥${plan.price}/年`
    }
  }
})

// Password strength
const strengthPercent = ref(0)
const strengthColor = ref('#F56C6C')
const strengthLabel = ref('')

function calcStrength(pwd) {
  if (!pwd) { strengthPercent.value = 0; strengthLabel.value = ''; return }
  if (pwd.length >= 8 && /[a-zA-Z]/.test(pwd) && /\d/.test(pwd) && /[^a-zA-Z0-9]/.test(pwd)) {
    strengthPercent.value = 100; strengthColor.value = '#67C23A'; strengthLabel.value = '强'
  } else if (/[a-zA-Z]/.test(pwd) && /\d/.test(pwd)) {
    strengthPercent.value = 60; strengthColor.value = '#E6A23C'; strengthLabel.value = '中'
  } else {
    strengthPercent.value = 30; strengthColor.value = '#F56C6C'; strengthLabel.value = '弱'
  }
}
function onPasswordInput() { calcStrength(form.password) }

// Phone validation
let phoneTimer = null
function onPhoneInput() {
  if (phoneTimer) clearTimeout(phoneTimer)
  if (/^1[3-9]\d{9}$/.test(form.phone)) {
    phoneTimer = setTimeout(async () => {
      try { await checkPhone(form.phone) } catch {}
    }, 300)
  }
}
async function onUsernameBlur() {
  if (form.username.length >= 2 && form.username.length <= 20) {
    try { await checkUsername(form.username) } catch {}
  }
}

// Plan
const selectedPlan = ref('')
const selectedPlanName = ref('')
const selectedPlanPrice = ref('')
const availablePlans = pricingPlans.map(p => ({
  id: p.id, name: p.title,
  price: p.price === 0 ? '免费' : `¥${p.price}/年`,
  trial: p.trial
}))
function selectPlan(planId) {
  form.plan = planId
  const plan = pricingPlans.find(p => p.id === planId)
  if (plan) {
    selectedPlan.value = plan.id; selectedPlanName.value = plan.title
    selectedPlanPrice.value = plan.price === 0 ? '永久免费' : `¥${plan.price}/年`
  }
}
function clearPlan() { selectedPlan.value = ''; form.plan = '' }

// Validation
const validatePhone = (rule, value, callback) => {
  if (!value) callback(new Error('请输入手机号'))
  else if (!/^1[3-9]\d{9}$/.test(value)) callback(new Error('手机号格式不正确'))
  else callback()
}
const validateUsername = (rule, value, callback) => {
  if (!value) callback(new Error('请输入用户名'))
  else if (value.length < 2 || value.length > 20) callback(new Error('用户名长度 2-20 个字符'))
  else callback()
}
const validatePassword = (rule, value, callback) => {
  if (!value) callback(new Error('请输入密码'))
  else if (value.length < 6) callback(new Error('密码至少 6 位'))
  else callback()
}
const validateConfirm = (rule, value, callback) => {
  if (!value) callback(new Error('请确认密码'))
  else if (value !== form.password) callback(new Error('两次密码不一致'))
  else callback()
}

const rules = {
  realName: [{ required: true, message: '请输入姓名', trigger: 'blur' }],
  phone: [{ required: true, validator: validatePhone, trigger: 'blur' }],
  username: [{ required: true, validator: validateUsername, trigger: 'blur' }],
  password: [{ required: true, validator: validatePassword, trigger: 'blur' }],
  confirmPassword: [{ required: true, validator: validateConfirm, trigger: 'blur' }]
}

const rules2 = {
  storeName: [{ required: true, message: '请输入门店名称', trigger: 'blur' }],
  industryType: [{ required: true, message: '请选择行业类型', trigger: 'change' }],
  agreement: [{ required: true, message: '请阅读并同意用户协议', trigger: 'change' }]
}

// Step 1 → Step 2
async function nextStep() {
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid) return
  step.value = 2
}

// Register (skip store info)
async function handleRegisterSkipStore() {
  loading.value = true
  try {
    const res = await registerApi({
      realName: form.realName,
      phone: form.phone,
      username: form.username,
      password: form.password,
      plan: form.plan || undefined
    })
    router.push({
      path: '/register/success',
      query: { tenantName: res.data?.tenantName || '', contactName: form.realName, contactPhone: form.phone }
    })
  } catch (err) {
    // error handled by interceptor
  } finally {
    loading.value = false
  }
}

// Register (with store info)
async function handleRegister() {
  const valid = await formRef2.value.validate().catch(() => false)
  if (!valid) return
  loading.value = true
  try {
    const res = await registerApi({
      realName: form.realName,
      phone: form.phone,
      username: form.username,
      password: form.password,
      plan: form.plan || undefined,
      storeName: form.storeName,
      industryType: form.industryType,
      storeAddress: form.storeAddress || undefined,
      businessHours: form.businessHours || undefined
    })
    router.push({
      path: '/register/success',
      query: { tenantName: res.data?.tenantName || '', contactName: form.realName, contactPhone: form.phone }
    })
  } catch (err) {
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
  width: 520px;
  padding: 40px 48px 28px;
  background: #fff;
  border-radius: 16px;
  box-shadow: 0 1px 3px rgba(0,0,0,0.04), 0 4px 16px rgba(0,0,0,0.04);
}
.register-brand { text-align: center; margin-bottom: 28px; }
.brand-icon { margin-bottom: 16px; }
.brand-title { font-size: 22px; font-weight: 700; color: #1E293B; margin: 0 0 6px; }
.brand-desc { font-size: 13px; color: #94A3B8; margin: 0; }

/* Step indicator */
.step-indicator {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 0;
  margin-top: 20px;
}
.step {
  display: flex;
  align-items: center;
  gap: 6px;
}
.step-num {
  width: 24px; height: 24px; border-radius: 50%;
  display: flex; align-items: center; justify-content: center;
  font-size: 12px; font-weight: 600;
  background: #E2E8F0; color: #94A3B8;
  transition: all 0.3s;
}
.step.active .step-num { background: #6366F1; color: #fff; }
.step.done .step-num { background: #10B981; color: #fff; }
.step-label { font-size: 13px; color: #94A3B8; }
.step.active .step-label { color: #6366F1; font-weight: 600; }
.step-line { width: 40px; height: 2px; background: #E2E8F0; margin: 0 8px; transition: background 0.3s; }
.step-line.active { background: #6366F1; }

/* Form */
.form-grid { display: grid; grid-template-columns: 1fr 1fr; gap: 0 12px; }
.form-grid .el-form-item { margin-bottom: 18px; }
.register-form :deep(.el-form-item) { margin-bottom: 18px; }
.register-form :deep(.el-input__wrapper) { border-radius: 8px; }
.register-btn { width: 100%; height: 44px; font-size: 15px; font-weight: 600; border-radius: 8px; background: #6366F1; border-color: #6366F1; }
.register-btn:hover { background: #5558E6; border-color: #5558E6; }
.back-btn { width: 100%; height: 40px; border-radius: 8px; }
.skip-row { text-align: center; margin: -8px 0 12px; }

/* Password */
.password-strength { display: flex; align-items: center; gap: 8px; margin: -10px 0 14px; }
.password-strength :deep(.el-progress) { flex: 1; }
.strength-label { font-size: 12px; font-weight: 600; }

/* Plan */
.plan-select { margin: 4px 0 18px; }
.plan-label { font-size: 13px; font-weight: 600; color: #334155; margin-bottom: 8px; display: block; }
.plan-options { display: grid; grid-template-columns: repeat(3, 1fr); gap: 8px; }
.plan-option {
  padding: 10px 8px; border: 1.5px solid #E2E8F0; border-radius: 8px;
  text-align: center; cursor: pointer; transition: all 0.2s;
}
.plan-option:hover { border-color: #6366F1; }
.plan-option.active { border-color: #6366F1; background: #EEF2FF; }
.plan-name { font-size: 13px; font-weight: 600; color: #1E293B; }
.plan-price { font-size: 11px; color: #64748B; margin-top: 2px; }
.plan-trial { font-size: 10px; color: #6366F1; font-weight: 600; margin-top: 2px; }
.selected-plan { margin: 0 0 18px; padding: 10px 14px; background: #F0FDF4; border: 1px solid #BBF7D0; border-radius: 8px; }
.selected-plan-info { display: flex; align-items: center; gap: 8px; font-size: 13px; }
.selected-plan-label { color: #6B7280; }
.selected-plan-name { font-weight: 600; color: #1E293B; }
.selected-plan-price { color: #6366F1; font-weight: 600; }

/* Footer */
.register-footer { text-align: center; margin-top: 20px; font-size: 13px; color: #94A3B8; }
.register-footer a { color: #6366F1; text-decoration: none; font-weight: 600; }
</style>
