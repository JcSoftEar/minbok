<template>
  <div>
    <div class="page-container">
      <div class="table-actions">
        <el-button type="primary" @click="openCreate">新增角色</el-button>
      </div>

      <el-table :data="list" v-loading="loading" stripe style="width: 100%">
        <el-table-column label="角色名称" width="180">
          <template #default="{ row }">
            <span>{{ row.name }}</span>
            <el-tag v-if="row.isSystem" type="warning" size="small" style="margin-left: 6px">系统</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="description" label="描述" min-width="200" />
        <el-table-column label="状态" width="80">
          <template #default="{ row }">
            <el-tag :type="row.status === 1 ? 'success' : 'danger'">{{ row.status === 1 ? '启用' : '禁用' }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="创建时间" min-width="160">
          <template #default="{ row }">{{ formatTime(row.createTime) }}</template>
        </el-table-column>
        <el-table-column label="操作" width="220" fixed="right">
          <template #default="{ row }">
            <el-button type="primary" link size="small" :disabled="row.isSystem" @click="openEdit(row)">编辑</el-button>
            <el-button type="success" link size="small" @click="openPermission(row)">权限</el-button>
            <el-button type="danger" link size="small" :disabled="row.isSystem" @click="handleDelete(row)">删除</el-button>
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

    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑角色' : '新增角色'" width="450px" :close-on-click-modal="false">
      <el-form ref="formRef" :model="form" :rules="formRules" label-width="100px">
        <el-form-item label="角色名称" prop="name">
          <el-input v-model="form.name" placeholder="角色名称" />
        </el-form-item>
        <el-form-item label="描述">
          <el-input v-model="form.description" type="textarea" :rows="2" placeholder="描述" />
        </el-form-item>
        <el-form-item label="状态" prop="status" v-if="isEdit">
          <el-radio-group v-model="form.status">
            <el-radio :value="1">启用</el-radio>
            <el-radio :value="0">禁用</el-radio>
          </el-radio-group>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitLoading" @click="handleSubmit">确认</el-button>
      </template>
    </el-dialog>

    <el-dialog v-model="permDialogVisible" title="分配权限" width="500px" :close-on-click-modal="false">
      <el-tree
        ref="treeRef"
        :data="permissionTree"
        show-checkbox
        node-key="code"
        default-expand-all
        :props="{ label: 'name', children: 'children' }"
      />
      <template #footer>
        <el-button @click="permDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="permLoading" @click="handleSavePermission">保存</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import { getRoleList, createRole, updateRole, deleteRole, getRolePermissions, setRolePermissions } from '../../../api/tenant-roles'
import { formatTime } from '../../../utils/format'
import { ElMessage, ElMessageBox } from 'element-plus'

const loading = ref(false)
const list = ref([])
const total = ref(0)
const query = reactive({
  page: 1,
  pageSize: 10,
  name: ''
})

const dialogVisible = ref(false)
const isEdit = ref(false)
const submitLoading = ref(false)
const formRef = ref(null)
const form = reactive({
  name: '',
  description: '',
  status: 1
})
const editId = ref(null)

const formRules = {
  name: [{ required: true, message: '请输入角色名称', trigger: 'blur' }]
}

const permDialogVisible = ref(false)
const permLoading = ref(false)
const treeRef = ref(null)
const currentRoleId = ref(null)
const permissionTree = ref([])

const allPermissions = [
  {
    name: '首页', code: 'dashboard', children: [
      { name: '查看', code: 'dashboard:view' }
    ]
  },
  {
    name: '门店管理', code: 'store', children: [
      { name: '查看门店', code: 'store:view' },
      { name: '新增门店', code: 'store:create' },
      { name: '编辑门店', code: 'store:edit' },
      { name: '删除门店', code: 'store:delete' }
    ]
  },
  {
    name: '服务管理', code: 'service', children: [
      { name: '查看分类', code: 'category:view' },
      { name: '新增分类', code: 'category:create' },
      { name: '编辑分类', code: 'category:edit' },
      { name: '删除分类', code: 'category:delete' },
      { name: '查看服务项目', code: 'service:view' },
      { name: '新增服务项目', code: 'service:create' },
      { name: '编辑服务项目', code: 'service:edit' },
      { name: '删除服务项目', code: 'service:delete' },
      { name: '查看员工', code: 'staff:view' },
      { name: '新增员工', code: 'staff:create' },
      { name: '编辑员工', code: 'staff:edit' },
      { name: '删除员工', code: 'staff:delete' },
      { name: '查看排班', code: 'schedule:view' },
      { name: '新增排班', code: 'schedule:create' },
      { name: '编辑排班', code: 'schedule:edit' },
      { name: '删除排班', code: 'schedule:delete' }
    ]
  },
  {
    name: '系统管理', code: 'system', children: [
      { name: '查看用户', code: 'user:view' },
      { name: '新增用户', code: 'user:create' },
      { name: '编辑用户', code: 'user:edit' },
      { name: '删除用户', code: 'user:delete' },
      { name: '查看角色', code: 'role:view' },
      { name: '新增角色', code: 'role:create' },
      { name: '编辑角色', code: 'role:edit' },
      { name: '删除角色', code: 'role:delete' }
    ]
  },
  {
    name: '预约管理', code: 'reservation', children: [
      { name: '查看预约', code: 'reservation:view' },
      { name: '新增预约', code: 'reservation:create' },
      { name: '编辑预约', code: 'reservation:edit' },
      { name: '取消预约', code: 'reservation:cancel' },
      { name: '删除预约', code: 'reservation:delete' }
    ]
  },
  {
    name: '客户管理', code: 'customer', children: [
      { name: '查看客户', code: 'customer:view' },
      { name: '新增客户', code: 'customer:create' },
      { name: '编辑客户', code: 'customer:edit' },
      { name: '删除客户', code: 'customer:delete' }
    ]
  },
  {
    name: '设置', code: 'settings', children: [
      { name: '查看设置', code: 'settings:view' },
      { name: '编辑设置', code: 'settings:edit' }
    ]
  }
]

async function fetchData() {
  loading.value = true
  try {
    const res = await getRoleList(query)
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
  form.name = ''
  form.description = ''
  form.status = 1
  dialogVisible.value = true
}

function openEdit(row) {
  isEdit.value = true
  editId.value = row.id
  form.name = row.name || ''
  form.description = row.description || ''
  form.status = row.status
  dialogVisible.value = true
}

async function handleSubmit() {
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid) return
  submitLoading.value = true
  try {
    if (isEdit.value) {
      await updateRole(editId.value, form)
      ElMessage.success('编辑成功')
    } else {
      await createRole(form)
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

async function openPermission(row) {
  currentRoleId.value = row.id
  permDialogVisible.value = true
  permLoading.value = true
  try {
    // Wait for tree to render
    await nextTick()
    const res = await getRolePermissions(row.id)
    const codes = res.data || []
    treeRef.value?.setCheckedKeys(codes)
  } catch {
    // handled by interceptor
  } finally {
    permLoading.value = false
  }
}

import { nextTick } from 'vue'

async function handleSavePermission() {
  const checkedKeys = treeRef.value?.getCheckedKeys() || []
  const halfCheckedKeys = treeRef.value?.getHalfCheckedKeys() || []
  // Only leaf node permission codes (those with colons)
  const permissionCodes = [...checkedKeys, ...halfCheckedKeys].filter(k => k.includes(':'))

  permLoading.value = true
  try {
    await setRolePermissions(currentRoleId.value, { permissionCodes })
    ElMessage.success('权限设置成功')
    permDialogVisible.value = false
  } catch {
    // handled by interceptor
  } finally {
    permLoading.value = false
  }
}

function handleDelete(row) {
  ElMessageBox.confirm(`确认删除角色「${row.name}」？`, '警告', {
    confirmButtonText: '确认',
    cancelButtonText: '取消',
    type: 'warning'
  }).then(async () => {
    await deleteRole(row.id)
    ElMessage.success('删除成功')
    fetchData()
  }).catch(() => {})
}

onMounted(fetchData)
</script>
