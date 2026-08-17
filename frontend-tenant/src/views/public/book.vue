<template>
  <div class="book-page">
    <!-- 加载中 -->
    <div v-if="loading" class="book-loading">
      <el-icon class="is-loading" :size="32"><Loading /></el-icon>
      <p>加载中...</p>
    </div>

    <!-- 错误提示 -->
    <div v-else-if="loadError" class="book-error">
      <el-result icon="warning" :title="loadError">
        <template #extra>
          <p style="color: #94A3B8; font-size: 13px">请联系商家确认</p>
        </template>
      </el-result>
    </div>

    <!-- 预约表单 -->
    <template v-else>
      <!-- 商家信息 -->
      <div class="merchant-header">
        <div class="merchant-icon">🏪</div>
        <div class="merchant-info">
          <h1>{{ tenantInfo?.tenantName }}</h1>
          <p v-if="tenantInfo?.contactPhone">📞 {{ tenantInfo.contactPhone }}</p>
        </div>
      </div>

      <div class="book-form-wrap">
        <!-- 门店选择 -->
        <div v-if="stores.length > 1" class="form-section">
          <div class="section-label">选择门店</div>
          <el-select v-model="form.storeId" placeholder="请选择门店" style="width: 100%" size="large">
            <el-option v-for="s in stores" :key="s.id" :label="s.storeName" :value="s.id" />
          </el-select>
          <div v-if="selectedStore" class="store-detail">
            <span v-if="selectedStore.address">📍 {{ selectedStore.address }}</span>
            <span v-if="selectedStore.businessHours">🕒 {{ selectedStore.businessHours }}</span>
          </div>
        </div>

        <!-- 服务项目选择 -->
        <div class="form-section">
          <div class="section-label">选择服务项目</div>
          <div v-if="serviceItems.length === 0" class="empty-service">暂无可预约的服务项目</div>
          <div v-else class="service-list">
            <div
              v-for="item in serviceItems"
              :key="item.id"
              :class="['service-card', { selected: selectedServiceIds.includes(item.id) }]"
              @click="toggleService(item)"
            >
              <div class="service-card-main">
                <div class="service-name">{{ item.name }}</div>
                <div v-if="item.categoryName" class="service-cat">{{ item.categoryName }}</div>
                <div class="service-meta">
                  <span class="service-duration">⏱ {{ item.duration }}分钟</span>
                </div>
              </div>
              <div class="service-card-right">
                <div class="service-price">¥{{ item.price }}</div>
                <div v-if="item.originalPrice && item.originalPrice > item.price" class="service-original">¥{{ item.originalPrice }}</div>
                <div :class="['service-check', { checked: selectedServiceIds.includes(item.id) }]">
                  <el-icon v-if="selectedServiceIds.includes(item.id)"><Check /></el-icon>
                  <el-icon v-else><Plus /></el-icon>
                </div>
              </div>
            </div>
          </div>
        </div>

        <!-- 预约日期和时间 -->
        <div class="form-section">
          <div class="section-label">预约日期</div>
          <el-date-picker
            v-model="form.appointmentDate"
            type="date"
            placeholder="选择日期"
            style="width: 100%"
            size="large"
            :disabled-date="disabledDate"
            value-format="YYYY-MM-DD"
          />
        </div>

        <div v-if="form.items.length > 0" class="form-section">
          <div class="section-label">服务时间</div>
          <div v-for="(item, idx) in form.items" :key="idx" class="time-item">
            <div class="time-item-name">{{ getServiceName(item.serviceItemId) }}</div>
            <el-time-select
              v-model="item.startTime"
              start="08:00"
              end="22:00"
              step="00:30"
              placeholder="选择时间"
              style="width: 160px"
              size="large"
            />
            <span v-if="item.startTime" class="time-preview">{{ item.startTime }} - {{ calcEndTime(item) }}</span>
          </div>
        </div>

        <!-- 客户信息 -->
        <div class="form-section">
          <div class="section-label">您的信息</div>
          <el-input v-model="form.customerName" placeholder="姓名" size="large" style="margin-bottom: 10px" />
          <el-input v-model="form.customerPhone" placeholder="手机号" size="large" maxlength="11" style="margin-bottom: 10px" />
          <div class="verify-code-row">
            <el-input v-model="form.verifyCode" placeholder="验证码" size="large" maxlength="6" style="flex: 1" />
            <el-button
              size="large"
              :disabled="codeCountdown > 0 || !form.customerPhone || form.customerPhone.length !== 11"
              @click="handleSendCode"
              :loading="sendingCode"
              style="margin-left: 10px; min-width: 120px"
            >
              {{ codeCountdown > 0 ? `${codeCountdown}s后重试` : '获取验证码' }}
            </el-button>
          </div>
        </div>

        <!-- 备注 -->
        <div class="form-section">
          <div class="section-label">备注（选填）</div>
          <el-input v-model="form.remark" type="textarea" :rows="2" placeholder="如有特殊要求请填写" />
        </div>

        <!-- 价格汇总 -->
        <div v-if="selectedServices.length > 0" class="price-summary">
          <div class="summary-row">
            <span>共 {{ selectedServices.length }} 项服务 · {{ totalDuration }}分钟</span>
            <span class="summary-price">¥{{ totalPrice }}</span>
          </div>
        </div>

        <!-- 提交按钮 -->
        <div class="submit-bar">
          <el-button
            type="primary"
            size="large"
            class="submit-btn"
            :loading="submitting"
            @click="handleSubmit"
          >
            提交预约
          </el-button>
        </div>
      </div>

      <!-- 成功弹窗 -->
      <el-dialog v-model="successVisible" title="预约提交成功" width="340px" :close-on-click-modal="false" :show-close="false">
        <div class="success-content">
          <div class="success-icon">✅</div>
          <p>预约已提交，请等待商家确认</p>
          <p v-if="tenantInfo?.contactPhone" class="success-tip">如有疑问，请联系商家：{{ tenantInfo.contactPhone }}</p>
        </div>
        <template #footer>
          <el-button type="primary" @click="handleReset">继续预约</el-button>
        </template>
      </el-dialog>
    </template>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import { Loading, Check, Plus } from '@element-plus/icons-vue'
