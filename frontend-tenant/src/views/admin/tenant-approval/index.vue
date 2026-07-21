<template>
  <div class="tenant-approval">
    <el-row :gutter="16" class="stats-row">
      <el-col :span="8">
        <el-card shadow="hover" class="stat-card pending-card">
          <div class="stat-item">
            <span class="stat-label">待审批</span>
            <span class="stat-value pending">{{ counts.pending }}</span>
          </div>
        </el-card>
      </el-col>
      <el-col :span="8">
        <el-card shadow="hover" class="stat-card approved-card">
          <div class="stat-item">
            <span class="stat-label">已通过</span>
            <span class="stat-value approved">{{ counts.approved }}</span>
          </div>
        </el-card>
      </el-col>
      <el-col :span="8">
        <el-card shadow="hover" class="stat-card rejected-card">
          <div class="stat-item">
            <span class="stat-label">已驳回</span>
            <span class="stat-value rejected">{{ counts.rejected }}</span>
          </div>
        </el-card>
      </el-col>
    </el-row>

    <el-card class="search-card">
      <el-form :inline="true" :model="query">
        <el-form-item label="状态">
          <el-select v-model="query.status" placeholder="全部状态" clearable style="width: 140px" @change="handleSearch">
            <el-option label="待审" :value="0" />
            <el-option label="已通过" :value="1" />
            <el-option label="已驳回" :value="-1" />
          </el-select>
        </el-form-item>
        <el-form-item label="关键词">
          <el-input v-model="query.keyword" placeholder="商户名称/联系人" clearable @keyup.enter="handleSearch" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleSearch">搜索</el-button>
          <el-button @click="handleReset">重置</el-button>
        </el-form-item>
      </el-form>
    </el-card>

    <el-card class="table-card">
      <el-table :data="tableData" v-loading="loading" stripe>
        <el-table-column prop="id" label="序号" width="80" />
        <el-table-column prop="tenantName" label="商户名称" min-width="150" />
        <el-table-column prop="contactName" label="联系人" width="120" />
        <el-table-column prop="contactPhone" label="联系电话" width="140" />
        <el-table-column label="注册时间" width="180">
          <template #default="{ row }">
            {{ formatTime(row.registeredAt) }}
          </template>
        </el-table-column>
        <el-table-column prop="statusText" label="状态" width="100">
          <template #default="{ row }">
            <el-tag :type="statusTagType(row.status)">{{ row.statusText }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="200" fixed="right">
          <template #default="{ row }">
            <el-button
              v-if="row.status === 0"
              type="primary"
              size="small"
              @click="openApproval(row)"
            >
              审批
            </el-button>
            <el-button size="small" @click="openHistory(row)">
              查看详情
            </el-button>
          </template>
        </el-table-column>
      </el-table>

      <div class="pagination-wrap">
        <el-pagination
          v-model:current-page="page"
          v-model:page-size="pageSize"
          :total="total"
          layout="total, prev, pager, next"
          @current-change="loadData"
        />
      </div>
    </el-card>

    <ApprovalDialog
      v-if="approvalVisible"
      v-model:visible="approvalVisible"
      :tenant="selectedTenant"
      @confirm="handleApprove"
    />

    <el-drawer v-model="historyVisible" title="审批历史" size="480px">
      <template v-if="selectedTenant">
        <el-descriptions :column="1" border>
          <el-descriptions-item label="商户名称">{{ selectedTenant.tenantName }}</el-descriptions-item>
          <el-descriptions-item label="当前状态">
            <el-tag :type="statusTagType(selectedTenant.status)">{{ selectedTenant.statusText }}</el-tag>
          </el-descriptions-item>
        </el-descriptions>

        <el-timeline class="history-timeline">
          <el-timeline-item
            v-for="record in historyRecords"
            :key="record.id"
            :timestamp="formatTime(record.createdAt)"
            :type="record.action === 1 ? 'success' : 'danger'"
          >
            <p>{{ record.actionText }} — {{ record.operatorName }}</p>
            <p v-if="record.reason" class="history-reason">{{ record.reason }}</p>
          </el-timeline-item>
          <el-timeline-item v-if="historyRecords.length === 0" timestamp="暂无记录">
            <p>暂无审批历史</p>
          </el-timeline-item>
        </el-timeline>
      </template>
    </el-drawer>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import {
  getTenantApprovalList,
  approveTenant,
  getTenantApprovalHistory,
  getTenantApprovalCounts
} from '../../../api/tenant-approval'
import ApprovalDialog from './ApprovalDialog.vue'

const loading = ref(false)
const tableData = ref([])
const total = ref(0)
const page = ref(1)
const pageSize = ref(20)
const counts = reactive({ pending: 0, approved: 0, rejected: 0 })
const approvalVisible = ref(false)
const historyVisible = ref(false)
const selectedTenant = ref(null)
const historyRecords = ref([])

const query = reactive({
  status: undefined,
  keyword: ''
})

onMounted(() => {
  loadData()
  loadCounts()
})

function statusTagType(status) {
  if (status === 1) return 'success'
  if (status === -1) return 'danger'
  if (status === 2) return 'info'
  return 'warning'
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

async function loadData() {
  loading.value = true
  try {
    const params = {
      page: page.value,
      pageSize: pageSize.value,
      ...(query.status !== undefined && query.status !== null && { status: query.status }),
      ...(query.keyword && { keyword: query.keyword })
    }
    const res = await getTenantApprovalList(params)
    tableData.value = res.data || []
    total.value = res.total || 0
  } catch {
    tableData.value = []
  } finally {
    loading.value = false
  }
}

async function loadCounts() {
  try {
    const res = await getTenantApprovalCounts()
    if (res.data) {
      counts.pending = res.data.pending
      counts.approved = res.data.approved
      counts.rejected = res.data.rejected
    }
  } catch {
    // ignore
  }
}

function handleSearch() {
  page.value = 1
  loadData()
}

function handleReset() {
  query.status = undefined
  query.keyword = ''
  page.value = 1
  loadData()
}

function openApproval(row) {
  selectedTenant.value = row
  approvalVisible.value = true
}

async function openHistory(row) {
  selectedTenant.value = row
  historyVisible.value = true
  try {
    const res = await getTenantApprovalHistory(row.id)
    historyRecords.value = res.data?.approvalRecords || []
  } catch {
    historyRecords.value = []
  }
}

async function handleApprove({ action, reason }) {
  try {
    await approveTenant(selectedTenant.value.id, { action, reason })
    ElMessage.success('操作成功')
    approvalVisible.value = false
    loadData()
    loadCounts()
  } catch {
    // error handled by interceptor
  }
}
</script>

<style scoped>
.tenant-approval {
  padding: 0;
}

.stats-row {
  margin-bottom: 16px;
}

.stat-card {
  border-radius: 8px;
}

.stat-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 4px 0;
}

.stat-label {
  font-size: 14px;
  color: #64748B;
}

.stat-value {
  font-size: 28px;
  font-weight: 700;
}

.stat-value.pending {
  color: #E6A23C;
}

.stat-value.approved {
  color: #67C23A;
}

.stat-value.rejected {
  color: #F56C6C;
}

.search-card,
.table-card {
  margin-bottom: 16px;
  border-radius: 8px;
}

.pagination-wrap {
  display: flex;
  justify-content: flex-end;
  margin-top: 16px;
}

.history-timeline {
  margin-top: 20px;
}

.history-reason {
  color: #909399;
  font-size: 13px;
  margin-top: 4px;
}
</style>