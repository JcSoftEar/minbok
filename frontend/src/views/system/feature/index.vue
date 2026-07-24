<template>
  <div>
    <div class="page-container">
      <el-alert title="功能模块管理" type="info" description="系统功能模块列表，由种子数据初始化，支持启用/禁用切换" show-icon :closable="false" style="margin-bottom: 16px" />

      <el-table :data="featureList" v-loading="loading" stripe>
        <el-table-column prop="code" label="功能编码" width="180" />
        <el-table-column prop="name" label="功能名称" width="180" />
        <el-table-column prop="description" label="描述" min-width="250" show-overflow-tooltip />
        <el-table-column prop="sort" label="排序" width="80" />
        <el-table-column label="状态" width="100">
          <template #default="{ row }">
            <el-switch
              v-model="row.status"
              :active-value="1"
              :inactive-value="0"
              :loading="row._statusLoading"
              @change="(val) => handleStatusChange(row, val)"
            />
          </template>
        </el-table-column>
      </el-table>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { getFeatureList, updateFeatureStatus } from '@/api/features'
import { ElMessage } from 'element-plus'

const loading = ref(false)
const featureList = ref([])

async function fetchData() {
  loading.value = true
  try {
    const res = await getFeatureList()
    featureList.value = (res.data || []).map(f => ({ ...f, _statusLoading: false }))
  } catch (e) {
    featureList.value = []
  } finally {
    loading.value = false
  }
}

async function handleStatusChange(row, val) {
  row._statusLoading = true
  try {
    await updateFeatureStatus(row.id, val)
    ElMessage.success(val === 1 ? '已启用' : '已禁用')
  } catch {
    row.status = val === 1 ? 0 : 1
  } finally {
    row._statusLoading = false
  }
}

onMounted(fetchData)
</script>