<template>
  <el-sub-menu v-if="hasChildren" :index="item.path || item.id">
    <template #title>
      <el-icon v-if="item.icon"><component :is="item.icon" /></el-icon>
      <span>{{ item.name }}</span>
    </template>
    <SidebarMenuItem
      v-for="child in item.children"
      :key="child.path || child.id"
      :item="child"
    />
  </el-sub-menu>
  <el-menu-item v-else :index="item.path">
    <el-icon v-if="item.icon"><component :is="item.icon" /></el-icon>
    <template #title>{{ item.name }}</template>
  </el-menu-item>
</template>

<script setup>
import { computed } from 'vue'

const props = defineProps({
  item: { type: Object, required: true }
})

const hasChildren = computed(() => props.item.children?.length > 0)
</script>

<style scoped>
/* Active state for sub-menu items inherits from parent Sidebar deep selectors */
:deep(.el-menu-item.is-active) {
  background-color: #6366F1 !important;
  color: #fff !important;
}

:deep(.el-menu-item.is-active .el-icon) {
  color: #fff !important;
}
</style>
