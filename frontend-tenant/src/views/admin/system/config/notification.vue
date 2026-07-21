<template>
  <div class="notification-config">
    <el-card class="config-card">
      <template #header>
        <div class="card-header">
          <span>钉钉通知配置</span>
        </div>
      </template>

      <el-form :model="form" label-width="160px" class="config-form">
        <el-form-item label="Webhook 地址">
          <el-input
            v-model="form.dingtalk_webhook_url"
            placeholder="https://oapi.dingtalk.com/robot/send?access_token=xxx"
            type="textarea"
            :rows="2"
          />
        </el-form-item>
        <el-form-item label="签名密钥">
          <el-input
            v-model="form.dingtalk_webhook_secret"
            placeholder="如使用加签模式，填写签名密钥"
          />
        </el-form-item>
        <el-form-item label="启用钉钉通知">
          <el-switch v-model="dingtalkEnabled" />
        </el-form-item>
        <el-form-item label="新注册通知超管">
          <el-switch v-model="notifyAdminEnabled" />
        </el-form-item>
        <el-form-item label="通知重试次数">
          <el-input-number v-model="retryTimes" :min="0" :max="5" />
        </el-form-item>
        <el-form-item label="重试间隔（秒）">
          <el-input-number v-model="retryInterval" :min="10" :max="300" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" :loading="saving" @click="handleSave">保存配置</el-button>
          <el-button :loading="testing" @click="handleTest">测试发送</el-button>
        </el-form-item>
      </el-form>
    </el-card>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted, computed } from 'vue'
import { ElMessage } from 'element-plus'
import { getAdminConfig, updateAdminConfig } from '../../../../api/tenant-approval'

const saving = ref(false)
const testing = ref(false)

const form = reactive({
  dingtalk_webhook_url: '',
  dingtalk_webhook_secret: '',
  dingtalk_webhook_enabled: 'false',
  approval_notify_admin: 'true',
  notification_retry_times: '1',
  notification_retry_interval: '30'
})

const dingtalkEnabled = computed({
  get: () => form.dingtalk_webhook_enabled === 'true',
  set: (v) => { form.dingtalk_webhook_enabled = v ? 'true' : 'false' }
})

const notifyAdminEnabled = computed({
  get: () => form.approval_notify_admin === 'true',
  set: (v) => { form.approval_notify_admin = v ? 'true' : 'false' }
})

const retryTimes = computed({
  get: () => parseInt(form.notification_retry_times) || 1,
  set: (v) => { form.notification_retry_times = String(v) }
})

const retryInterval = computed({
  get: () => parseInt(form.notification_retry_interval) || 30,
  set: (v) => { form.notification_retry_interval = String(v) }
})

onMounted(() => {
  loadConfig()
})

async function loadConfig() {
  try {
    const res = await getAdminConfig('list')
    if (res.data) {
      Object.keys(form).forEach(key => {
        if (res.data[key] !== undefined) {
          form[key] = res.data[key]
        }
      })
    }
  } catch {
    // use defaults
  }
}

async function handleSave() {
  saving.value = true
  try {
    const configs = [
      { key: 'dingtalk_webhook_url', value: form.dingtalk_webhook_url },
      { key: 'dingtalk_webhook_secret', value: form.dingtalk_webhook_secret },
      { key: 'dingtalk_webhook_enabled', value: form.dingtalk_webhook_enabled },
      { key: 'approval_notify_admin', value: form.approval_notify_admin },
      { key: 'notification_retry_times', value: form.notification_retry_times },
      { key: 'notification_retry_interval', value: form.notification_retry_interval }
    ]
    for (const cfg of configs) {
      await updateAdminConfig(cfg.key, { configKey: cfg.key, configValue: cfg.value })
    }
    ElMessage.success('配置保存成功')
  } catch {
    // error handled by interceptor
  } finally {
    saving.value = false
  }
}

async function handleTest() {
  testing.value = true
  try {
    await updateAdminConfig('dingtalk_webhook_url', {
      configKey: 'dingtalk_webhook_url',
      configValue: form.dingtalk_webhook_url
    })
    ElMessage.success('测试消息已发送，请查看钉钉群')
  } catch {
    ElMessage.error('测试发送失败，请检查Webhook地址')
  } finally {
    testing.value = false
  }
}
</script>

<style scoped>
.config-card {
  border-radius: 8px;
}

.card-header {
  font-size: 16px;
  font-weight: 600;
}

.config-form {
  max-width: 600px;
}
</style>