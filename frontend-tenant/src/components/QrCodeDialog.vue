<template>
  <el-dialog v-model="visible" title="预约二维码" width="380px" :close-on-click-modal="true" @open="handleOpen">
    <div class="qr-content">
      <div class="qr-info">
        <p class="qr-tip">客户扫码即可直接预约，无需登录</p>
      </div>
      <div class="qr-canvas-wrap">
        <canvas ref="canvasRef" class="qr-canvas" />
        <div v-if="!qrReady" class="qr-loading">{{ loadingText }}</div>
      </div>
      <div v-if="qrReady" class="qr-url-row">
        <el-input :model-value="url" readonly size="small" />
        <el-button size="small" @click="copyUrl">复制</el-button>
      </div>
      <p class="qr-tenant-name">{{ tenantName }}</p>
      <p v-if="!bookingDomain && !defaultBookingDomain" class="qr-hint">
        未配置预约端域名，当前使用商户后台域名作为默认。
        <a href="javascript:void(0)" @click="$router.push('/app/tenant/settings')">去配置</a>
      </p>
    </div>
    <template #footer>
      <el-button @click="visible = false">关闭</el-button>
      <el-button type="primary" :disabled="!qrReady" @click="downloadQrCode">下载二维码</el-button>
    </template>
  </el-dialog>
</template>

<script setup>
import { ref, watch, computed } from 'vue'
import { ElMessage } from 'element-plus'
import QRCode from 'qrcode'
import { getTenantSettings } from '../api/tenant-settings'

const props = defineProps({
  modelValue: { type: Boolean, default: false },
  tenantId: { type: [String, Number], default: '' },
  tenantName: { type: String, default: '' }
})

const emit = defineEmits(['update:modelValue'])

const visible = ref(props.modelValue)
const canvasRef = ref(null)
const qrReady = ref(false)
const loadingText = ref('生成中...')
const bookingDomain = ref('')
const defaultBookingDomain = ref('')

const url = computed(() => {
  if (!props.tenantId) return ''
  // 优先级：租户配置 > 平台默认 > 商户后台域名（配置值已包含 http:// 或 https:// 前缀）
  const origin = bookingDomain.value || defaultBookingDomain.value || window.location.origin
  return `${origin}/book/${props.tenantId}`
})

watch(() => props.modelValue, (val) => {
  visible.value = val
})

watch(visible, (val) => {
  emit('update:modelValue', val)
})

async function handleOpen() {
  qrReady.value = false
  loadingText.value = '加载配置...'
  await loadBookingDomain()
  await generateQrCode()
}

async function loadBookingDomain() {
  try {
    const res = await getTenantSettings()
    bookingDomain.value = res.data?.bookingDomain || ''
    defaultBookingDomain.value = res.data?.defaultBookingDomain || ''
  } catch {
    // 获取配置失败，使用默认域名
    bookingDomain.value = ''
    defaultBookingDomain.value = ''
  }
}

async function generateQrCode() {
  if (!canvasRef.value || !url.value) return
  loadingText.value = '生成中...'
  try {
    await QRCode.toCanvas(canvasRef.value, url.value, {
      width: 240,
      margin: 2,
      color: {
        dark: '#1E293B',
        light: '#FFFFFF'
      }
    })
    qrReady.value = true
  } catch (err) {
    ElMessage.error('二维码生成失败')
  }
}

function downloadQrCode() {
  if (!canvasRef.value) return
  const link = document.createElement('a')
  link.download = `预约二维码-${props.tenantName || 'minbok'}.png`
  link.href = canvasRef.value.toDataURL('image/png')
  link.click()
  ElMessage.success('已下载')
}

function copyUrl() {
  navigator.clipboard.writeText(url.value)
    .then(() => ElMessage.success('链接已复制'))
    .catch(() => ElMessage.error('复制失败'))
}
</script>

<style scoped>
.qr-content {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 16px;
}

.qr-info { text-align: center; }
.qr-tip {
  font-size: 13px;
  color: #64748B;
  margin: 0;
}

.qr-canvas-wrap {
  position: relative;
  display: flex;
  align-items: center;
  justify-content: center;
  width: 240px;
  height: 240px;
}
.qr-canvas { border-radius: 8px; }
.qr-loading {
  position: absolute;
  display: flex;
  align-items: center;
  justify-content: center;
  color: #94A3B8;
  font-size: 13px;
}

.qr-url-row {
  display: flex;
  gap: 8px;
  width: 100%;
}

.qr-tenant-name {
  font-size: 14px;
  font-weight: 600;
  color: #1E293B;
  margin: 0;
}

.qr-hint {
  font-size: 12px;
  color: #94A3B8;
  margin: 0;
  text-align: center;
}
.qr-hint a {
  color: #6366F1;
}
</style>
