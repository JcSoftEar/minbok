import { createRouter, createWebHistory } from 'vue-router'

const routes = [
  {
    path: '/',
    name: 'Home',
    component: () => import('../views/home/index.vue'),
    meta: { title: '首页', noAuth: true }
  },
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
    path: '/register/success',
    name: 'RegisterSuccess',
    component: () => import('../views/register/success.vue'),
    meta: { title: '注册成功', noAuth: true }
  },
  {
    path: '/login',
    name: 'Login',
    component: () => import('../views/login/index.vue'),
    meta: { title: '登录', noAuth: true }
  },
  {
    path: '/book/:tenantId',
    name: 'PublicBooking',
    component: () => import('../views/public/book.vue'),
    meta: { title: '在线预约', noAuth: true }
  },
  {
    path: '/app',
    component: () => import('../layouts/AppLayout.vue'),
    redirect: '/app/dashboard',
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
        path: 'tenant/booking/rule',
        name: 'TenantBookingRule',
        component: () => import('../views/tenant/booking/rule.vue'),
        meta: { title: '预约设置', icon: 'Timer' }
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
        path: 'tenant/banners',
        name: 'TenantBanners',
        component: () => import('../views/tenant/banner/index.vue'),
        meta: { title: '轮播图管理', icon: 'PictureFilled' }
      },
      {
        path: 'profile',
        name: 'Profile',
        component: () => import('../views/profile/index.vue'),
        meta: { title: '个人中心', icon: 'UserFilled' }
      },
      // Admin routes
      {
        path: 'admin/schedule',
        name: 'AdminSchedule',
        component: () => import('../views/admin/schedule/index.vue'),
        meta: { title: '排班管理', icon: 'Calendar' }
      },
      {
        path: 'admin/report',
        name: 'AdminReport',
        component: () => import('../views/admin/report/index.vue'),
        meta: { title: '数据报表', icon: 'DataAnalysis' }
      },
      {
        path: 'admin/marketing',
        name: 'AdminMarketing',
        component: () => import('../views/admin/marketing/index.vue'),
        meta: { title: '营销工具', icon: 'Promotion' }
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

  if (token && (to.path === '/login' || to.path === '/register')) {
    next('/app/dashboard')
  } else if (to.meta.noAuth) {
    next()
  } else if (!token && to.path.startsWith('/app')) {
    next('/login')
  } else {
    next()
  }
})

export default router