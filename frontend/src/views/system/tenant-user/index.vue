<template>
  <div>
    <div class="search-form">
      <el-form :model="query" :inline="true">
        <el-form-item label="所属租户">
          <el-select v-model="query.tenantId" placeholder="请选择租户" clearable filterable style="width: 200px">
            <el-option v-for="t in tenantList" :key="t.id" :label="t.tenantName" :value="t.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="用户名">
          <el-input v-model="query.username" placeholder="用户名" clearable />
        </el-form-item>
        <el-form-item label="姓名">
          <el-input v-model="query.realName" placeholder="姓名" clearable />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="search">查询</el-button>
          <el-button @click="resetSearch">重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <div class="page-container">
      <div class="table-actions">
        <el-button v-permission="'system:tenant-user:add'" type="primary" @click="openCreate">新增用户</el-button>
      </div>

      <el-table :data="userList" stripe v-loading="loading" style="width: 100%">
        <el-table-column label="ID" header-align="center" align="center"  width="160">
          <template #default="{ row }">{{ String(row.id).slice(-8) }}</template>
        </el-table-column>
        <el-table-column prop="username" header-align="center" align="center"  label="用户名" width="200" />
        <el-table-column prop="realName" header-align="center" align="center" label="姓名" width="200" />
        <el-table-column label="所属租户" header-align="center" align="center" width="150">
          <template #default="{ row }">{{ getTenantName(row.tenantId) }}</template>
        </el-table-column>
        <el-table-column prop="phone" header-align="center" align="center" label="手机号" width="200" />
        <el-table-column prop="email" header-align="center" align="center"  label="邮箱" min-width="200" />
        <el-table-column label="状态" header-align="center" align="center" width="80">
          <template #default="{ row }">
            <el-tag :type="row.status === 1 ? 'success' : 'danger'" size="small">
              {{ row.status === 1 ? '正常' : '禁用' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column header-align="center" align="center" label="创建时间" width="170">
          <template #default="{ row }">{{ formatTime(row.createTime) }}</template>
        </el-table-column>
        <el-table-column label="操作" header-align="center" align="center" width="250" fixed="right">
          <template #default="{ row }">
            <el-button v-permission="'system:tenant-user:edit'" type="primary" link size="small" @click="openEdit(row)">编辑</el-button>
            <el-button v-permission="'system:tenant-user:edit'" type="warning" link size="small" @click="openResetPwd(row)">重置密码</el-button>
            <el-button v-permission="'system:tenant-user:delete'" type="danger" link size="small" @click="handleDelete(row)">删除</el-button>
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

    <!-- Tenant User Form Dialog -->
    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑用户' : '新增用户'" width="500px" :close-on-click-modal="false">
      <el-form ref="formRef" :model="form" :rules="formRules" label-width="100px">
        <el-form-item label="所属租户" prop="tenantId" v-if="!isEdit">
          <el-select v-model="form.tenantId" placeholder="请选择租户" filterable style="width: 100%">
            <el-option v-for="t in tenantList" :key="t.id" :label="t.tenantName" :value="t.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="用户名" prop="username" v-if="!isEdit">
          <el-input v-model="form.username" placeholder="用户名" />
        </el-form-item>
        <el-form-item label="密码" prop="password" v-if="!isEdit">
          <el-input v-model="form.password" type="password" placeholder="密码" show-password />
        </el-form-item>
        <el-form-item label="姓名" prop="realName">
          <el-input v-model="form.realName" placeholder="姓名" />
        </el-form-item>
        <el-form-item label="手机号" prop="phone">
          <el-input v-model="form.phone" placeholder="手机号" />
        </el-form-item>
        <el-form-item label="邮箱" prop="email">
          <el-input v-model="form.email" placeholder="邮箱" />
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

    <!-- Reset Password Dialog -->
    <el-dialog v-model="resetPwdVisible" title="重置密码" width="450px" :close-on-click-modal="false">
      <el-form ref="resetPwdFormRef" :model="resetPwdForm" :rules="resetPwdRules" label-width="100px">
        <el-form-item label="用户名">
          <span>{{ resetPwdForm.username }}</span>
        </el-form-item>
        <el-form-item label="新密码" prop="password">
          <div style="display: flex; gap: 8px">
            <el-input v-model="resetPwdForm.password" type="password" placeholder="请输入密码" show-password style="flex: 1" />
            <el-button type="primary" @click="generateRandomPassword" :icon="RefreshLeft" />
            <el-button @click="copyPassword(resetPwdForm.password)" :icon="CopyDocument" />
          </div>
          <div style="color: #999; font-size: 12px; margin-top: 4px">随机生成 12 位密码（大写+小写+数字），可点复制按钮复制</div>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="resetPwdVisible = false">取消</el-button>
        <el-button type="primary" :loading="resetPwdLoading" @click="handleResetPwd">确认</el-button>
      </template>
    </el-dialog>

    <!-- Reset Password Result Dialog -->
    <el-dialog v-model="resetResultVisible" title="密码重置成功" width="450px" :close-on-click-modal="false">
      <div style="padding: 10px 0">
        <el-alert title="请妥善保管以下账号信息，关闭后不再显示" type="warning" :closable="false" show-icon style="margin-bottom: 16px" />
        <el-descriptions :column="1" border>
          <el-descriptions-item label="用户名">{{ resetResult.username }}</el-descriptions-item>
          <el-descriptions-item label="新密码">
            <span style="font-family: monospace; font-size: 14px; color: #e6a23c; font-weight: bold">{{ resetResult.password }}</span>
          </el-descriptions-item>
        </el-descriptions>
      </div>
      <template #footer>
        <el-button :icon="CopyDocument" @click="copyResetResult">复制账号密码</el-button>
        <el-button type="primary" @click="resetResultVisible = false">我已保存，关闭</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { RefreshLeft, CopyDocument } from '@element-plus/icons-vue'
import { getTenantUserList, createTenantUser, updateTenantUser, deleteTenantUser, resetTenantUserPassword } from '@/api/tenant-users'
import { getTenantList } from '@/api/tenants'
import { formatTime } from '@/utils/format'

const loading = ref(false)
const submitLoading = ref(false)
const userList = ref([])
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
  username: '',
  realName: ''
})

