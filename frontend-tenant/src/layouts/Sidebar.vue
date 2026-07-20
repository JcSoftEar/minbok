<template>
  <el-menu
    :default-active="route.path"
    :collapse="appStore.sidebarCollapsed"
    :router="true"
    class="sidebar-menu"
  >
    <!-- 首页 - 始终显示 -->
    <el-menu-item index="/app/dashboard">
      <el-icon><HomeFilled /></el-icon>
      <template #title>首页</template>
    </el-menu-item>

    <!-- 动态菜单 - 根据权限加载 -->
    <template v-for="item in authStore.menus" :key="item.path">
      <SidebarMenuItem
        v-if="item.path !== '/app/dashboard'"
        :item="item"
      />
    </template>

    <!-- 个人中心 - 始终显示 -->
    <el-menu-item index="/app/profile">
      <el-icon><UserFilled /></el-icon>
      <template #title>个人中心</template>
    </el-menu-item>
  </el-menu>
</template>

<script setup>
import { useRoute } from 'vue-router'
import { useAppStore } from '../stores/app'
import { useAuthStore } from '../stores/auth'
import SidebarMenuItem from './SidebarMenuItem.vue'

const route = useRoute()
const appStore = useAppStore()
const authStore = useAuthStore()
</script>

<style scoped>
.sidebar-menu {
  height: 100%;
  border-right: none;
  overflow-y: auto;
  overflow-x: hidden;
}

/* Override Element Plus menu for brand color active state */
.sidebar-menu :deep(.el-menu-item) {
  margin: 2px 8px;
  border-radius: 8px;
  width: auto;
}

.sidebar-menu :deep(.el-menu-item:hover) {
  background-color: #F1F5F9 !important;
}

.sidebar-menu :deep(.el-menu-item.is-active) {
  background-color: #6366F1 !important;
  color: #fff !important;
}

.sidebar-menu :deep(.el-menu-item.is-active .el-icon) {
  color: #fff !important;
}

/* Sub-menu header */
.sidebar-menu :deep(.el-sub-menu__title) {
  margin: 2px 8px;
  border-radius: 8px;
  width: auto;
}

.sidebar-menu :deep(.el-sub-menu__title:hover) {
  background-color: #F1F5F9 !important;
}
</style>
