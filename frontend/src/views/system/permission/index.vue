<template>
  <div>
    <div class="search-form">
      <el-form :model="query" :inline="true">
        <el-form-item label="菜单名称">
          <el-input v-model="query.keyword" placeholder="菜单名称" clearable />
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
        <el-button v-permission="'system:permission:add'" type="primary" @click="openCreate(0)">新增顶级菜单</el-button>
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
        <el-table-column prop="name" label="菜单名称" min-width="200">
          <template #default="{ row }">
            <el-icon v-if="row.icon" style="margin-right: 6px; vertical-align: middle">
              <component :is="row.icon" />
            </el-icon>
            {{ row.name }}
          </template>
        </el-table-column>
        <el-table-column prop="code" label="权限标识" width="180" />
        <el-table-column prop="sort" label="排序" width="70" />
        <el-table-column label="操作" width="200" fixed="right">
          <template #default="{ row }">
            <el-button v-permission="'system:permission:add'" type="primary" link size="small" @click="openCreate(row.id)">新增子菜单</el-button>
            <el-button v-permission="'system:permission:edit'" type="primary" link size="small" @click="openEdit(row)">编辑</el-button>
            <el-button v-permission="'system:permission:delete'" type="danger" link size="small" @click="handleDelete(row)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </div>

    <!-- Menu Edit Dialog -->
    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑菜单' : '新增菜单'" width="650px" :close-on-click-modal="false">
      <el-tabs v-model="activeTab">
        <!-- Tab 1: Basic Info -->
        <el-tab-pane label="基础信息" name="basic">
          <el-form ref="formRef" :model="form" :rules="formRules" label-width="100px" style="margin-top: 10px">
            <el-form-item label="上级菜单">
              <el-cascader
                v-model="form.parentId"
                :options="permissionOptions"
                :props="{ value: 'id', label: 'name', emitPath: false, checkStrictly: true, expandTrigger: 'hover' }"
                clearable
                placeholder="留空视为顶级菜单"
                style="width: 100%"
              />
            </el-form-item>
            <el-form-item label="菜单名称" prop="name">
              <el-input v-model="form.name" placeholder="菜单名称" />
            </el-form-item>
            <el-form-item label="权限标识" prop="code" v-if="!isEdit">
              <el-input v-model="form.code" placeholder="权限标识" />
            </el-form-item>
            <el-form-item label="路由地址">
              <el-input v-model="form.path" placeholder="路由地址" />
            </el-form-item>
            <el-form-item label="组件路径">
              <el-input v-model="form.component" placeholder="组件路径" />
            </el-form-item>
            <el-form-item label="图标">
              <el-input v-model="form.icon" placeholder="图标名称" />
            </el-form-item>
            <el-form-item label="排序">
              <el-input-number v-model="form.sort" :min="0" :max="999" />
            </el-form-item>
            <el-form-item label="是否显示">
              <el-radio-group v-model="form.visible">
                <el-radio :value="1">显示</el-radio>
                <el-radio :value="0">隐藏</el-radio>
              </el-radio-group>
            </el-form-item>
          </el-form>
        </el-tab-pane>

        <!-- Tab 2: Button Permissions (edit mode only) -->
        <el-tab-pane v-if="isEdit" label="按钮权限" name="buttons">
          <div class="button-section-header">
            <span class="button-section-tip">管理当前菜单下的按钮权限</span>
            <el-button type="primary" size="small" @click="openButtonCreate">新增按钮</el-button>
          </div>
          <el-table :data="buttonList" size="small" max-height="350" stripe v-loading="btnLoading" style="margin-top: 12px">
            <el-table-column prop="name" label="名称" min-width="120" />
            <el-table-column prop="code" label="标识" width="200" />
            <el-table-column prop="sort" label="排序" width="70" />
            <el-table-column label="操作" width="130">
              <template #default="{ row }">
                <el-button type="primary" link size="small" @click="openButtonEdit(row)">编辑</el-button>
                <el-button type="danger" link size="small" @click="handleButtonDelete(row)">删除</el-button>
              </template>
            </el-table-column>
          </el-table>
          <div v-if="!buttonList.length" class="button-empty">
            暂无按钮权限，点击「新增按钮」添加
          </div>
        </el-tab-pane>
      </el-tabs>

      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="submitLoading" @click="handleSubmit">确认</el-button>
      </template>
    </el-dialog>

    <!-- Button Form Sub-Dialog -->
    <el-dialog v-model="btnDialogVisible" :title="btnIsEdit ? '编辑按钮' : '新增按钮'" width="420px" :close-on-click-modal="false">
      <el-form ref="btnFormRef" :model="btnForm" :rules="btnFormRules" label-width="80px">
        <el-form-item label="名称" prop="name">
          <el-input v-model="btnForm.name" placeholder="按钮名称" />
        </el-form-item>
        <el-form-item label="标识" prop="code">
          <el-input v-model="btnForm.code" placeholder="权限标识，如 system:user:add" />
        </el-form-item>
        <el-form-item label="排序">
          <el-input-number v-model="btnForm.sort" :min="0" :max="999" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="btnDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="btnSubmitLoading" @click="handleButtonSubmit">确认</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { getPermissionTree, createPermission, updatePermission, deletePermission } from '../../../api/permissions'

