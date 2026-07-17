<template>
  <div>
    <div class="search-form">
      <el-form :model="query" :inline="true">
        <el-form-item label="门店">
          <el-select v-model="query.storeId" placeholder="选择门店" clearable filterable style="width: 200px">
            <el-option v-for="s in storeList" :key="s.id" :label="s.storeName" :value="s.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="员工">
          <el-select v-model="query.staffId" placeholder="选择员工" clearable filterable style="width: 200px">
            <el-option v-for="s in staffList" :key="s.id" :label="s.name" :value="s.id" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="search">查询</el-button>
          <el-button @click="resetSearch">重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <div class="page-container">
      <div class="table-actions">
        <el-button type="primary" @click="openCreate">新增排班</el-button>
      </div>

      <el-table :data="list" v-loading="loading" stripe style="width: 100%">
        <el-table-column prop="staffName" label="员工" width="120" />
        <el-table-column prop="storeName" label="所属门店" width="140" />
        <el-table-column label="排班类型" width="100">
          <template #default="{ row }">
            <el-tag :type="row.dateType === 0 ? 'primary' : 'success'" size="small">
              {{ row.dateType === 0 ? '每周' : '指定日期' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="排班日期" min-width="140">
          <template #default="{ row }">
            <template v-if="row.dateType === 0">
              每周{{ weekDays[row.dayOfWeek] || '未知' }}
            </template>
            <template v-else>
              {{ row.specificDate ? formatDate(row.specificDate) : '-' }}
            </template>
          </template>
        </el-table-column>
        <el-table-column prop="startTime" label="开始时间" width="100" />
        <el-table-column prop="endTime" label="结束时间" width="100" />
        <el-table-column label="状态" width="80">
          <template #default="{ row }">
            <el-tag :type="row.status === 1 ? 'success' : 'danger'" size="small">
              {{ row.status === 1 ? '启用' : '禁用' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="160" fixed="right">
          <template #default="{ row }">
            <el-button type="primary" link size="small" @click="openEdit(row)">编辑</el-button>
            <el-button type="danger" link size="small" @click="handleDelete(row)">删除</el-button>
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

    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑排班' : '新增排班'" width="500px" :close-on-click-modal="false">
      <el-form ref="formRef" :model="form" :rules="formRules" label-width="100px">
        <el-form-item label="门店" prop="storeId" v-if="!isEdit">
          <el-select v-model="form.storeId" placeholder="选择门店" filterable style="width: 100%">
            <el-option v-for="s in storeList" :key="s.id" :label="s.storeName" :value="s.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="员工" prop="staffId" v-if="!isEdit">
          <el-select v-model="form.staffId" placeholder="选择员工" filterable style="width: 100%">
            <el-option v-for="s in staffList" :key="s.id" :label="s.name" :value="s.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="排班类型" prop="dateType" v-if="!isEdit">
          <el-radio-group v-model="form.dateType">
            <el-radio :value="0">每周重复</el-radio>
            <el-radio :value="1">指定日期</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="星期" prop="dayOfWeek" v-if="!isEdit && form.dateType === 0">
          <el-select v-model="form.dayOfWeek" placeholder="选择星期" style="width: 100%">
            <el-option v-for="(label, idx) in weekDays" :key="idx" :label="'每周' + label" :value="idx" />
          </el-select>
        </el-form-item>
        <el-form-item label="日期" prop="specificDate" v-if="!isEdit && form.dateType === 1">
          <el-date-picker v-model="form.specificDate" type="date" placeholder="选择日期" style="width: 100%" />
        </el-form-item>
        <el-form-item label="开始时间" prop="startTime">
          <el-time-picker v-model="form.startTime" format="HH:mm" placeholder="开始时间" style="width: 100%" />
        </el-form-item>
        <el-form-item label="结束时间" prop="endTime">
          <el-time-picker v-model="form.endTime" format="HH:mm" placeholder="结束时间" style="width: 100%" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitLoading" @click="handleSubmit">确认</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import { getScheduleList, createSchedule, updateSchedule, deleteSchedule } from '../../../api/schedules'
import { getStoreList } from '../../../api/stores'
import { getAllStaff } from '../../../api/staff'
import { ElMessage, ElMessageBox } from 'element-plus'

const weekDays = ['周日', '周一', '周二', '周三', '周四', '周五', '周六']

const loading = ref(false)
const list = ref([])
const total = ref(0)
const storeList = ref([])
const staffList = ref([])
const query = reactive({
  page: 1,
  pageSize: 10,
  storeId: null,
  staffId: null
})

const dialogVisible = ref(false)
const isEdit = ref(false)
const submitLoading = ref(false)
const formRef = ref(null)
const form = reactive({
  storeId: null,
  staffId: null,
  dateType: 0,
  dayOfWeek: null,
  specificDate: null,
  startTime: null,
  endTime: null
})
const editId = ref(null)

const formRules = {
  storeId: [{ required: true, message: '请选择门店', trigger: 'change' }],
  staffId: [{ required: true, message: '请选择员工', trigger: 'change' }],
  dayOfWeek: [{ required: true, message: '请选择星期', trigger: 'change' }],
  specificDate: [{ required: true, message: '请选择日期', trigger: 'change' }],
  startTime: [{ required: true, message: '请选择开始时间', trigger: 'change' }],
  endTime: [{ required: true, message: '请选择结束时间', trigger: 'change' }]
}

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
  fetchData()
}

function resetSearch() {
  query.storeId = null
  query.staffId = null
  query.page = 1
  fetchData()
}

async function fetchStores() {
  try {
    const res = await getStoreList({ page: 1, pageSize: 999 })
    storeList.value = res.data || []
  } catch {
    storeList.value = []
  }
}

async function fetchStaff() {
  try {
    const res = await getAllStaff()
    staffList.value = res.data || []
  } catch {
    staffList.value = []
  }
}

async function fetchData() {
  loading.value = true
  try {
    const params = { ...query }
    if (!params.storeId) delete params.storeId
    if (!params.staffId) delete params.staffId
    const res = await getScheduleList(params)
    list.value = res.data || []
    total.value = res.total || 0
  } catch {
    list.value = []
    total.value = 0
  } finally {
    loading.value = false
  }
}

function openCreate() {
  isEdit.value = false
  editId.value = null
  form.storeId = null
  form.staffId = null
  form.dateType = 0
  form.dayOfWeek = null
  form.specificDate = null
  form.startTime = null
  form.endTime = null
  dialogVisible.value = true
}

function openEdit(row) {
  isEdit.value = true
  editId.value = row.id
  form.startTime = row.startTime ? new Date(`2000-01-01T${row.startTime}:00`) : null
  form.endTime = row.endTime ? new Date(`2000-01-01T${row.endTime}:00`) : null
  dialogVisible.value = true
}

async function handleSubmit() {
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid) return
  submitLoading.value = true
  try {
    if (isEdit.value) {
      await updateSchedule(editId.value, {
        startTime: formatTime(form.startTime),
        endTime: formatTime(form.endTime)
      })
      ElMessage.success('编辑成功')
    } else {
      await createSchedule({
        storeId: form.storeId,
        staffId: form.staffId,
        dateType: form.dateType,
        dayOfWeek: form.dateType === 0 ? form.dayOfWeek : null,
        specificDate: form.dateType === 1 ? form.specificDate : null,
        startTime: formatTime(form.startTime),
        endTime: formatTime(form.endTime)
      })
      ElMessage.success('新增成功')
    }
    dialogVisible.value = false
    fetchData()
  } catch {
    // handled by interceptor
  } finally {
    submitLoading.value = false
  }
}

function handleDelete(row) {
  ElMessageBox.confirm(`确认删除该排班？`, '警告', {
    confirmButtonText: '确认',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(async () => {
    await deleteSchedule(row.id)
    ElMessage.success('删除成功')
    fetchData()
  }).catch(() => {})
}

onMounted(() => {
  fetchStores()
  fetchStaff()
  fetchData()
})
</script>
