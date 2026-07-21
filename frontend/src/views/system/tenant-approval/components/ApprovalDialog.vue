<template>
  <el-dialog
    :model-value="visible"
    title="租户审批"
    width="560px"
    @update:model-value="$emit('update:visible', $event)"
  >
    <!-- Tenant info -->
    <el-descriptions :column="2" border>
      <el-descriptions-item label="商户名称" :span="2">
        {{ tenant.tenantName }}
      </el-descriptions-item>
      <el-descriptions-item label="联系人">{{ tenant.contactName }}</el-descriptions-item>
      <el-descriptions-item label="联系电话">{{ tenant.contactPhone }}</el-descriptions-item>
      <el-descriptions-item label="注册时间" :span="2">
        {{ formatTime(tenant.registeredAt) }}
      </el-descriptions-item>
    </el-descriptions>

    <!-- Approval form -->
    <el-form ref="formRef" :model="form" :rules="rules" class="approval-form">
      <el-form-item label="审核结果" prop="action">
        <el-radio-group v-model="form.action">
          <el-radio :value="1">通过</el-radio>
          <el-radio :value="2">驳回</el-radio>
        </el-radio-group>
      </el-form-item>

      <!-- Approve: optional note -->
      <el-form-item v-if="form.action === 1" label="审批备注" prop="reason">
        <el-input
          v-model="form.reason"
          type="textarea"
          :rows="3"
          maxlength="200"
          show-word-limit
          placeholder="选填，最多200字"
        />
      </el-form-item>

      <!-- Reject: required reason -->
      <el-form-item v-if="form.action === 2" label="驳回原因" prop="reason">
        <el-input
          v-model="form.reason"
          type="textarea"
          :rows="4"
          maxlength="500"
          show-word-limit
          placeholder="请填写驳回的具体原因（必填，最多500字）"
        />
      </el-form-item>
    </el-form>

    <template #footer>
      <el-button @click="$emit('update:visible', false)">取消</el-button>
      <el-button
        type="primary"
        :loading="submitting"
        @click="handleSubmit"
      >
        {{ form.action === 1 ? '确认提交' : '确认驳回' }}
      </el-button>
    </template>
  </el-dialog>
</template>

<script setup>
import { ref, reactive, computed } from 'vue'

const props = defineProps({
  visible: Boolean,
  tenant: { type: Object, required: true }
})

const emit = defineEmits(['update:visible', 'confirm'])

const formRef = ref(null)
const submitting = ref(false)

const form = reactive({
  action: 1,
  reason: ''
})

const rules = computed(() => ({
  action: [{ required: true, message: '请选择审核结果', trigger: 'change' }],
  reason: form.action === 2
    ? [{ required: true, message: '驳回时请填写驳回原因', trigger: 'blur' }]
    : [{ max: 200, message: '备注不能超过200字', trigger: 'blur' }]
}))

function formatTime(time) {
  if (!time) return ''
  return new Date(time).toLocaleString('zh-CN', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit'
  })
}

async function handleSubmit() {
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid) return

  submitting.value = true
  try {
    emit('confirm', {
      action: form.action,
      reason: form.reason || ''
    })
  } finally {
    submitting.value = false
  }
}
</script>

<style scoped>
.approval-form {
  margin-top: 20px;
}
</style>