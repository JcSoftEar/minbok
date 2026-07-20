export const pricingPlans = [
  {
    id: 'free',
    title: '免费版',
    subtitle: '基础经营工具',
    prices: { annual: 0, monthly: 0 },
    priceNote: '永久免费',
    features: [
      '客户管理（上限 50 人）',
      '在线预约（3 个服务项目）',
      '微信通知（基础提醒）',
      '数据看板（基础统计）'
    ],
    cta: { text: '免费注册', route: '/register' },
    recommended: false
  },
  {
    id: 'pro',
    title: '专业版',
    subtitle: '全功能 + 营销增长',
    badge: '最受欢迎',
    prices: { annual: 365, monthly: 59 },
    priceNote: '日均不到 ¥1',
    features: [
      '客户管理（无上限）',
      '在线预约（无限制服务项目）',
      '微信通知（完整通知链）',
      '会员卡与储值系统',
      '营销工具（优惠券、拼团、转介绍）',
      '数据看板（完整报表）',
      '优先客服支持'
    ],
    cta: { text: '免费试用 14 天', route: '/register?plan=pro' },
    recommended: true
  }
]

export const featureRows = [
  {
    category: '客户管理',
    items: [
      { name: '客户档案管理', free: '上限 50 人', pro: '✅ 无上限' },
      { name: '客户标签分组', free: '❌', pro: '✅' },
      { name: '客户消费记录', free: '✅', pro: '✅' },
      { name: '客户导入/导出', free: '❌', pro: '✅' }
    ]
  },
  {
    category: '预约管理',
    items: [
      { name: '在线预约', free: '✅ 3 个服务', pro: '✅ 无限制' },
      { name: '预约日历', free: '✅', pro: '✅' },
      { name: '预约提醒（微信）', free: '✅ 基础', pro: '✅ 完整通知' },
      { name: '多人排班', free: '❌', pro: '✅' },
      { name: '自动确认/取消', free: '❌', pro: '✅' }
    ]
  },
  {
    category: '会员体系',
    items: [
      { name: '会员卡创建', free: '❌', pro: '✅' },
      { name: '储值管理', free: '❌', pro: '✅' },
      { name: '积分系统', free: '❌', pro: '✅' },
      { name: '会员等级', free: '❌', pro: '✅' }
    ]
  },
  {
    category: '营销工具',
    items: [
      { name: '优惠券', free: '❌', pro: '✅ 无限创建' },
      { name: '拼团活动', free: '❌', pro: '✅' },
      { name: '转介绍裂变', free: '❌', pro: '✅' },
      { name: '短信营销', free: '❌', pro: '✅ 按量付费' }
    ]
  },
  {
    category: '数据报表',
    items: [
      { name: '经营看板', free: '✅ 基础', pro: '✅ 完整' },
      { name: '营收分析', free: '❌', pro: '✅' },
      { name: '客户画像分析', free: '❌', pro: '✅' },
      { name: '预约趋势分析', free: '❌', pro: '✅' }
    ]
  },
  {
    category: '店铺设置',
    items: [
      { name: '店铺装修', free: '✅ 基础', pro: '✅ 高级' },
      { name: '服务项目管理', free: '✅ 3 个', pro: '✅ 无限制' },
      { name: '营业时间设置', free: '✅', pro: '✅' },
      { name: '员工管理', free: '❌', pro: '✅ 上限 5 人' }
    ]
  },
  {
    category: '系统支持',
    items: [
      { name: '微信小程序', free: '✅', pro: '✅' },
      { name: 'PC 后台管理', free: '✅', pro: '✅' },
      { name: '数据导出', free: '❌', pro: '✅' },
      { name: 'API 接口', free: '❌', pro: '✅' }
    ]
  },
  {
    category: '客服支持',
    items: [
      { name: '在线帮助中心', free: '✅', pro: '✅' },
      { name: '在线客服', free: '❌', pro: '✅' },
      { name: '专属客户经理', free: '❌', pro: '✅' }
    ]
  }
]

export const faqItems = [
  {
    q: '免费版可以一直免费使用吗？',
    a: '是的！MinBok 免费版永久免费，不收取任何费用。您可以免费使用基础功能，零门槛开始经营。'
  },
  {
    q: '专业版有哪些付款方式？',
    a: '支持微信支付、支付宝、银行转账。年付享优惠价 ¥365/年（原价 ¥699/年），月付为 ¥59/月。'
  },
  {
    q: '购买专业版后不满意可以退款吗？',
    a: '我们提供 14 天无理由退款保证。购买后 14 天内，如果觉得不适合，可全额退款。'
  },
  {
    q: '免费版的数据升级到专业版后还在吗？',
    a: '所有数据完整保留，升级后功能自动解锁，无需任何迁移操作。'
  },
  {
    q: '专业版可以添加多个员工吗？',
    a: '专业版支持添加最多 5 名员工，每个员工可独立管理自己的预约和客户。'
  },
  {
    q: '我只需要预约功能，免费版够用吗？',
    a: '如果您服务项目不超过 3 个、客户在 50 人以内，免费版完全可以满足基础经营需求。'
  },
  {
    q: '专业版有使用人数限制吗？',
    a: '专业版无使用人数限制，您可以和您的员工一起使用。每个账号独立登录。'
  },
  {
    q: '如何从免费版升级到专业版？',
    a: '登录后台 → 设置 → 升级专业版 → 选择支付方式 → 完成支付即可。升级即时生效。'
  }
]