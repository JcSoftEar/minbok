<template>
  <div>
    <div class="search-form">
      <el-form :model="query" :inline="true">
        <el-form-item label="门店">
          <el-select v-model="query.storeId" placeholder="选择门店" clearable filterable style="width: 180px">
            <el-option v-for="s in storeList" :key="s.id" :label="s.storeName" :value="s.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="客户手机">
          <el-input v-model="query.customerPhone" placeholder="客户手机" clearable style="width: 140px" />
        </el-form-item>
        <el-form-item label="状态">
          <el-select v-model="query.status" placeholder="全部" clearable style="width: 120px">
            <el-option label="待确认" :value="0" />
            <el-option label="已确认" :value="1" />
            <el-option label="已上门" :value="2" />
            <el-option label="已完成" :value="3" />
            <el-option label="已取消" :value="4" />
          </el-select>
        </el-form-item>
        <el-form-item label="日期">
          <el-date-picker v-model="dateRange" type="daterange" range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期" style="width: 240px" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="search">查询</el-button>
          <el-button @click="resetSearch">重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <div class="page-container">
      <div class="table-actions">
        <el-button type="primary" @click="openCreate">新增预约</el-button>
      </div>

      <el-table :data="list" v-loading="loading" stripe style="width: 100%">
        <el-table-column prop="customerName" label="客户" width="100" />
        <el-table-column prop="customerPhone" label="客户手机" width="120" />
        <el-table-column prop="storeName" label="门店" width="120" />
        <el-table-column label="预约日期" width="110">
          <template #default="{ row }">{{ formatDate(row.appointmentDate) }}</template>
        </el-table-column>
        <el-table-column label="服务项目" min-width="160">
          <template #default="{ row }">
            <el-tag v-for="item in row.items" :key="item.id" size="small" style="margin-right: 4px; margin-bottom: 2px">
              {{ item.serviceItemName }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="总时长" width="80">
          <template #default="{ row }">{{ row.totalDuration }}分</template>
        </el-table-column>
        <el-table-column label="状态" width="80">
          <template #default="{ row }">
            <el-tag :type="statusTagType(row.status)" size="small">{{ statusLabel(row.status) }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="280" fixed="right">
          <template #default="{ row }">
            <el-button type="primary" link size="small" @click="openDetail(row)">详情</el-button>
            <el-button v-if="row.status === 0" type="success" link size="small" @click="openConfirm(row)">确认</el-button>
            <el-button v-if="row.status === 1" type="warning" link size="small" @click="handleArrive(row)">已上门</el-button>
            <el-button v-if="row.status === 2" type="primary" link size="small" @click="handleComplete(row)">完成</el-button>
            <el-button v-if="row.status < 3" type="danger" link size="small" @click="openCancel(row)">取消</el-button>
          </template>
        </el-table-column>
      </el-table>

      <el-pagination
        v-model:current-page="query.page"
        v-model:page-size="query.pageSize"
        :total="total"
        :page-sizes="[10, 20, 50]"
        layout="total, sizes, prev, pager, next, jumper"
        @change="fetchData"
        style="margin-top: 16px; justify-content: flex-end"
      />
    </div>

    <!-- Create/Edit Dialog -->
    <el-dialog v-model="createVisible" title="新增预约" width="650px" :close-on-click-modal="false">
      <el-form ref="createFormRef" :model="createForm" :rules="createRules" label-width="100px">
        <el-form-item label="门店" prop="storeId">
          <el-select v-model="createForm.storeId" placeholder="选择门店" filterable style="width: 100%">
            <el-option v-for="s in storeList" :key="s.id" :label="s.storeName" :value="s.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="客户">
          <el-row :gutter="8" style="width: 100%">
            <el-col :span="12">
              <el-input v-model="createForm.customerName" placeholder="客户姓名" />
            </el-col>
            <el-col :span="12">
              <el-input v-model="createForm.customerPhone" placeholder="客户手机号" />
            </el-col>
          </el-row>
        </el-form-item>
        <el-form-item label="预约日期" prop="appointmentDate">
          <el-date-picker v-model="createForm.appointmentDate" type="date" placeholder="选择日期" style="width: 100%" />
        </el-form-item>
        <el-form-item label="服务项目" prop="items">
          <div style="width: 100%">
            <div v-for="(item, idx) in createForm.items" :key="idx" style="display: flex; gap: 8px; margin-bottom: 8px; align-items: center">
              <el-select v-model="item.serviceItemId" placeholder="选择项目" filterable style="width: 200px" @change="val => onItemChange(idx, val)">
                <el-option v-for="si in serviceItemList" :key="si.id" :label="si.name" :value="si.id" />
              </el-select>
              <el-time-picker v-model="item.startTime" format="HH:mm" placeholder="开始时间" style="width: 130px" />
              <el-button type="danger" :icon="Delete" circle size="small" @click="removeItem(idx)" />
            </div>
            <el-button type="primary" link @click="addItem">+ 添加项目</el-button>
          </div>
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="createForm.remark" type="textarea" :rows="2" placeholder="备注" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="createVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitLoading" @click="handleCreate">确认创建</el-button>
      </template>
    </el-dialog>

    <!-- Confirm Dialog -->
    <el-dialog v-model="confirmVisible" title="确认预约" width="600px" :close-on-click-modal="false">
      <el-form ref="confirmFormRef" label-width="100px">
        <div v-for="item in confirmItems" :key="item.itemId" style="margin-bottom: 16px; padding: 12px; border: 1px solid #eee; border-radius: 8px">
          <div style="font-weight: 600; margin-bottom: 8px">{{ item.serviceItemName }}</div>
          <el-form-item label="员工">
            <el-select v-model="item.staffId" placeholder="选择员工" filterable style="width: 100%">
              <el-option v-for="s in staffList" :key="s.id" :label="s.name" :value="s.id" />
            </el-select>
          </el-form-item>
          <el-form-item label="开始时间">
            <el-time-picker v-model="item.startTime" format="HH:mm" placeholder="开始时间" style="width: 100%" />
          </el-form-item>
        </div>
      </el-form>
      <template #footer>
        <el-button @click="confirmVisible = false">取消</el-button>
        <el-button type="primary" :loading="confirmLoading" @click="handleConfirm">确认</el-button>
      </template>
    </el-dialog>

    <!-- Cancel Dialog -->
    <el-dialog v-model="cancelVisible" title="取消预约" width="400px" :close-on-click-modal="false">
      <el-form ref="cancelFormRef" :model="cancelForm" :rules="cancelRules" label-width="80px">
        <el-form-item label="取消原因" prop="reason">
          <el-input v-model="cancelForm.reason" type="textarea" :rows="3" placeholder="请填写取消原因" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="cancelVisible = false">返回</el-button>
        <el-button type="danger" :loading="cancelLoading" @click="handleCancel">确认取消</el-button>
      </template>
    </el-dialog>

    <!-- Detail Dialog -->
    <el-dialog v-model="detailVisible" title="预约详情" width="600px" :close-on-click-modal="false">
      <el-descriptions v-if="detailData" :column="2" border>
        <el-descriptions-item label="客户姓名" :span="1">{{ detailData.customerName }}</el-descriptions-item>
        <el-descriptions-item label="客户手机" :span="1">{{ detailData.customerPhone }}</el-descriptions-item>
        <el-descriptions-item label="门店" :span="1">{{ detailData.storeName }}</el-descriptions-item>
        <el-descriptions-item label="预约日期" :span="1">{{ formatDate(detailData.appointmentDate) }}</el-descriptions-item>
        <el-descriptions-item label="状态" :span="2">
          <el-tag :type="statusTagType(detailData.status)">{{ statusLabel(detailData.status) }}</el-tag>
        </el-descriptions-item>
        <el-descriptions-item label="总时长" :span="1">{{ detailData.totalDuration }} 分钟</el-descriptions-item>
        <el-descriptions-item label="备注" :span="2">{{ detailData.remark || '-' }}</el-descriptions-item>
        <el-descriptions-item v-if="detailData.cancelReason" label="取消原因" :span="2">{{ detailData.cancelReason }}</el-descriptions-item>
        <el-descriptions-item v-if="detailData.cancelBy" label="取消方" :span="2">{{ detailData.cancelBy === 'customer' ? '客户' : '商家' }}</el-descriptions-item>
      </el-descriptions>
      <el-divider />
      <div style="font-weight: 600; margin-bottom: 8px">服务项目</div>
      <el-table :data="detailData?.items || []" size="small">
        <el-table-column prop="serviceItemName" label="项目" />
        <el-table-column prop="staffName" label="员工" />
        <el-table-column prop="startTime" label="开始" width="80" />
        <el-table-column prop="endTime" label="结束" width="80" />
        <el-table-column prop="duration" label="时长" width="60">
          <template #default="{ row }">{{ row.duration }}分</template>
        </el-table-column>
      </el-table>
      <template #footer>
        <el-button @click="detailVisible = false">关闭</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import { getReservationList, createReservation, confirmReservation, markArrived, completeReservation, cancelReservation } from '../../../api/reservations'
import { getStoreList } from '../../../api/stores'
import { getServiceItemList } from '../../../api/service-items'
import { getAllStaff } from '../../../api/staff'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Delete } from '@element-plus/icons-vue'

const loading = ref(false)
const list = ref([])
const total = ref(0)
const storeList = ref([])
const serviceItemList = ref([])
const staffList = ref([])
const dateRange = ref(null)

const query = reactive({
  page: 1,
  pageSize: 10,
  storeId: null,
  customerPhone: '',
  status: null,
  dateFrom: null,
  dateTo: null
})

const statusLabels = { 0: '待确认', 1: '已确认', 2: '已上门', 3: '已完成', 4: '已取消' }
const statusTagTypes = { 0: 'info', 1: 'primary', 2: 'warning', 3: 'success', 4: 'danger' }
function statusLabel(s) { return statusLabels[s] || '未知' }
function statusTagType(s) { return statusTagTypes[s] || 'info' }

function formatDate(val) {
  if (!val) return ''
  const d = new Date(val)
  return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`
}

function formatTime(val) {
  if (!val) return ''
  const d = new Date(val)
  return `${String(d.getHours()).padStart(2, '0')}:${String(d.getMinutes()).padStart(2, '0')}`
}

function search() {
  query.page = 1
  if (dateRange.value) {
    query.dateFrom = dateRange.value[0]
    query.dateTo = dateRange.value[1]
  } else {
    query.dateFrom = null
    query.dateTo = null
  }
  fetchData()
}

function resetSearch() {
  query.storeId = null
  query.customerPhone = ''
  query.status = null
  query.dateFrom = null
  query.dateTo = null
  dateRange.value = null
  query.page = 1
  fetchData()
}

async function fetchData() {
  loading.value = true
  try {
    const params = { ...query }
    Object.keys(params).forEach(k => { if (params[k] === null || params[k] === '') delete params[k] })
    const res = await getReservationList(params)
    list.value = res.data || []
    total.value = res.total || 0
  } catch {
    list.value = []
    total.value = 0
  } finally {
    loading.value = false
  }
}

// Create
const createVisible = ref(false)
const submitLoading = ref(false)
const createFormRef = ref(null)
const createForm = reactive({
  storeId: null,
  customerName: '',
  customerPhone: '',
  appointmentDate: null,
  items: [],
  remark: ''
})
const createRules = {
  storeId: [{ required: true, message: '请选择门店', trigger: 'change' }],
  appointmentDate: [{ required: true, message: '请选择日期', trigger: 'change' }]
}

function addItem() {
  createForm.items.push({ serviceItemId: null, startTime: null })
}

function removeItem(idx) {
  createForm.items.splice(idx, 1)
}

function onItemChange(idx, val) {
  const item = serviceItemList.value.find(s => s.id === val)
  if (item) {
    // Auto-calculate end time if start time is set
  }
}

function openCreate() {
  createForm.storeId = storeList.value.length === 1 ? storeList.value[0].id : null
  createForm.customerName = ''
  createForm.customerPhone = ''
  createForm.appointmentDate = null
  createForm.items = [{ serviceItemId: null, startTime: null }]
  createForm.remark = ''
  createVisible.value = true
}

async function handleCreate() {
  const valid = await createFormRef.value.validate().catch(() => false)
  if (!valid) return
  if (!createForm.customerName || !createForm.customerPhone) {
    ElMessage.error('请填写客户信息')
    return
  }
  if (createForm.items.length === 0 || !createForm.items[0].serviceItemId) {
    ElMessage.error('请至少添加一个服务项目')
    return
  }
  submitLoading.value = true
  try {
    await createReservation({
      storeId: createForm.storeId,
      customerName: createForm.customerName,
      customerPhone: createForm.customerPhone,
      appointmentDate: createForm.appointmentDate,
      remark: createForm.remark,
      items: createForm.items.map(item => ({
        serviceItemId: item.serviceItemId,
        startTime: formatTime(item.startTime)
      }))
    })
    ElMessage.success('预约创建成功')
    createVisible.value = false
    fetchData()
  } catch {
    // handled by interceptor
  } finally {
    submitLoading.value = false
  }
}

// Confirm
const confirmVisible = ref(false)
const confirmLoading = ref(false)
const confirmFormRef = ref(null)
const confirmItems = ref([])
const currentReservationId = ref(null)

function openConfirm(row) {
  currentReservationId.value = row.id
  confirmItems.value = (row.items || []).map(item => ({
    itemId: item.id,
    serviceItemName: item.serviceItemName,
    staffId: item.staffId || null,
    startTime: item.startTime ? new Date(`2000-01-01T${item.startTime}:00`) : null
  }))
  confirmVisible.value = true
}

async function handleConfirm() {
  // Validate all items have staff and time assigned
  for (const item of confirmItems.value) {
    if (!item.staffId) {
      ElMessage.error(`请为「${item.serviceItemName}」选择员工`)
      return
    }
    if (!item.startTime) {
      ElMessage.error(`请为「${item.serviceItemName}」选择开始时间`)
      return
    }
  }
  confirmLoading.value = true
  try {
    await confirmReservation(currentReservationId.value, {
      items: confirmItems.value.map(item => ({
        itemId: item.itemId,
        staffId: item.staffId,
        startTime: formatTime(item.startTime)
      }))
    })
    ElMessage.success('已确认')
    confirmVisible.value = false
    fetchData()
  } catch {
    // handled by interceptor
  } finally {
    confirmLoading.value = false
  }
}

// Arrive
async function handleArrive(row) {
  try {
    await markArrived(row.id)
    ElMessage.success('已标记为已上门')
    fetchData()
  } catch {}
}

// Complete
async function handleComplete(row) {
  try {
    await completeReservation(row.id)
    ElMessage.success('已完成')
    fetchData()
  } catch {}
}

// Cancel
const cancelVisible = ref(false)
const cancelLoading = ref(false)
const cancelFormRef = ref(null)
const cancelForm = reactive({ reason: '' })
const cancelRules = { reason: [{ required: true, message: '请填写取消原因', trigger: 'blur' }] }
const cancelReservationId = ref(null)

function openCancel(row) {
  cancelReservationId.value = row.id
  cancelForm.reason = ''
  cancelVisible.value = true
}

async function handleCancel() {
  const valid = await cancelFormRef.value.validate().catch(() => false)
  if (!valid) return
  cancelLoading.value = true
  try {
    await cancelReservation(cancelReservationId.value, { reason: cancelForm.reason, cancelBy: 'merchant' })
    ElMessage.success('已取消')
    cancelVisible.value = false
    fetchData()
  } catch {
    // handled by interceptor
  } finally {
    cancelLoading.value = false
  }
}

// Detail
const detailVisible = ref(false)
const detailData = ref(null)

function openDetail(row) {
  detailData.value = row
  detailVisible.value = true
}

onMounted(async () => {
  const [storesRes, staffRes, servicesRes] = await Promise.all([
    getStoreList({ page: 1, pageSize: 999 }),
    getAllStaff(),
    getServiceItemList({ page: 1, pageSize: 999 })
  ])
  storeList.value = storesRes.data || []
  staffList.value = staffRes.data || []
  serviceItemList.value = servicesRes.data || []
  fetchData()
})
</script>
<style scoped>
:deep(.el-divider) { margin: 16px 0; }
</style>
