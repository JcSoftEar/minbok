<template>
  <div class="oss-config">
    <el-card class="config-card">
      <template #header>
        <div class="card-header">
          <span>对象存储配置</span>
        </div>
      </template>

      <el-form :model="form" label-width="160px" class="config-form" v-loading="loading">
        <el-form-item label="存储类型">
          <el-radio-group v-model="form.oss_type">
            <el-radio value="minio">MinIO</el-radio>
            <el-radio value="aliyun">阿里云 OSS</el-radio>
          </el-radio-group>
        </el-form-item>

        <el-divider content-position="left">连接信息</el-divider>

        <el-form-item label="Endpoint">
          <el-input
            v-model="form.oss_endpoint"
            :placeholder="form.oss_type === 'minio' ? '如: 192.168.1.100:9000' : '如: oss-cn-hangzhou.aliyuncs.com'"
          />
          <template #help>
            <span style="color: #999; font-size: 12px; margin-left: 8px;">
              {{ form.oss_type === 'minio' ? 'MinIO 服务地址，不含 http:// 前缀' : '阿里云 OSS 地域节点' }}
            </span>
          </template>
        </el-form-item>

        <el-form-item label="Bucket">
          <el-input v-model="form.oss_bucket" placeholder="存储桶名称" />
        </el-form-item>

        <el-form-item label="AccessKey ID">
          <el-input v-model="form.oss_access_key_id" placeholder="访问密钥 ID" />
        </el-form-item>

        <el-form-item label="AccessKey Secret">
          <el-input
            v-model="form.oss_access_key_secret"
            type="password"
            show-password
            placeholder="访问密钥 Secret"
          />
        </el-form-item>

        <el-form-item label="Region" v-if="form.oss_type === 'aliyun'">
          <el-input v-model="form.oss_region" placeholder="如: cn-hangzhou" />
        </el-form-item>

        <el-form-item label="外网访问域名" v-if="form.oss_type === 'minio'" >
          <el-input v-model="form.oss_public_url" placeholder="如: https://minio.example.com（用于生成公开访问链接）" />
        </el-form-item>

        <el-form-item>
          <el-button type="primary" :loading="saving" @click="handleSave">保存配置</el-button>
          <el-button :loading="testing" @click="handleTest">测试连接</el-button>
        </el-form-item>
      </el-form>
    </el-card>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { getOssConfig, saveOssConfig, testOssConnection } from '../../../api/config'

const loading = ref(false)
const saving = ref(false)
const testing = ref(false)

const form = reactive({
  oss_type: 'minio',
  oss_endpoint: '',
  oss_bucket: '',
  oss_access_key_id: '',
  oss_access_key_secret: '',
  oss_region: '',
  oss_public_url: ''
})

onMounted(() => {
  loadConfig()
})

async function loadConfig() {
  loading.value = true
  try {
    const res = await getOssConfig()
    if (res.data) {
      Object.keys(form).forEach(key => {
        if (res.data[key] !== undefined && res.data[key] !== null) {
          form[key] = res.data[key]
        }
      })
    }
  } catch {
    // use defaults
  } finally {
    loading.value = false
  }
}

async function handleSave() {
  saving.value = true
  try {
    await saveOssConfig({ ...form })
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
    const res = await testOssConnection()
    ElMessage.success(res.message || '连接测试成功')
  } catch (err) {
    ElMessage.error(err.message || '连接测试失败，请检查配置')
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
  max-width: 700px;
}
</style>