<template>
  <div class="page-container">
    <div class="page-header">
      <span class="page-title">系统设置</span>
    </div>

    <el-form ref="formRef" :model="form" :rules="rules" label-width="120px" v-loading="loading">
      <el-form-item label="网站标题" prop="site_title">
        <el-input v-model="form.site_title" placeholder="网站标题" maxlength="100" show-word-limit />
      </el-form-item>

      <el-form-item label="网站关键词" prop="site_keywords">
        <el-input v-model="form.site_keywords" placeholder="关键词用逗号分隔" maxlength="200" show-word-limit />
      </el-form-item>

      <el-form-item label="备案信息" prop="site_icp">
        <el-input v-model="form.site_icp" placeholder="如: 京ICP备xxxxxxxx号" maxlength="100" show-word-limit />
      </el-form-item>

      <el-form-item label="版权信息" prop="site_copyright">
        <el-input v-model="form.site_copyright" placeholder="版权信息" maxlength="200" show-word-limit />
      </el-form-item>

      <el-divider content-position="left">客服联系方式</el-divider>
      <p style="color: #999; font-size: 12px; margin: -8px 0 16px;">租户套餐到期时，登录失败提示中将展示以下联系方式供商家续费</p>

      <el-form-item label="客服电话" prop="support_phone">
        <el-input v-model="form.support_phone" placeholder="如: 400-xxx-xxxx 或 138xxxxxxxx" maxlength="30" />
      </el-form-item>

      <el-form-item label="客服微信" prop="support_wechat">
        <el-input v-model="form.support_wechat" placeholder="客服微信号" maxlength="50" />
      </el-form-item>

      <el-divider content-position="left">预约端配置</el-divider>
      <p style="color: #999; font-size: 12px; margin: -8px 0 16px;">默认预约 H5 域名，租户未单独配置时将使用此域名生成扫码预约二维码</p>

      <el-form-item label="默认预约端域名" prop="default_booking_domain">
        <el-input v-model="form.default_booking_domain" placeholder="如：https://book.example.com（需含 http:// 或 https:// 前缀）" maxlength="255" />
      </el-form-item>

      <el-form-item>
        <el-button type="primary" :loading="saving" @click="handleSave">保存</el-button>
        <el-button @click="handleReset">重置</el-button>
      </el-form-item>
    </el-form>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { getConfig, updateConfig } from '../../../api/config'

const loading = ref(false)
const saving = ref(false)
const formRef = ref(null)

const form = reactive({
  site_title: '',
  site_keywords: '',
  site_icp: '',
  site_copyright: '',
  support_phone: '',
  support_wechat: '',
  default_booking_domain: ''
})

const rules = {
  site_title: [{ required: true, message: '请输入网站标题', trigger: 'blur' }]
}

const defaults = {
  site_title: 'MinBok',
  site_keywords: 'MinBok,MinBok,后台管理,RBAC',
  site_icp: '',
  site_copyright: 'Copyright © 2026 MinBok. All rights reserved.',
  support_phone: '',
  support_wechat: '',
  default_booking_domain: ''
}

onMounted(async () => {
  await fetchConfig()
})

async function fetchConfig() {
  loading.value = true
  try {
    const res = await getConfig()
    if (res.data) {
      form.site_title = res.data.site_title || defaults.site_title
      form.site_keywords = res.data.site_keywords || defaults.site_keywords
      form.site_icp = res.data.site_icp || defaults.site_icp
      form.site_copyright = res.data.site_copyright || defaults.site_copyright
      form.support_phone = res.data.support_phone || defaults.support_phone
      form.support_wechat = res.data.support_wechat || defaults.support_wechat
      form.default_booking_domain = res.data.default_booking_domain || defaults.default_booking_domain
    }
  } finally {
    loading.value = false
  }
}

async function handleSave() {
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid) return

  saving.value = true
  try {
    await updateConfig({
      site_title: form.site_title,
      site_keywords: form.site_keywords,
      site_icp: form.site_icp,
      site_copyright: form.site_copyright,
      support_phone: form.support_phone,
      support_wechat: form.support_wechat,
      default_booking_domain: form.default_booking_domain
    })
    ElMessage.success('保存成功')
  } finally {
    saving.value = false
  }
}

function handleReset() {
  form.site_title = defaults.site_title
  form.site_keywords = defaults.site_keywords
  form.site_icp = defaults.site_icp
  form.site_copyright = defaults.site_copyright
  form.support_phone = defaults.support_phone
  form.support_wechat = defaults.support_wechat
  form.default_booking_domain = defaults.default_booking_domain
}
</script>
