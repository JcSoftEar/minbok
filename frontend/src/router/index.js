/**
 * ____________/\\\____        ______/\\\_        __/\\\\\\\\\\\\\\\_
 * __________/\\\\\____        __/\\\\\\\_        _\/////////////\\\_
 *  ________/\\\/\\\____        _\/////\\\_        ____________/\\\/__
 *   ______/\\\/\/\\\____        _____\/\\\_        __________/\\\/____
 *    ____/\\\/__\/\\\____        _____\/\\\_        ________/\\\/______
 *     __/\\\\\\\\\\\\\\\\_        _____\/\\\_        ______/\\\/________
 *      _\///////////\\\//__        _____\/\\\_        ____/\\\/__________
 *       ___________\/\\\____        _____\/\\\_        __/\\\/____________
 *        ___________\///_____        _____\///_         _\///______________
 *
 * @Author  : James YinG
 * @Email   : james@taogame.com
 * 业务：软件开发 | 功能定制 | Bug修复 | 项目部署
 * 专业接单，品质保障，欢迎合作！
 */

import { createRouter, createWebHistory } from 'vue-router'

const routes = [
  {
    path: '/login',
    name: 'Login',
    component: () => import('../views/login/index.vue'),
    meta: { title: '登录', noAuth: true }
  },
  {
    path: '/',
    component: () => import('../layouts/AppLayout.vue'),
    redirect: '/dashboard',
    children: [
      {
        path: 'dashboard',
        name: 'Dashboard',
        component: () => import('../views/dashboard/index.vue'),
        meta: { title: '首页', icon: 'HomeFilled' }
      },
      {
        path: 'system/users',
        name: 'Users',
        component: () => import('../views/system/user/index.vue'),
        meta: { title: '用户管理', icon: 'User', permission: 'system:user:query' }
      },
      {
        path: 'system/roles',
        name: 'Roles',
        component: () => import('../views/system/role/index.vue'),
        meta: { title: '角色管理', icon: 'Avatar', permission: 'system:role:query' }
      },
      {
        path: 'system/permissions',
        name: 'Permissions',
        component: () => import('../views/system/permission/index.vue'),
        meta: { title: '权限管理', icon: 'Lock', permission: 'system:permission:query' }
      },
      {
        path: 'system/tenant-permissions',
        name: 'TenantPermissions',
        component: () => import('../views/system/tenant-permission/index.vue'),
        meta: { title: '租户权限', icon: 'Lock', permission: 'system:tenant-permission:query' }
      },
      {
        path: 'system/settings',
        name: 'Settings',
        component: () => import('../views/system/settings/index.vue'),
        meta: { title: '系统设置', icon: 'Tools', permission: 'system:config:query' }
      },
      {
        path: 'system/notification',
        name: 'NotificationConfig',
        component: () => import('../views/system/config/notification.vue'),
        meta: { title: '通知配置', icon: 'Bell', permission: 'system:notification:query' }
      },
      {
        path: 'system/oss-config',
        name: 'OssConfig',
        component: () => import('../views/system/config/oss.vue'),
        meta: { title: '对象存储', icon: 'Upload', permission: 'system:oss:query' }
      },
      {
        path: 'system/tenant-approval',
        name: 'TenantApproval',
        component: () => import('../views/system/tenant-approval/index.vue'),
        meta: { title: '租户审批', icon: 'Finished', permission: 'system:tenant-approval:query' }
      },
      {
        path: 'system/tenants',
        name: 'Tenants',
        component: () => import('../views/system/tenant/index.vue'),
        meta: { title: '租户管理', icon: 'Avatar', permission: 'system:tenant:query' }
      },
      {
        path: 'system/tenant-users',
        name: 'TenantUsers',
        component: () => import('../views/system/tenant-user/index.vue'),
        meta: { title: '租户用户管理', icon: 'User', permission: 'system:tenant-user:query' }
      },
      {
        path: 'system/stores',
        name: 'Stores',
        component: () => import('../views/system/store/index.vue'),
        meta: { title: '门店管理', icon: 'Shop', permission: 'system:store:query' }
      },
      {
        path: 'system/features',
        name: 'Features',
        component: () => import('../views/system/feature/index.vue'),
        meta: { title: '功能模块管理', icon: 'Setting', permission: 'system:feature:query' }
      },
      {
        path: 'system/packages',
        name: 'Packages',
        component: () => import('../views/system/package/index.vue'),
        meta: { title: '套餐管理', icon: 'ShoppingCart', permission: 'system:package:query' }
      },
      {
        path: 'logs/operation',
        name: 'OperationLogs',
        component: () => import('../views/logs/operation/index.vue'),
        meta: { title: '操作日志', icon: 'Edit', permission: 'logs:operation:query' }
      },
      {
        path: 'logs/exception',
        name: 'ExceptionLogs',
        component: () => import('../views/logs/exception/index.vue'),
        meta: { title: '异常日志', icon: 'Warning', permission: 'logs:exception:query' }
      },
      {
        path: 'profile',
        name: 'Profile',
        component: () => import('../views/profile/index.vue'),
        meta: { title: '个人中心', icon: 'UserFilled' }
      }
    ]
  }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

router.beforeEach((to, _from, next) => {
  const token = localStorage.getItem('token')

  if (to.meta.noAuth) {
    next()
  } else if (!token) {
    next('/login')
  } else {
    next()
  }
})

export default router