import { getBookingInfo, createPublicReservation, sendBookingCode } from '../../api/public-booking'

const route = useRoute()
const tenantId = route.params.tenantId
// 立即保存 tenantId，确保后续 API 调用能正确携带
localStorage.setItem('mb_tenant_id', tenantId)

const loading = ref(true)
const loadError = ref('')
const submitting = ref(false)
const successVisible = ref(false)
const sendingCode = ref(false)
const codeCountdown = ref(0)
let countdownTimer = null

const tenantInfo = ref(null)
const stores = ref([])
const serviceItems = ref([])

const form = reactive({
  storeId: null,
  customerName: '',
  customerPhone: '',
  verifyCode: '',
  appointmentDate: '',
  remark: '',
  items: []
})

const selectedStore = computed(() => stores.value.find(s => s.id === form.storeId))
const selectedServiceIds = computed(() => form.items.map(i => i.serviceItemId))
const selectedServices = computed(() => serviceItems.value.filter(s => selectedServiceIds.value.includes(s.id)))
const totalPrice = computed(() => selectedServices.value.reduce((sum, s) => sum + Number(s.price), 0))
const totalDuration = computed(() => selectedServices.value.reduce((sum, s) => sum + s.duration, 0))

function disabledDate(date) {
  return date.getTime() < Date.now() - 86400000
}

function toggleService(service) {
  const idx = form.items.findIndex(i => i.serviceItemId === service.id)
  if (idx >= 0) {
    form.items.splice(idx, 1)
  } else {
    form.items.push({
      serviceItemId: service.id,
      staffId: null,
      startTime: ''
    })
  }
}

function handleSendCode() {
  if (!/^1\d{10}$/.test(form.customerPhone)) {
    ElMessage.warning('请先填写正确的手机号')
    return
  }
  sendingCode.value = true
  sendBookingCode(tenantId, { phone: form.customerPhone })
    .then(() => {
      ElMessage.success('验证码已发送')
      codeCountdown.value = 60
      countdownTimer = setInterval(() => {
        codeCountdown.value--
        if (codeCountdown.value <= 0) {
          clearInterval(countdownTimer)
          countdownTimer = null
        }
      }, 1000)
    })
    .catch((err) => {
      ElMessage.error(err.message || '发送失败')
    })
    .finally(() => {
      sendingCode.value = false
    })
}

function getServiceName(id) {
  return serviceItems.value.find(s => s.id === id)?.name || ''
}

function calcEndTime(item) {
  const svc = serviceItems.value.find(s => s.id === item.serviceItemId)
  if (!svc || !item.startTime) return ''
  const [h, m] = item.startTime.split(':').map(Number)
  const total = h * 60 + m + svc.duration
  const eh = Math.floor(total / 60)
  const em = total % 60
  return `${String(eh).padStart(2, '0')}:${String(em).padStart(2, '0')}`
}

function handleSubmit() {
  if (!form.storeId && stores.value.length > 0) {
    ElMessage.warning('请选择门店')
    return
  }
  if (form.items.length === 0) {
    ElMessage.warning('请至少选择一个服务项目')
    return
  }
  if (!form.appointmentDate) {
    ElMessage.warning('请选择预约日期')
    return
  }
  if (form.items.some(i => !i.startTime)) {
    ElMessage.warning('请选择服务时间')
    return
  }
  if (!form.customerName.trim()) {
    ElMessage.warning('请填写姓名')
    return
  }
  if (!/^1\d{10}$/.test(form.customerPhone)) {
    ElMessage.warning('请填写正确的手机号')
    return
  }
  if (!form.verifyCode || form.verifyCode.length < 4) {
    ElMessage.warning('请填写验证码')
    return
  }

  submitting.value = true
  createPublicReservation(tenantId, {
    storeId: form.storeId || stores.value[0]?.id,
    customerName: form.customerName.trim(),
    customerPhone: form.customerPhone.trim(),
    code: form.verifyCode.trim(),
    appointmentDate: form.appointmentDate,
    remark: form.remark,
    items: form.items
  })
    .then(() => {
      successVisible.value = true
    })
    .catch((err) => {
      ElMessage.error(err.message || '预约失败，请重试')
    })
    .finally(() => {
      submitting.value = false
    })
}

