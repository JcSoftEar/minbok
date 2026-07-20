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
    path: '/pricing',
    name: 'Pricing',
    component: () => import('../views/pricing/index.vue'),
    meta: { title: '定价', noAuth: true }
  },
  {
    path: '/register',
    name: 'Register',
    component: () => import('../views/register/index.vue'),
    meta: { title: '注册', noAuth: true }
  },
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
        path: 'tenant/stores',
        name: 'TenantStores',
        component: () => import('../views/tenant/store/index.vue'),
        meta: { title: '门店管理', icon: 'Shop' }
      },
      {
        path: 'tenant/services/categories',
        name: 'ServiceCategories',
        component: () => import('../views/tenant/service/category.vue'),
        meta: { title: '服务分类', icon: 'Menu' }
      },
      {
        path: 'tenant/services/items',
        name: 'ServiceItems',
        component: () => import('../views/tenant/service/item.vue'),
        meta: { title: '服务项目', icon: 'ShoppingCart' }
      },
      {
        path: 'tenant/services/staff',
        name: 'Staff',
        component: () => import('../views/tenant/service/staff.vue'),
        meta: { title: '员工管理', icon: 'User' }
      },
      {
        path: 'tenant/services/schedule',
        name: 'Schedule',
        component: () => import('../views/tenant/service/schedule.vue'),
        meta: { title: '排班管理', icon: 'Calendar' }
      },
      {
        path: 'tenant/reservations',
        name: 'TenantReservations',
        component: () => import('../views/tenant/reservation/index.vue'),
        meta: { title: '预约管理', icon: 'Calendar' }
      },
      {
        path: 'tenant/customers',
        name: 'TenantCustomers',
        component: () => import('../views/tenant/customer/index.vue'),
        meta: { title: '客户管理', icon: 'User' }
      },
      {
        path: 'tenant/members',
        name: 'TenantMembers',
        component: () => import('../views/tenant/member/index.vue'),
        meta: { title: '会员管理', icon: 'Avatar' }
      },
      {
        path: 'tenant/member-levels',
        name: 'TenantMemberLevels',
        component: () => import('../views/tenant/member/level.vue'),
        meta: { title: '会员等级', icon: 'Medal' }
      },
      {
        path: 'tenant/cards',
        name: 'TenantCards',
        component: () => import('../views/tenant/card/index.vue'),
        meta: { title: '会员卡', icon: 'CreditCard' }
      },
      {
        path: 'tenant/users',
        name: 'TenantStaff',
        component: () => import('../views/tenant/user/index.vue'),
        meta: { title: '用户管理', icon: 'User' }
      },
      {
        path: 'tenant/roles',
        name: 'TenantRoles',
        component: () => import('../views/tenant/role/index.vue'),
        meta: { title: '角色管理', icon: 'Avatar' }
      },
      {
        path: 'tenant/settings',
        name: 'TenantSettings',
        component: () => import('../views/tenant/settings/index.vue'),
        meta: { title: '设置', icon: 'Tools' }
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
