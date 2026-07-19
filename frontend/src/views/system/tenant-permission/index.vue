<template>
  <div>
    <div class="search-form">
      <el-form :model="query" :inline="true">
        <el-form-item label="模块">
          <el-select v-model="query.module" placeholder="全部模块" clearable style="width: 180px">
            <el-option v-for="m in moduleOptions" :key="m" :label="m" :value="m" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="search">查询</el-button>
          <el-button @click="resetSearch">重置</el-button>
          <el-button @click="expandAll = !expandAll">{{ expandAll ? '折叠全部' : '展开全部' }}</el-button>
        </el-form-item>
      </el-form>
    </div>

    <div class="page-container">
      <div class="table-actions">
        <el-button v-permission="'system:tenant-permission:add'" type="primary" @click="openCreate(0)">新增顶级权限</el-button>
        <el-button v-permission="'system:tenant-permission:sync'" type="success" plain @click="handleSync">从代码同步</el-button>
      </div>

      <el-table
        ref="tableRef"
        :data="permissionList"
        v-loading="loading"
        row-key="id"
        :default-expand-all="expandAll"
        :tree-props="{ children: 'children', hasChildren: 'hasChildren' }"
        stripe
        @row-click="handleRowClick"
      >
        <el-table-column prop="name" label="名称" min-width="200">
          <template #default="{ row }">
            <el-icon v-if="row.icon" style="margin-right: 6px; vertical-align: middle">
              <component :is="row.icon" />
            </el-icon>
            {{ row.name }}
          </template>
        </el-table-column>
        <el-table-column prop="code" label="权限编码" width="200" />
        <el-table-column label="类型" width="100">
          <template #default="{ row }">
            <el-tag v-if="row.type === 0" type="info">菜单</el-tag>
            <el-tag v-else-if="row.type === 1" type="success">按钮</el-tag>
            <el-tag v-else-if="row.type === 2" type="warning">功能开关</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="module" label="模块" width="120" />
        <el-table-column prop="action" label="操作" width="100" />
        <el-table-column prop="sort" label="排序" width="70" />
        <el-table-column label="状态" width="80">
          <template #default="{ row }">
            <el-tag :type="row.status === 1 ? 'success' : 'danger'">
              {{ row.status === 1 ? '启用' : '禁用' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="200" fixed="right">
          <template #default="{ row }">
            <el-button v-permission="'system:tenant-permission:add'" type="primary" link size="small" @click.stop="openCreate(row.id)">新增子项</el-button>
            <el-button v-permission="'system:tenant-permission:edit'" type="primary" link size="small" @click.stop="openEdit(row)">编辑</el-button>
            <el-button v-permission="'system:tenant-permission:delete'" type="danger" link size="small" @click.stop="handleDelete(row)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </div>

    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑权限' : '新增权限'" width="650px" :close-on-click-modal="false">
      <el-form ref="formRef" :model="form" :rules="formRules" label-width="100px">
        <el-form-item label="上级权限">
          <el-cascader
            v-model="form.parentId"
            :options="permissionOptions"
            :props="{ value: 'id', label: 'name', emitPath: false, checkStrictly: true, expandTrigger: 'hover' }"
            clearable
            placeholder="留空视为顶级权限"
            style="width: 100%"
          />
        </el-form-item>
        <el-form-item label="名称" prop="name">
          <el-input v-model="form.name" placeholder="如：查看门店" />
        </el-form-item>
        <el-form-item label="权限编码" prop="code">
          <el-input v-model="form.code" placeholder="如：store:view" :disabled="isEdit" />
        </el-form-item>
        <el-form-item label="类型" prop="type">
          <el-radio-group v-model="form.type">
            <el-radio :value="0">菜单</el-radio>
            <el-radio :value="1">按钮</el-radio>
            <el-radio :value="2">功能开关</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="模块" prop="module">
          <el-input v-model="form.module" placeholder="如：store / feature" />
        </el-form-item>
        <el-form-item label="操作" v-if="form.type === 1">
          <el-input v-model="form.action" placeholder="如：view / create / edit / delete" />
        </el-form-item>
        <el-form-item label="路由地址" v-if="form.type === 0">
          <el-input v-model="form.path" placeholder="如：/tenant/stores" />
        </el-form-item>
        <el-form-item label="图标" v-if="form.type !== 1">
          <el-input v-model="form.icon" placeholder="图标名称" />
        </el-form-item>
        <el-form-item label="排序">
          <el-input-number v-model="form.sort" :min="0" :max="999" />
        </el-form-item>
        <el-form-item label="是否显示" v-if="form.type !== 1">
          <el-radio-group v-model="form.visible">
            <el-radio :value="1">显示</el-radio>
            <el-radio :value="0">隐藏</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="状态">
          <el-radio-group v-model="form.status">
            <el-radio :value="1">启用</el-radio>
            <el-radio :value="0">禁用</el-radio>
          </el-radio-group>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitLoading" @click="handleSubmit">确定</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import {
  getTenantPermissionTree,
  createTenantPermission,
  updateTenantPermission,
  deleteTenantPermission,
  syncTenantPermissions
} from '@/api/tenant-permission'

const loading = ref(false)
const submitLoading = ref(false)
const dialogVisible = ref(false)
const expandAll = ref(false)
const isEdit = ref(false)
const editId = ref(0)
const tableRef = ref()
const formRef = ref()

const permissionList = ref([])
const permissionOptionsRaw = ref([])

const query = reactive({ module: '' })

const form = reactive({
  parentId: null,
  name: '',
  code: '',
  type: 0,
  module: '',
  action: '',
  path: '',
  icon: '',
  sort: 0,
  visible: 1,
  status: 1
})

const formRules = {
  name: [{ required: true, message: '请输入名称', trigger: 'blur' }],
  code: [
    { required: true, message: '请输入权限编码', trigger: 'blur' },
    { pattern: /^[a-z][a-z0-9-]*:[a-z][a-z0-9-]*$/i, message: '格式应为 module:action', trigger: 'blur' }
  ],
  type: [{ required: true, message: '请选择类型', trigger: 'change' }],
  module: [{ required: true, message: '请输入模块', trigger: 'blur' }]
}

const moduleOptions = computed(() => {
  const set = new Set()
  const walk = (nodes) => {
    (nodes || []).forEach(n => {
      if (n.module) set.add(n.module)
      if (n.children) walk(n.children)
    })
  }
  walk(permissionOptionsRaw.value)
  return Array.from(set).sort()
})

const permissionOptions = computed(() => {
  const menus = filterMenuTree(permissionOptionsRaw.value || [])
  return [{ id: '0', name: '顶级权限' }, ...menus]
})

onMounted(async () => {
  await fetchData()
})

function filterMenuTree(nodes) {
  return (nodes || [])
    .filter(n => n.type === 0 || n.type === 2)
    .map(n => ({
      ...n,
      children: n.children ? filterMenuTree(n.children) : []
    }))
}

async function fetchData() {
  loading.value = true
  try {
    const res = await getTenantPermissionTree()
    permissionOptionsRaw.value = res.data || []
    permissionList.value = filterMenuTree(res.data || [])
  } finally {
    loading.value = false
  }
}

function search() { fetchData() }
function resetSearch() { query.module = ''; fetchData() }

function handleRowClick(row) {
  tableRef.value?.toggleRowExpansion(row)
}

function openCreate(parentId) {
  isEdit.value = false
  editId.value = 0
  form.parentId = parentId || null
  form.name = ''
  form.code = ''
  form.type = 0
  form.module = ''
  form.action = ''
  form.path = ''
  form.icon = ''
  form.sort = 0
  form.visible = 1
  form.status = 1
  dialogVisible.value = true
}

function openEdit(row) {
  isEdit.value = true
  editId.value = row.id
  form.parentId = row.parentId || null
  form.name = row.name
  form.code = row.code
  form.type = row.type
  form.module = row.module
  form.action = row.action || ''
  form.path = row.path || ''
  form.icon = row.icon || ''
  form.sort = row.sort
  form.visible = row.visible
  form.status = row.status
  dialogVisible.value = true
}

async function handleSubmit() {
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid) return

  submitLoading.value = true
  try {
    const data = {
      parentId: form.parentId || 0,
      name: form.name,
      code: form.code,
      type: form.type,
      module: form.module,
      action: form.action || null,
      path: form.path || null,
      icon: form.icon || null,
      sort: form.sort,
      visible: form.visible,
      status: form.status
    }
    if (isEdit.value) {
      await updateTenantPermission(editId.value, { id: editId.value, ...data })
      ElMessage.success('更新成功')
    } else {
      await createTenantPermission(data)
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
    await ElMessageBox.confirm(`确认删除权限 "${row.name}"？此操作将同时删除其下所有子项。`, '警告', { type: 'warning' })
    await deleteTenantPermission(row.id)
    ElMessage.success('删除成功')
    await fetchData()
  } catch {}
}

async function handleSync() {
  try {
    await ElMessageBox.confirm('将从代码中扫描 [TenantPermission] 特性并自动同步目录。已存在的项不会被覆盖。', '提示', { type: 'info' })
    loading.value = true
    const res = await syncTenantPermissions()
    ElMessage.success(res.message || '同步成功')
    await fetchData()
  } catch {} finally {
    loading.value = false
  }
}
</script>

<style scoped>
:deep(.el-table__row) {
  cursor: pointer;
}
</style>