const tableRef = ref(null)
const loading = ref(false)
const submitLoading = ref(false)
const permissionList = ref([])
const permissionOptionsRaw = ref([])
const expandAll = ref(false)

const dialogVisible = ref(false)
const isEdit = ref(false)
const editId = ref(0)
const formRef = ref(null)
const activeTab = ref('basic')

const query = reactive({
  keyword: ''
})

const form = reactive({
  parentId: null,
  name: '',
  code: '',
  type: 0,
  path: '',
  component: '',
  icon: '',
  sort: 0,
  visible: 1
})

const formRules = {
  name: [{ required: true, message: '请输入菜单名称', trigger: 'blur' }],
  code: [{ required: true, message: '请输入权限标识', trigger: 'blur' }]
}

// ---- Button permission management ----

const buttonList = ref([])
const btnLoading = ref(false)
const btnDialogVisible = ref(false)
const btnIsEdit = ref(false)
const btnEditId = ref(null)
const btnSubmitLoading = ref(false)
const btnFormRef = ref(null)
const btnForm = reactive({
  name: '',
  code: '',
  sort: 0
})
const btnFormRules = {
  name: [{ required: true, message: '请输入按钮名称', trigger: 'blur' }],
  code: [{ required: true, message: '请输入权限标识', trigger: 'blur' }]
}

// Prepend "顶级菜单" option, only show menu-type as parent options
const permissionOptions = computed(() => {
  const menus = filterMenuTree(permissionOptionsRaw.value || [])
  return [{ id: '0', name: '顶级菜单' }, ...menus]
})

onMounted(async () => {
  await fetchData()
})

// ---- Tree helpers ----

function filterMenuTree(nodes) {
  return (nodes || [])
    .filter(n => n.type === 0)
    .map(n => ({
      ...n,
      children: n.children ? filterMenuTree(n.children) : []
    }))
}

function findPermissionInTree(tree, id) {
  for (const node of tree) {
    if (node.id === id) return node
    if (node.children) {
      const found = findPermissionInTree(node.children, id)
      if (found) return found
    }
  }
  return null
}

// ---- Data fetching ----

async function fetchData() {
  loading.value = true
  try {
    const res = await getPermissionTree()
    // Keep full tree for cascader options
    permissionOptionsRaw.value = res.data || []
    // Only show menu-type in the table
    permissionList.value = filterMenuTree(res.data || [])
  } finally {
    loading.value = false
  }
}

function search() {
  fetchData()
}

function resetSearch() {
  query.keyword = ''
  fetchData()
}

function handleRowClick(row) {
  tableRef.value?.toggleRowExpansion(row)
}