const form = reactive({
  tenantId: null,
  username: '',
  password: '',
  realName: '',
  phone: '',
  email: '',
  status: 1
})

const formRules = {
  tenantId: [{ required: true, message: '请选择租户', trigger: 'change' }],
  username: [{ required: true, message: '请输入用户名', trigger: 'blur' }],
  password: [{ required: true, message: '请输入密码', trigger: 'blur' }],
  realName: [{ required: true, message: '请输入姓名', trigger: 'blur' }]
}

const resetPwdVisible = ref(false)
const resetPwdLoading = ref(false)
const resetPwdFormRef = ref(null)
const resetPwdForm = reactive({
  username: '',
  password: '',
  id: 0
})
const resetPwdRules = {
  password: [{ required: true, message: '请输入密码', trigger: 'blur' }]
}

const resetResultVisible = ref(false)
const resetResult = reactive({
  username: '',
  password: ''
})

async function copyPassword(text) {
  if (!text) {
    ElMessage.warning('请先生成或输入密码')
    return
  }
  try {
    await navigator.clipboard.writeText(text)
    ElMessage.success('已复制密码到剪贴板')
  } catch {
    ElMessage.error('复制失败，请手动复制')
  }
}

async function copyResetResult() {
  const text = `用户名：${resetResult.username}\n新密码：${resetResult.password}`
  try {
    await navigator.clipboard.writeText(text)
    ElMessage.success('已复制账号密码到剪贴板')
  } catch {
    ElMessage.error('复制失败，请手动复制')
  }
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
    const res = await getTenantUserList(params)
    userList.value = res.data || []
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
  query.username = ''
  query.realName = ''
  query.page = 1
  fetchData()
}

function openCreate() {
  isEdit.value = false
  editId.value = 0
  form.tenantId = null
  form.username = ''
  form.password = ''
  form.realName = ''
  form.phone = ''
  form.email = ''
  form.status = 1
  dialogVisible.value = true
}

function openEdit(row) {
  isEdit.value = true
  editId.value = row.id
  form.realName = row.realName
  form.phone = row.phone || ''
  form.email = row.email || ''
  form.status = row.status
  dialogVisible.value = true
}

async function handleSubmit() {
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid) return

  submitLoading.value = true
  try {
    if (isEdit.value) {
      await updateTenantUser(editId.value, {
        id: editId.value,
        realName: form.realName,
        phone: form.phone,
        email: form.email,
        status: form.status
      })
      ElMessage.success('更新成功')
    } else {
      await createTenantUser({
        tenantId: form.tenantId,
        username: form.username,
        password: form.password,
        realName: form.realName,
        phone: form.phone,
        email: form.email
      })
      ElMessage.success('创建成功')
    }
    dialogVisible.value = false
    await fetchData()
  } finally {
    submitLoading.value = false
  }
}

function openResetPwd(row) {
  resetPwdForm.username = row.username
  resetPwdForm.password = ''
  resetPwdForm.id = row.id
  resetPwdVisible.value = true
}

function generateRandomPassword() {
  const upper = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ'
  const lower = 'abcdefghijklmnopqrstuvwxyz'
  const digits = '0123456789'
  const all = upper + lower + digits

  let password = [
    upper[Math.floor(Math.random() * upper.length)],
    lower[Math.floor(Math.random() * lower.length)],
    digits[Math.floor(Math.random() * digits.length)]
  ]

  for (let i = 3; i < 12; i++) {
    password.push(all[Math.floor(Math.random() * all.length)])
  }

  for (let i = password.length - 1; i > 0; i--) {
    const j = Math.floor(Math.random() * (i + 1));
    [password[i], password[j]] = [password[j], password[i]]
  }

  resetPwdForm.password = password.join('')
}

async function handleResetPwd() {
  const valid = await resetPwdFormRef.value.validate().catch(() => false)
  if (!valid) return

  resetPwdLoading.value = true
  try {
    await resetTenantUserPassword(resetPwdForm.id, { password: resetPwdForm.password })
    resetPwdVisible.value = false
    resetResult.username = resetPwdForm.username
    resetResult.password = resetPwdForm.password
    resetResultVisible.value = true
  } catch {
  } finally {
    resetPwdLoading.value = false
  }
}

async function handleDelete(row) {
  try {
    await ElMessageBox.confirm(`确认删除用户 "${row.username}"？`, '警告', { type: 'warning' })
    await deleteTenantUser(row.id)
    ElMessage.success('删除成功')
    await fetchData()
  } catch {}
}
</script>
