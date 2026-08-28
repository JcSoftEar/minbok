<template>
  <div>
    <div class="search-form">
      <el-form :model="query" :inline="true">
        <el-form-item label="门店">
          <el-select v-model="query.storeId" placeholder="全部门店" clearable style="width: 180px">
            <el-option v-for="s in stores" :key="s.id" :label="s.storeName" :value="s.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="标题">
          <el-input v-model="query.title" placeholder="标题搜索" clearable />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="search">查询</el-button>
          <el-button @click="resetSearch">重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <div class="page-container">
      <div class="table-actions">
        <el-button type="primary" @click="openCreate">新增轮播图</el-button>
      </div>

      <el-table :data="list" v-loading="loading" stripe style="width: 100%">
        <el-table-column prop="sort" label="排序" width="70" />
        <el-table-column prop="title" label="标题" min-width="140" />
        <el-table-column prop="subtitle" label="副标题" min-width="140">
          <template #default="{ row }">
            <span>{{ row.subtitle || '-' }}</span>
          </template>
        </el-table-column>
        <el-table-column label="类型" width="80">
          <template #default="{ row }">
            <el-tag :type="row.type === 1 ? 'primary' : 'info'" size="small">
              {{ row.type === 1 ? '图文' : '文字' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="门店" width="120">
          <template #default="{ row }">
            <span>{{ row.storeId ? storeNameMap[row.storeId] || '-' : '全部' }}</span>
          </template>
        </el-table-column>
        <el-table-column label="状态" width="80">
          <template #default="{ row }">
            <el-tag :type="row.status === 1 ? 'success' : 'danger'">{{ row.status === 1 ? '启用' : '禁用' }}</el-tag>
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

    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑轮播图' : '新增轮播图'" width="600px" :close-on-click-modal="false">
      <el-form ref="formRef" :model="form" :rules="formRules" label-width="100px">
        <el-form-item label="类型" prop="type">
          <el-radio-group v-model="form.type">
            <el-radio :value="0">纯文字</el-radio>
            <el-radio :value="1">图文</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="标题" prop="title">
          <el-input v-model="form.title" placeholder="标题" maxlength="200" />
        </el-form-item>
        <el-form-item label="副标题">
          <el-input v-model="form.subtitle" placeholder="副标题（可选）" maxlength="500" />
        </el-form-item>
        <el-form-item v-if="form.type === 1" label="图片 URL" prop="imageUrl">
          <el-input v-model="form.imageUrl" placeholder="图片链接地址" maxlength="500" />
        </el-form-item>
        <el-form-item label="跳转链接">
          <el-input v-model="form.link" placeholder="点击跳转链接（可选）" maxlength="500" />
        </el-form-item>
        <el-form-item label="所属门店">
          <el-select v-model="form.storeId" placeholder="全部门店" clearable>
            <el-option v-for="s in stores" :key="s.id" :label="s.storeName" :value="s.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="排序号" prop="sort">
          <el-input-number v-model="form.sort" :min="0" :max="9999" />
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
import { getBannerList, createBanner, updateBanner, deleteBanner } from '../../../api/banners'
import { getStoreList } from '../../../api/stores'

const loading = ref(false)
const list = ref([])
const total = ref(0)
const query = reactive({
  page: 1,
  pageSize: 20,
  storeId: null,
  title: ''
})

// Stores for filter
const stores = ref([])
const storeNameMap = ref({})

async function loadStores() {
  try {
    const res = await getStoreList({ page: 1, pageSize: 999 })
    stores.value = res.data || []
    stores.value.forEach(s => { storeNameMap.value[s.id] = s.storeName })
  } catch {}
}

async function fetchData() {
  loading.value = true
  try {
    const params = { page: query.page, pageSize: query.pageSize }
    if (query.storeId) params.storeId = query.storeId
    if (query.title) params.title = query.title
    const res = await getBannerList(params)
    list.value = res.data || []
    total.value = res.total || 0
  } catch {
    // handled by interceptor
  } finally {
    loading.value = false
  }
}

function search() {
  query.page = 1
  fetchData()
}

function resetSearch() {
  query.storeId = null
  query.title = ''
  query.page = 1
  fetchData()
}

// Dialog
const dialogVisible = ref(false)
const isEdit = ref(false)
const submitLoading = ref(false)
const formRef = ref(null)
const editId = ref(0)

const form = reactive({
  type: 0,
  title: '',
  subtitle: '',
  imageUrl: '',
  link: '',
  storeId: null,
  sort: 0
})

const formRules = {
  title: [{ required: true, message: '请输入标题', trigger: 'blur' }],
  type: [{ required: true, message: '请选择类型', trigger: 'change' }],
  imageUrl: [{ required: true, message: '请输入图片链接', trigger: 'blur' }]
}

function resetForm() {
  form.type = 0
  form.title = ''
  form.subtitle = ''
  form.imageUrl = ''
  form.link = ''
  form.storeId = null
  form.sort = 0
  editId.value = 0
}

function openCreate() {
  isEdit.value = false
  resetForm()
  dialogVisible.value = true
}

function openEdit(row) {
  isEdit.value = true
  editId.value = row.id
  form.type = row.type
  form.title = row.title
  form.subtitle = row.subtitle || ''
  form.imageUrl = row.imageUrl || ''
  form.link = row.link || ''
  form.storeId = row.storeId || null
  form.sort = row.sort
  dialogVisible.value = true
}

async function handleSubmit() {
  const valid = await formRef.value.validate().catch(() => false)
  if (!valid) return

  // type=0 (text) — imageUrl not required
  if (form.type === 0) {
    formRef.value.clearValidate('imageUrl')
  }

  submitLoading.value = true
  try {
    const data = {
      type: form.type,
      title: form.title,
      subtitle: form.subtitle || null,
      imageUrl: form.type === 1 ? form.imageUrl : null,
      link: form.link || null,
      storeId: form.storeId || null,
      sort: form.sort
    }
    if (isEdit.value) {
      await updateBanner(editId.value, data)
      ElMessage.success('更新成功')
    } else {
      await createBanner(data)
      ElMessage.success('创建成功')
    }
    dialogVisible.value = false
    await fetchData()
  } catch {
    // handled by interceptor
  } finally {
    submitLoading.value = false
  }
}

async function handleDelete(row) {
  try {
    await ElMessageBox.confirm(`确定删除轮播图「${row.title}」？`, '确认删除', { type: 'warning' })
  } catch {
    return
  }
  try {
    await deleteBanner(row.id)
    ElMessage.success('删除成功')
    await fetchData()
  } catch {}
}

onMounted(async () => {
  await loadStores()
  await fetchData()
})
</script>