// ---- Dialog open/close ----

async function openCreate(parentId) {
  isEdit.value = false
  editId.value = 0
  activeTab.value = 'basic'
  form.parentId = parentId || null
  form.name = ''
  form.code = ''
  form.type = 0
  form.path = ''
  form.component = ''
  form.icon = ''
  form.sort = 0
  form.visible = 1
  buttonList.value = []
  dialogVisible.value = true
}

async function openEdit(row) {
  isEdit.value = true
  editId.value = row.id
  activeTab.value = 'basic'
  form.parentId = row.parentId || null
  form.name = row.name
  form.code = row.code
  form.type = row.type
  form.path = row.path
  form.component = row.component
  form.icon = row.icon
  form.sort = row.sort
  form.visible = row.visible

  // Load button children for this menu
  const fullNode = findPermissionInTree(permissionOptionsRaw.value, row.id)
  buttonList.value = fullNode ? (fullNode.children || []).filter(c => c.type === 1) : []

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
      type: form.type,
      path: form.path,
      component: form.component,
      icon: form.icon,
      sort: form.sort,
      visible: form.visible
    }
    if (isEdit.value) {
      await updatePermission(editId.value, { id: editId.value, ...data })
      ElMessage.success('更新成功')
    } else {
      await createPermission({ ...data, code: form.code })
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
    await ElMessageBox.confirm(`确认删除菜单 "${row.name}"？此操作将同时删除其下所有子权限。`, '警告', { type: 'warning' })
    await deletePermission(row.id)
    ElMessage.success('删除成功')
    await fetchData()
  } catch {}
}

// ---- Button CRUD ----

function openButtonCreate() {
  btnIsEdit.value = false
  btnEditId.value = null
  btnForm.name = ''
  btnForm.code = ''
  btnForm.sort = 0
  btnDialogVisible.value = true
}

function openButtonEdit(row) {
  btnIsEdit.value = true
  btnEditId.value = row.id
  btnForm.name = row.name
  btnForm.code = row.code
  btnForm.sort = row.sort
  btnDialogVisible.value = true
}

async function handleButtonSubmit() {
  const valid = await btnFormRef.value.validate().catch(() => false)
  if (!valid) return

  btnSubmitLoading.value = true
  try {
    if (btnIsEdit.value) {
      await updatePermission(btnEditId.value, {
        id: btnEditId.value,
        name: btnForm.name,
        code: btnForm.code,
        sort: btnForm.sort,
        type: 1,
        parentId: editId.value
      })
      ElMessage.success('按钮更新成功')
    } else {
      await createPermission({
        name: btnForm.name,
        code: btnForm.code,
        sort: btnForm.sort,
        type: 1,
        parentId: editId.value,
        visible: 0
      })
      ElMessage.success('按钮创建成功')
    }
    btnDialogVisible.value = false
    // Refresh data and re-populate button list
    await fetchData()
    const root = findPermissionInTree(permissionOptionsRaw.value, editId.value)
    if (root) {
      buttonList.value = (root.children || []).filter(c => c.type === 1)
    }
  } finally {
    btnSubmitLoading.value = false
  }
}

async function handleButtonDelete(row) {
  try {
    await ElMessageBox.confirm(`确认删除按钮 "${row.name}"？`, '警告', { type: 'warning' })
    await deletePermission(row.id)
    ElMessage.success('删除成功')
    await fetchData()
    const root = findPermissionInTree(permissionOptionsRaw.value, editId.value)
    if (root) {
      buttonList.value = (root.children || []).filter(c => c.type === 1)
    }
  } catch {}
}
</script>

<style scoped>
.button-section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.button-section-tip {
  font-size: 13px;
  color: #64748B;
}

.button-empty {
  text-align: center;
  padding: 32px 0;
  font-size: 13px;
  color: #94A3B8;
}

/* Row click cursor */
:deep(.el-table__row) {
  cursor: pointer;
}
</style>
