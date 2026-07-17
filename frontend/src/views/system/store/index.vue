<template>
  <div>
    <div class="search-form">
      <el-form :model="query" :inline="true">
        <el-form-item label="所属租户">
          <el-select v-model="query.tenantId" placeholder="请选择租户" clearable filterable style="width: 200px">
            <el-option v-for="t in tenantList" :key="t.id" :label="t.tenantName" :value="t.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="门店名称">
          <el-input v-model="query.storeName" placeholder="门店名称" clearable />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="search">查询</el-button>
          <el-button @click="resetSearch">重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <div class="page-container">
      <div class="table-actions">
        <el-button v-permission="'system:store:add'" type="primary" @click="openCreate">新增门店</el-button>
      </div>

      <el-table :data="storeList" stripe v-loading="loading" style="width: 100%">
        <el-table-column label="ID" width="160">
          <template #default="{ row }">{{ String(row.id).slice(-8) }}</template>
        </el-table-column>
        <el-table-column prop="storeName" label="门店名称" width="150" />
        <el-table-column label="所属租户" width="150">
          <template #default="{ row }">{{ getTenantName(row.tenantId) }}</template>
        </el-table-column>
        <el-table-column prop="contactName" label="联系人" width="120" />
        <el-table-column prop="contactPhone" label="联系电话" width="140" />
        <el-table-column prop="address" label="地址" min-width="200" />
        <el-table-column prop="businessHours" label="营业时间" width="150" />
        <el-table-column label="状态" width="80">
          <template #default="{ row }">
            <el-tag :type="row.status === 1 ? 'success' : 'danger'" size="small">
              {{ row.status === 1 ? '正常' : '禁用' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="创建时间" width="170">
          <template #default="{ row }">{{ formatTime(row.createTime) }}</template>
        </el-table-column>
        <el-table-column label="操作" width="200" fixed="right">
          <template #default="{ row }">
            <el-button v-permission="'system:store:edit'" type="primary" link size="small" @click="openEdit(row)">编辑</el-button>
            <el-button v-permission="'system:store:delete'" type="danger" link size="small" @click="handleDelete(row)">删除</el-button>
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

    <!-- Store Form Dialog -->
    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑门店' : '新增门店'" width="550px" :close-on-click-modal="false">
      <el-form ref="formRef" :model="form" :rules="formRules" label-width="100px">
        <el-form-item label="所属租户" prop="tenantId" v-if="!isEdit">
          <el-select v-model="form.tenantId" placeholder="请选择租户" filterable style="width: 100%">
            <el-option v-for="t in tenantList" :key="t.id" :label="t.tenantName" :value="t.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="门店名称" prop="storeName">
          <el-input v-model="form.storeName" placeholder="门店名称" />
        </el-form-item>
        <el-form-item label="联系人" prop="contactName">
          <el-input v-model="form.contactName" placeholder="联系人" />
        </el-form-item>
        <el-form-item label="联系电话" prop="contactPhone">
          <el-input v-model="form.contactPhone" placeholder="联系电话" />
        </el-form-item>
        <el-form-item label="地址" prop="address">
          <el-input v-model="form.address" placeholder="地址" />
        </el-form-item>
        <el-form-item label="营业时间" prop="businessHours">
          <el-input v-model="form.businessHours" placeholder="例如：09:00-21:00" />
        </el-form-item>
        <el-form-item label="状态" v-if="isEdit">
          <el-radio-group v-model="form.status">
            <el-radio :value="1">正常</el-radio>
            <el-radio :value="0">禁用</el-radio>
          </el-radio-group>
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
import { ElMessage, ElMessageBox } from 'element-plus'
import { getStoreList, createStore, updateStore, deleteStore } from '@/api/stores'
import { getTenantList } from '@/api/tenants'
import { formatTime } from '@/utils/format'

const loading = ref(false)
const submitLoading = ref(false)
const storeList = ref([])
const tenantList = ref([])
const total = ref(0)
const dialogVisible = ref(false)
const isEdit = ref(false)
const editId = ref(0)
const formRef = ref(null)

const query = reactive({
  page: 1,
  pageSize: 10,
  tenantId: null,
  storeName: ''
})

const form = reactive({
  tenantId: null,
  storeName: '',
  contactName: '',
  contactPhone: '',
  address: '',
  businessHours: '',
  status: 1
})

const formRules = {
  tenantId: [{ required: true, message: '请选择租户', trigger: 'change' }],
  storeName: [{ required: true, message: '请输入门店名称', trigger: 'blur' }],
  contactName: [{ required: true, message: '请输入联系人', trigger: 'blur' }],
  contactPhone: [{ required: true, message: '请输入联系电话', trigger: 'blur' }]
}

function getTenantName(tenantId) {
  const t = tenantList.value.find(t => t.id === tenantId)
  return t ? t.tenantName : tenantId
}

onMounted(async () => {
  await fetchTenants()
  await fetchData()
})

async function fetchTenants() {
  try {
    const res = await getTenantList({ page: 1, pageSize: 999 })
    tenantList.value = res.data || []
  } catch {}
}

async function fetchData() {
  loading.value = true
  try {
    const params = { ...query }
    if (!params.tenantId) delete params.tenantId
    const res = await getStoreList(params)
    storeList.value = res.data || []
    total.value = res.total || 0
  } finally {
    loading.value = false
  }
}

function search() {
  query.page = 1
  fetchData()
}

function resetSearch() {
  query.tenantId = null
  query.storeName = ''
  query.page = 1
  fetchData()
}

function openCreate() {
  isEdit.value = false
  editId.value = 0
  form.tenantId = null
  form.storeName = ''
  form.contactName = ''
  form.contactPhone = ''
  form.address = ''
  form.businessHours = ''
  form.status = 1
  dialogVisible.value = true
}

function openEdit(row) {
  isEdit.value = true
  editId.value = row.id
  form.storeName = row.storeName
  form.contactName = row.contactName
  form.contactPhone = row.contactPhone
  form.address = row.address || ''
  form.businessHours = row.businessHours || ''
  form.status = row.status
  dialogVisible.value = true
}

async function handleSubmit() {
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid) return

  submitLoading.value = true
  try {
    if (isEdit.value) {
      await updateStore(editId.value, {
        id: editId.value,
        storeName: form.storeName,
        contactName: form.contactName,
        contactPhone: form.contactPhone,
        address: form.address,
        businessHours: form.businessHours,
        status: form.status
      })
      ElMessage.success('更新成功')
    } else {
      await createStore({
        tenantId: form.tenantId,
        storeName: form.storeName,
        contactName: form.contactName,
        contactPhone: form.contactPhone,
        address: form.address,
        businessHours: form.businessHours
      })
      ElMessage.success('创建成功')
    }
    dialogVisible.value = false
    await fetchData()
  } finally {
    submitLoading.value = false
  }
}

async function handleDelete(row) {
  try {
    await ElMessageBox.confirm(`确认删除门店 "${row.storeName}"？`, '警告', { type: 'warning' })
    await deleteStore(row.id)
    ElMessage.success('删除成功')
    await fetchData()
  } catch {}
}
</script>
