<template>
  <el-drawer
    :model-value="visible"
    title="审批详情"
    size="500px"
    @update:model-value="$emit('update:visible', $event)"
  >
    <template v-if="loading">
      <div class="loading-wrap">
        <el-icon class="is-loading" :size="24">
          <i class="el-icon-loading"></i>
        </el-icon>
      </div>
    </template>

    <template v-else>
      <!-- Current status -->
      <el-descriptions :column="2" border class="tenant-info">
        <el-descriptions-item label="商户名称" :span="2">
          {{ detail.tenantName }}
        </el-descriptions-item>
        <el-descriptions-item label="当前状态" :span="2">
          <el-tag :type="statusTagType(detail.currentStatus)">
            {{ statusText(detail.currentStatus) }}
          </el-tag>
        </el-descriptions-item>
      </el-descriptions>

      <!-- Approval records -->
      <div class="section-title">审批记录</div>
      <el-timeline>
        <el-timeline-item
          v-for="record in detail.approvalRecords"
          :key="record.id"
          :timestamp="formatTime(record.createdAt)"
          :type="record.action === 1 ? 'success' : 'danger'"
          placement="top"
        >
          <div class="record-item">
            <div class="record-action">
              <el-tag :type="record.action === 1 ? 'success' : 'danger'" size="small">
                {{ record.actionText }}
              </el-tag>
              <span class="record-operator">{{ record.operatorName }}</span>
            </div>
            <div v-if="record.reason" class="record-reason">
              原因：{{ record.reason }}
            </div>
          </div>
        </el-timeline-item>
      </el-timeline>

      <div v-if="!detail.approvalRecords?.length" class="empty-text">
        暂无审批记录
      </div>
    </template>
  </el-drawer>
</template>

<script setup>
import { ref, watch } from 'vue'
import { getTenantApprovalHistory } from '../../../../api/tenant-approval'

const props = defineProps({
  visible: Boolean,
  tenant: { type: Object, required: true }
})

const emit = defineEmits(['update:visible'])

const loading = ref(false)
const detail = ref({
  tenantName: '',
  currentStatus: 0,
  approvalRecords: []
})

watch(() => props.visible, (val) => {
  if (val && props.tenant) {
    loadHistory()
  }
})

function statusTagType(status) {
  if (status === 1) return 'success'
  if (status === -1) return 'danger'
  if (status === 2) return 'info'
  return 'warning'
}

function statusText(status) {
  if (status === 1) return '已通过'
  if (status === -1) return '已驳回'
  if (status === 2) return '封禁'
  return '待审'
}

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

async function loadHistory() {
  loading.value = true
  try {
    const res = await getTenantApprovalHistory(props.tenant.id)
    detail.value = res.data || { tenantName: '', currentStatus: 0, approvalRecords: [] }
  } catch {
    detail.value = { tenantName: props.tenant.tenantName, currentStatus: 0, approvalRecords: [] }
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
.loading-wrap {
  text-align: center;
  padding: 40px;
}

.tenant-info {
  margin-bottom: 24px;
}

.section-title {
  font-size: 16px;
  font-weight: 600;
  color: #1E293B;
  margin-bottom: 16px;
  padding-bottom: 8px;
  border-bottom: 1px solid #E2E8F0;
}

.record-item {
  padding: 4px 0;
}

.record-action {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 4px;
}

.record-operator {
  font-size: 13px;
  color: #64748B;
}

.record-reason {
  font-size: 13px;
  color: #94A3B8;
  margin-top: 4px;
}

.empty-text {
  text-align: center;
  color: #94A3B8;
  padding: 32px;
  font-size: 14px;
}
</style>