function handleReset() {
  successVisible.value = false
  form.customerName = ''
  form.customerPhone = ''
  form.verifyCode = ''
  form.remark = ''
  form.appointmentDate = ''
  form.items = []
}

onMounted(() => {
  getBookingInfo(tenantId)
    .then((res) => {
      const data = res.data
      tenantInfo.value = data.tenant
      stores.value = data.stores || []
      serviceItems.value = data.serviceItems || []
      if (stores.value.length === 1) {
        form.storeId = stores.value[0].id
      }
    })
    .catch((err) => {
      loadError.value = err.message || '加载失败'
    })
    .finally(() => {
      loading.value = false
    })
})
</script>

<style scoped>
.book-page {
  min-height: 100vh;
  background: #F8FAFC;
  max-width: 500px;
  margin: 0 auto;
}

.book-loading, .book-error {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  min-height: 100vh;
  color: #64748B;
  gap: 12px;
}

.verify-code-row {
  display: flex;
  align-items: center;
}

.merchant-header {
  background: linear-gradient(135deg, #6366F1, #818CF8);
  color: white;
  padding: 28px 20px 24px;
  display: flex;
  align-items: center;
  gap: 14px;
}
.merchant-icon { font-size: 36px; }
.merchant-info h1 { font-size: 20px; margin: 0 0 4px; font-weight: 700; }
.merchant-info p { font-size: 13px; margin: 0; opacity: 0.9; }

.book-form-wrap { padding: 16px; }

.form-section { margin-bottom: 20px; }
.section-label {
  font-size: 14px;
  font-weight: 600;
  color: #1E293B;
  margin-bottom: 10px;
}

.store-detail {
  margin-top: 8px;
  font-size: 12px;
  color: #64748B;
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.empty-service {
  text-align: center;
  padding: 24px;
  color: #94A3B8;
  font-size: 14px;
  background: white;
  border-radius: 12px;
}

.service-list { display: flex; flex-direction: column; gap: 10px; }
.service-card {
  display: flex;
  justify-content: space-between;
  align-items: center;
  background: white;
  border: 2px solid #E2E8F0;
  border-radius: 12px;
  padding: 14px;
  cursor: pointer;
  transition: all 0.2s;
}
.service-card:hover { border-color: #C7D2FE; }
.service-card.selected { border-color: #6366F1; background: #EDE9FE; }
.service-card-main { flex: 1; }
.service-name { font-size: 15px; font-weight: 600; color: #1E293B; margin-bottom: 2px; }
.service-cat { font-size: 12px; color: #94A3B8; margin-bottom: 4px; }
.service-meta { font-size: 12px; color: #64748B; }
.service-card-right { display: flex; flex-direction: column; align-items: flex-end; gap: 4px; }
.service-price { font-size: 18px; font-weight: 700; color: #EF4444; }
.service-original { font-size: 12px; color: #94A3B8; text-decoration: line-through; }
.service-check {
  width: 28px; height: 28px;
  border-radius: 50%;
  display: flex; align-items: center; justify-content: center;
  border: 2px solid #E2E8F0;
  color: #94A3B8;
  transition: all 0.2s;
}
.service-check.checked { background: #6366F1; border-color: #6366F1; color: white; }

.time-item {
  display: flex;
  align-items: center;
  gap: 10px;
  margin-bottom: 10px;
}
.time-item-name { flex: 1; font-size: 14px; color: #1E293B; font-weight: 500; }
.time-preview { font-size: 13px; color: #6366F1; white-space: nowrap; }

.price-summary {
  background: white;
  border-radius: 12px;
  padding: 14px 16px;
  margin-bottom: 16px;
}
.summary-row {
  display: flex;
  justify-content: space-between;
  align-items: center;
  font-size: 14px;
  color: #64748B;
}
.summary-price { font-size: 20px; font-weight: 700; color: #EF4444; }

.submit-bar { padding-bottom: 24px; }
.submit-btn { width: 100%; height: 48px; font-size: 16px; font-weight: 600; }

.success-content { text-align: center; padding: 12px 0; }
.success-icon { font-size: 48px; margin-bottom: 12px; }
.success-content p { margin: 0 0 8px; font-size: 15px; color: #1E293B; }
.success-tip { font-size: 13px !important; color: #94A3B8 !important; }
</style>
