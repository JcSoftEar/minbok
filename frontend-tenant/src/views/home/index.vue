<template>
  <div class="home-page">
    <!-- Navbar -->
    <header class="navbar" :class="{ 'navbar-scrolled': scrolled }">
      <div class="container nav-inner">
        <span class="logo">MinBok</span>
        <div class="nav-links">
          <a href="#packages" class="nav-link">套餐</a>
          <a href="#features" class="nav-link">功能</a>
          <a href="#reviews" class="nav-link">评价</a>
          <a href="#faq" class="nav-link">帮助</a>
        </div>
        <div class="nav-actions">
          <el-button class="nav-btn-login" @click="$router.push('/login')">登录</el-button>
          <el-button type="primary" class="nav-btn-register" @click="$router.push('/register')">免费注册</el-button>
        </div>
      </div>
    </header>

    <!-- Hero -->
    <section class="hero">
      <div class="hero-bg">
        <div class="hero-glow hero-glow-1"></div>
        <div class="hero-glow hero-glow-2"></div>
      </div>
      <div class="container hero-content">
        <div class="hero-text">
          <h1 class="hero-title">
            <span class="hero-title-line">让每位手艺人</span>
            <span class="hero-title-gradient">拥有自己的预约系统</span>
          </h1>
          <p class="hero-desc">
            免费注册即用，支持微信预约、客户管理、会员卡，一年省下&yen;12,000
          </p>
          <div class="hero-actions">
            <el-button type="primary" size="large" class="btn-primary-lg" @click="$router.push('/register')">
              免费注册
              <el-icon class="btn-icon-right"><ArrowRight /></el-icon>
            </el-button>
            <el-button size="large" class="btn-outline-lg" @click="$router.push('/login')">登录</el-button>
          </div>
          <div class="hero-stats">
            <span class="hero-stat">已服务 <strong>1000+</strong> 手艺人</span>
            <span class="hero-stat-dot"></span>
            <span class="hero-stat">累计预约 <strong>50,000+</strong> 次</span>
          </div>
        </div>
        <div class="hero-mockup">
          <div class="mockup-frame">
            <div class="mockup-header">
              <div class="mockup-dots">
                <span class="mockup-dot dot-red"></span>
                <span class="mockup-dot dot-yellow"></span>
                <span class="mockup-dot dot-green"></span>
              </div>
              <div class="mockup-url-bar">
                <span class="mockup-url-icon">🔒</span>
                <span>仪表板 · MinBok</span>
              </div>
            </div>
            <div class="mockup-body">
              <div class="mockup-sidebar">
                <div class="mockup-sidebar-item active"></div>
                <div class="mockup-sidebar-item"></div>
                <div class="mockup-sidebar-item"></div>
                <div class="mockup-sidebar-item"></div>
              </div>
              <div class="mockup-main">
                <div class="mockup-toolbar">
                  <div class="mockup-toolbar-title">预约看板</div>
                  <div class="mockup-toolbar-actions">
                    <span class="mockup-toolbar-btn"></span>
                    <span class="mockup-toolbar-btn"></span>
                  </div>
                </div>
                <div class="mockup-calendar">
                  <div class="mockup-cal-header">
                    <span>一</span><span>二</span><span>三</span><span>四</span><span>五</span><span>六</span><span>日</span>
                  </div>
                  <div class="mockup-cal-body">
                    <div class="mockup-cal-row">
                      <span></span><span></span><span></span><span></span><span></span><span class="cal-day cal-today">1</span><span class="cal-day">2</span>
                    </div>
                    <div class="mockup-cal-row">
                      <span class="cal-day">3</span><span class="cal-day">4</span><span class="cal-day">5</span><span class="cal-day cal-has-event">6</span><span class="cal-day">7</span><span class="cal-day">8</span><span class="cal-day">9</span>
                    </div>
                    <div class="mockup-cal-row">
                      <span class="cal-day">10</span><span class="cal-day cal-has-event">11</span><span class="cal-day">12</span><span class="cal-day">13</span><span class="cal-day">14</span><span class="cal-day">15</span><span class="cal-day">16</span>
                    </div>
                    <div class="mockup-cal-row">
                      <span class="cal-day">17</span><span class="cal-day">18</span><span class="cal-day cal-has-event">19</span><span class="cal-day">20</span><span class="cal-day">21</span><span class="cal-day">22</span><span class="cal-day">23</span>
                    </div>
                    <div class="mockup-cal-row">
                      <span class="cal-day">24</span><span class="cal-day">25</span><span class="cal-day">26</span><span class="cal-day">27</span><span class="cal-day">28</span><span class="cal-day">29</span><span class="cal-day">30</span>
                    </div>
                  </div>
                </div>
                <div class="mockup-list">
                  <div class="mockup-list-item">
                    <div class="mockup-list-dot" style="background: #6366f1;"></div>
                    <div class="mockup-list-info">
                      <div class="mockup-list-name">剪发 · 张师傅</div>
                      <div class="mockup-list-time">14:00 - 15:00</div>
                    </div>
                  </div>
                  <div class="mockup-list-item">
                    <div class="mockup-list-dot" style="background: #f59e0b;"></div>
                    <div class="mockup-list-info">
                      <div class="mockup-list-name">染发 · 李女士</div>
                      <div class="mockup-list-time">15:30 - 17:00</div>
                    </div>
                  </div>
                  <div class="mockup-list-item">
                    <div class="mockup-list-dot" style="background: #10b981;"></div>
                    <div class="mockup-list-info">
                      <div class="mockup-list-name">护理 · 王先生</div>
                      <div class="mockup-list-time">17:30 - 18:30</div>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </section>

    <!-- Pricing -->
    <section id="packages" class="section section-pricing">
      <div class="container">
        <div class="section-header">
          <h2 class="section-title">简单透明的定价</h2>
          <p class="section-desc">按需选择，随时升级</p>
        </div>
        <div v-if="loading" class="loading-state">
          <span class="loading-text">加载中...</span>
        </div>
        <div v-else class="pricing-row">
          <div
            v-for="pkg in packages"
            :key="pkg.id"
            class="pricing-card"
            :class="{ 'pricing-card-rec': pkg.recommended }"
          >
            <div v-if="pkg.badge" class="pricing-badge">{{ pkg.badge }}</div>
            <div class="pricing-card-header">
              <h3 class="pricing-name">{{ pkg.name }}</h3>
              <p class="pricing-subtitle">{{ pkg.subtitle }}</p>
            </div>
            <div class="pricing-price">
              <span class="pricing-symbol">¥</span>
              <span class="pricing-amount">{{ pkg.price > 0 ? pkg.price : 0 }}</span>
              <span class="pricing-period">/年</span>
            </div>
            <p class="pricing-note">{{ pkg.priceNote }}</p>
            <el-button
              :type="pkg.recommended ? 'primary' : 'default'"
              size="large"
              class="pricing-btn"
              :class="{ 'pricing-btn-ghost': !pkg.recommended }"
              @click="goRegister(pkg.level)"
            >
              {{ pkg.ctaText }}
            </el-button>
            <ul class="pricing-features">
              <li v-for="f in pkg.featureList" :key="f">
                <el-icon class="feat-check"><Check /></el-icon>
                {{ f }}
              </li>
            </ul>
            <div class="pricing-perm">
              <span>{{ pkg.permissionCount }}+ 项功能权限</span>
            </div>
          </div>
        </div>
      </div>
    </section>

    <!-- Features -->
    <section id="features" class="section section-features">
      <div class="container">
        <div class="section-header">
          <h2 class="section-title">强大而简约的功能</h2>
          <p class="section-desc">覆盖经营全链路，让生意更简单</p>
        </div>
        <div class="feature-grid">
          <div v-for="(feat, i) in features" :key="i" class="feature-card">
            <div class="feature-icon" :style="{ background: feat.iconBg }">
              <el-icon class="feature-svg"><component :is="feat.iconComponent" /></el-icon>
            </div>
            <h3 class="feature-title">{{ feat.title }}</h3>
            <p class="feature-desc">{{ feat.desc }}</p>
          </div>
        </div>
      </div>
    </section>

    <!-- Reviews -->
    <section id="reviews" class="section section-reviews">
      <div class="container">
        <div class="section-header">
          <h2 class="section-title">手艺人们都在用</h2>
          <p class="section-desc">听听真实用户怎么说</p>
        </div>
        <div class="review-grid">
          <div v-for="(r, i) in reviews" :key="i" class="review-card">
            <div class="review-stars">
              <el-icon v-for="s in 5" :key="s" class="star-icon"><StarFilled /></el-icon>
            </div>
            <p class="review-text">{{ r.text }}</p>
            <div class="review-author">
              <div class="review-avatar">{{ r.avatar }}</div>
              <div>
                <div class="review-name">{{ r.name }}</div>
                <div class="review-role">{{ r.role }}</div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </section>

    <!-- FAQ -->
    <section id="faq" class="section section-faq">
      <div class="container">
        <div class="section-header">
          <h2 class="section-title">常见问题</h2>
          <p class="section-desc">你想知道的，都在这里</p>
        </div>
        <div class="faq-grid">
          <div class="faq-col">
            <div
              v-for="(item, i) in faqLeft"
              :key="i"
              class="faq-item"
              :class="{ 'faq-active': activeFaq === 'l' + i }"
              @click="toggleFaq('l' + i)"
            >
              <div class="faq-q">
                <span>{{ item.q }}</span>
                <el-icon class="faq-chevron"><ArrowDown /></el-icon>
              </div>
              <div class="faq-a" :class="{ 'faq-a-open': activeFaq === 'l' + i }">
                <p>{{ item.a }}</p>
              </div>
            </div>
          </div>
          <div class="faq-col">
            <div
              v-for="(item, i) in faqRight"
              :key="i"
              class="faq-item"
              :class="{ 'faq-active': activeFaq === 'r' + i }"
              @click="toggleFaq('r' + i)"
            >
              <div class="faq-q">
                <span>{{ item.q }}</span>
                <el-icon class="faq-chevron"><ArrowDown /></el-icon>
              </div>
              <div class="faq-a" :class="{ 'faq-a-open': activeFaq === 'r' + i }">
                <p>{{ item.a }}</p>
              </div>
            </div>
          </div>
        </div>
      </div>
    </section>

    <!-- Bottom CTA -->
    <section class="section-cta">
      <div class="container">
        <div class="cta-inner">
          <h2 class="cta-title">开始你的生意，从敏博开始</h2>
          <p class="cta-desc">永久免费版可用，无需信用卡</p>
          <el-button type="primary" size="large" class="btn-cta-final" @click="$router.push('/register')">
            免费注册
            <el-icon class="btn-icon-right"><ArrowRight /></el-icon>
          </el-button>
        </div>
      </div>
    </section>

    <!-- Footer -->
    <footer class="footer">
      <div class="container">
        <div class="footer-inner">
          <div class="footer-brand">
            <span class="footer-logo">MinBok</span>
            <p class="footer-tagline">让每位手艺人拥有自己的预约系统</p>
          </div>
          <div class="footer-links">
            <div class="footer-col">
              <h4>产品</h4>
              <a href="#packages">套餐</a>
              <a href="#features">功能</a>
            </div>
            <div class="footer-col">
              <h4>支持</h4>
              <a href="#faq">常见问题</a>
              <a href="mailto:support@minbok.com">联系我们</a>
            </div>
            <div class="footer-col">
              <h4>法律</h4>
              <a href="#">隐私政策</a>
              <a href="#">服务条款</a>
            </div>
          </div>
        </div>
        <div class="footer-bottom">
          &copy; {{ year }} MinBok. All rights reserved.
        </div>
      </div>
    </footer>
  </div>
</template>

<script setup>
import { ref, onMounted, onUnmounted } from 'vue'
import { useRouter } from 'vue-router'
import { getPublicPackages } from '../../api/packages'
import {
  ArrowRight, Check, StarFilled, ArrowDown,
  Calendar, User, CreditCard, DataAnalysis, Promotion, Clock
} from '@element-plus/icons-vue'

const router = useRouter()
const year = ref(new Date().getFullYear())
const scrolled = ref(false)
const loading = ref(true)
const packages = ref([])
const activeFaq = ref(null)

const features = [
  { iconComponent: Calendar, iconBg: 'linear-gradient(135deg, #6366f1, #8b5cf6)', title: '预约管理', desc: '智能在线预约系统，24小时自动接单，排班管理避免冲突，预约提醒减少爽约' },
  { iconComponent: User, iconBg: 'linear-gradient(135deg, #f59e0b, #ef4444)', title: '客户经营', desc: '完善客户档案，消费记录一目了然，精准营销触达，提升复购率与客单价' },
  { iconComponent: CreditCard, iconBg: 'linear-gradient(135deg, #06b6d4, #3b82f6)', title: '会员体系', desc: '会员等级、储值卡、次卡/套餐卡，锁定长期客户，让客户主动回头' },
  { iconComponent: DataAnalysis, iconBg: 'linear-gradient(135deg, #10b981, #059669)', title: '数据报表', desc: '经营数据总览，员工业绩统计，服务项目分析，用数据驱动经营决策' },
  { iconComponent: Promotion, iconBg: 'linear-gradient(135deg, #ec4899, #f43f5e)', title: '营销工具', desc: '优惠券、满减活动、新客立减，多种营销玩法助力门店拉新促活' },
  { iconComponent: Clock, iconBg: 'linear-gradient(135deg, #8b5cf6, #6366f1)', title: '排班管理', desc: '灵活的排班工具，支持按周/月排班，员工换班申请，避免时间冲突' }
]

const reviews = [
  { text: '从美团转到 MinBok，客户终于归我自己了！现在每次剪完发都能约下次，回头客多了不少。', name: '张师傅', role: '美发师 · 北京', avatar: '张' },
  { text: '一年省下 ¥12,000，功能该有的都有，私教排课太方便了，学员自己就能约时间。', name: '李教练', role: '健身私教 · 上海', avatar: '李' },
  { text: '以前用微信接单乱七八糟的，现在客户自己约，系统自动提醒，省心多了。', name: '小王', role: '美甲师 · 深圳', avatar: '王' },
  { text: '次卡功能太实用了，家长直接在线买课时包，不用再手动记账，节省了大量时间。', name: '陈老师', role: '钢琴家教 · 广州', avatar: '陈' }
]

const faqItems = [
  { q: '免费版可以一直免费使用吗？', a: '是的！MinBok 免费版永久免费，不收取任何费用。您可以免费使用基础功能，零门槛开始经营。' },
  { q: '各套餐有哪些付款方式？', a: '支持微信支付、支付宝、银行转账。所有套餐均为年付价格，一次性支付全年费用。' },
  { q: '购买套餐后不满意可以退款吗？', a: '我们提供 14 天无理由退款保证。购买后 14 天内，如果觉得不适合，可全额退款。' },
  { q: '免费版的数据升级到更高套餐后还在吗？', a: '所有数据完整保留，升级后功能自动解锁，无需任何迁移操作。' },
  { q: '不同套餐之间可以互相升级吗？', a: '可以。您可以在后台设置中随时升级到更高套餐，按差价补足即可，即时生效。' },
  { q: '企业版支持私有部署吗？', a: '企业版支持私有部署方案，详情请联系销售团队获取定制化报价。' },
  { q: '套餐有使用人数限制吗？', a: '各套餐的员工数量上限不同：免费版 5 人、基础版 20 人、标准版 50 人、商务版 200 人、企业版不限。每个账号独立登录。' },
  { q: '如何从当前套餐升级？', a: '登录后台 → 设置 → 套餐管理 → 选择目标套餐 → 完成支付即可。升级即时生效。' }
]

const faqLeft = ref(faqItems.slice(0, 4))
const faqRight = ref(faqItems.slice(4))

const planMeta = [
  { level: 0, badge: '推荐', recommended: true, subtitle: '基础经营工具', priceNote: '永久免费', ctaText: '免费注册' },
  { level: 1, badge: '', recommended: false, subtitle: '适合小型店铺', priceNote: '仅 ¥99/年', ctaText: '立即购买' },
  { level: 2, badge: '最受欢迎', recommended: true, subtitle: '适合中型连锁', priceNote: '仅 ¥199/年', ctaText: '立即购买' },
  { level: 3, badge: '', recommended: false, subtitle: '适合大型连锁', priceNote: '仅 ¥399/年', ctaText: '立即购买' },
  { level: 4, badge: '', recommended: false, subtitle: '适合集团客户', priceNote: '仅 ¥599/年', ctaText: '联系销售' }
]

const defaultFeatures = {
  0: ['基础预约服务', '客户管理', '员工管理', '门店管理', '服务分类/项目', '排班功能'],
  1: ['免费版全部功能', '服务项目完整管理', '员工管理', '排班管理', '最多 3 个门店', '最多 20 名员工'],
  2: ['基础版全部功能', '预约完整管理', '客户完整管理', '门店管理', '员工完整管理', '数据报表', '最多 10 个门店', '最多 50 名员工'],
  3: ['标准版全部功能', '会员管理', '会员卡', '门店完整管理', '多门店功能', '最多 50 个门店', '最多 200 名员工'],
  4: ['商务版全部功能', '营销活动管理', '门店不限', '专属客服', '定制开发', '私有部署可选']
}

function mapPackages(apiData) {
  return apiData.map((p) => {
    const meta = planMeta[p.level] || planMeta[0]
    return {
      ...p,
      ...meta,
      featureList: p.featureList && p.featureList.length > 0
        ? p.featureList
        : defaultFeatures[p.level] || defaultFeatures[0]
    }
  })
}

async function fetchPackages() {
  try {
    const res = await getPublicPackages()
    if (res.code === 200 && res.data) {
      packages.value = mapPackages(res.data)
    } else {
      throw new Error('API returned error')
    }
  } catch {
    packages.value = mapPackages([
      { id: 1, level: 0, name: '免费版', price: 0, maxStaff: 5, maxStores: 1, maxServices: 10, permissionCount: 20, featureList: [] },
      { id: 2, level: 1, name: '基础版', price: 99, maxStaff: 20, maxStores: 3, maxServices: 30, permissionCount: 40, featureList: [] },
      { id: 3, level: 2, name: '标准版', price: 199, maxStaff: 50, maxStores: 10, maxServices: 100, permissionCount: 60, featureList: [] },
      { id: 4, level: 3, name: '商务版', price: 399, maxStaff: 200, maxStores: 50, maxServices: 200, permissionCount: 80, featureList: [] },
      { id: 5, level: 4, name: '企业版', price: 599, maxStaff: 99999, maxStores: 99999, maxServices: 99999, permissionCount: 100, featureList: [] }
    ])
  } finally {
    loading.value = false
  }
}

function goRegister(level) {
  const planNames = ['free', 'basic', 'standard', 'business', 'enterprise']
  const plan = planNames[level] || 'free'
  router.push(plan === 'free' ? '/register' : `/register?plan=${plan}`)
}

function toggleFaq(key) {
  activeFaq.value = activeFaq.value === key ? null : key
}

function handleScroll() {
  scrolled.value = window.scrollY > 40
}

onMounted(() => {
  fetchPackages()
  window.addEventListener('scroll', handleScroll)
})

onUnmounted(() => {
  window.removeEventListener('scroll', handleScroll)
})
</script>

<style scoped>
/* ===== Reset ===== */
.home-page {
  font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', 'PingFang SC', 'Hiragino Sans GB', 'Microsoft YaHei', sans-serif;
  color: #1e293b;
  background: #fff;
  overflow-x: hidden;
}

.container {
  max-width: 1200px;
  margin: 0 auto;
  padding: 0 24px;
}

.section {
  padding: 100px 0;
}

.section-header {
  text-align: center;
  margin-bottom: 60px;
}

.section-title {
  font-size: 36px;
  font-weight: 800;
  color: #0f172a;
  margin: 0 0 12px;
  letter-spacing: -0.5px;
}

.section-desc {
  font-size: 16px;
  color: #64748b;
  margin: 0;
}

/* ===== Navbar ===== */
.navbar {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  z-index: 1000;
  height: 64px;
  display: flex;
  align-items: center;
  background: rgba(255, 255, 255, 0.6);
  backdrop-filter: blur(20px);
  -webkit-backdrop-filter: blur(20px);
  border-bottom: 1px solid transparent;
  transition: border-color 0.3s, box-shadow 0.3s;
}

.navbar-scrolled {
  border-bottom: 1px solid rgba(0, 0, 0, 0.06);
  box-shadow: 0 1px 12px rgba(0, 0, 0, 0.04);
}

.nav-inner {
  display: flex;
  align-items: center;
  justify-content: space-between;
  width: 100%;
  height: 100%;
}

.logo {
  font-size: 22px;
  font-weight: 800;
  background: linear-gradient(135deg, #6366f1, #8b5cf6);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
  cursor: default;
}

.nav-links {
  display: flex;
  gap: 32px;
}

.nav-link {
  color: #475569;
  text-decoration: none;
  font-size: 14px;
  font-weight: 500;
  transition: color 0.2s;
}

.nav-link:hover {
  color: #6366f1;
}

.nav-actions {
  display: flex;
  gap: 10px;
  align-items: center;
}

.nav-actions :deep(.nav-btn-login) {
  background: transparent !important;
  border: 1.5px solid #e2e8f0 !important;
  color: #475569 !important;
  font-weight: 600;
  border-radius: 8px;
  padding: 8px 20px;
  font-size: 14px;
}

.nav-actions :deep(.nav-btn-login:hover) {
  border-color: #6366f1 !important;
  color: #6366f1 !important;
}

.nav-actions :deep(.nav-btn-register) {
  background: #6366f1 !important;
  border: none !important;
  color: #fff !important;
  font-weight: 600;
  border-radius: 8px;
  padding: 8px 20px;
  font-size: 14px;
}

.nav-actions :deep(.nav-btn-register:hover) {
  background: #4f46e5 !important;
}

/* ===== Hero ===== */
.hero {
  position: relative;
  min-height: 88vh;
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 100px 0 60px;
  overflow: hidden;
  background: linear-gradient(180deg, #f5f3ff 0%, #ede9fe 30%, #faf5ff 60%, #fff 100%);
}

.hero-bg {
  position: absolute;
  inset: 0;
  pointer-events: none;
  overflow: hidden;
}

.hero-glow {
  position: absolute;
  border-radius: 50%;
  filter: blur(100px);
  opacity: 0.4;
}

.hero-glow-1 {
  width: 600px;
  height: 600px;
  background: #a78bfa;
  top: -200px;
  right: -150px;
}

.hero-glow-2 {
  width: 500px;
  height: 500px;
  background: #818cf8;
  bottom: -200px;
  left: -150px;
}

.hero-content {
  position: relative;
  z-index: 1;
  display: flex;
  align-items: center;
  gap: 60px;
}

.hero-text {
  flex: 1;
  max-width: 520px;
  text-align: center;
}

.hero-title {
  margin: 0 0 24px;
  font-size: 52px;
  font-weight: 800;
  line-height: 1.2;
  letter-spacing: -1px;
}

.hero-title-line {
  display: block;
  color: #0f172a;
}

.hero-title-gradient {
  display: block;
  background: linear-gradient(135deg, #6366f1, #8b5cf6, #a78bfa);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
}

.hero-desc {
  font-size: 18px;
  color: #64748b;
  max-width: 600px;
  margin: 0 auto 36px;
  line-height: 1.7;
}

.hero-actions {
  display: flex;
  justify-content: center;
  gap: 16px;
  margin-bottom: 48px;
}

.hero-actions :deep(.btn-primary-lg) {
  background: #6366f1 !important;
  border: none !important;
  color: #fff !important;
  font-weight: 600;
  padding: 14px 36px;
  font-size: 16px;
  border-radius: 10px;
  transition: transform 0.2s, box-shadow 0.2s !important;
}

.hero-actions :deep(.btn-primary-lg:hover) {
  background: #4f46e5 !important;
  transform: translateY(-2px);
  box-shadow: 0 8px 30px rgba(99, 102, 241, 0.3) !important;
}

.btn-icon-right {
  margin-left: 6px;
}

.hero-actions :deep(.btn-outline-lg) {
  background: #fff !important;
  border: 1.5px solid #e2e8f0 !important;
  color: #475569 !important;
  font-weight: 600;
  padding: 14px 36px;
  font-size: 16px;
  border-radius: 10px;
  transition: border-color 0.2s, color 0.2s !important;
}

.hero-actions :deep(.btn-outline-lg:hover) {
  border-color: #6366f1 !important;
  color: #6366f1 !important;
}

.hero-stats {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 16px;
  font-size: 15px;
  color: #64748b;
}

.hero-stat strong {
  color: #6366f1;
  font-weight: 700;
}

.hero-stat-dot {
  width: 4px;
  height: 4px;
  border-radius: 50%;
  background: #cbd5e1;
}

/* ===== Hero Mockup ===== */
.hero-mockup {
  flex: 1;
  min-width: 0;
  perspective: 1000px;
}

.mockup-frame {
  background: #fff;
  border-radius: 12px;
  overflow: hidden;
  box-shadow:
    0 4px 6px -1px rgba(0, 0, 0, 0.06),
    0 12px 24px -4px rgba(0, 0, 0, 0.08),
    0 0 0 1px rgba(0, 0, 0, 0.04);
  transform: rotateY(-2deg) rotateX(2deg);
  transition: transform 0.4s ease;
}

.mockup-frame:hover {
  transform: rotateY(0deg) rotateX(0deg);
}

.mockup-header {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 10px 16px;
  background: #f1f5f9;
  border-bottom: 1px solid #e2e8f0;
}

.mockup-dots {
  display: flex;
  gap: 6px;
  flex-shrink: 0;
}

.mockup-dot {
  width: 10px;
  height: 10px;
  border-radius: 50%;
}

.dot-red { background: #ef4444; }
.dot-yellow { background: #f59e0b; }
.dot-green { background: #22c55e; }

.mockup-url-bar {
  flex: 1;
  display: flex;
  align-items: center;
  gap: 6px;
  padding: 4px 12px;
  background: #fff;
  border-radius: 6px;
  font-size: 11px;
  color: #94a3b8;
  border: 1px solid #e2e8f0;
}

.mockup-url-icon {
  font-size: 10px;
}

.mockup-body {
  display: flex;
  height: 320px;
}

.mockup-sidebar {
  width: 48px;
  flex-shrink: 0;
  background: #f8fafc;
  padding: 12px 8px;
  display: flex;
  flex-direction: column;
  gap: 8px;
  border-right: 1px solid #f1f5f9;
}

.mockup-sidebar-item {
  height: 28px;
  border-radius: 6px;
  background: #e2e8f0;
  transition: background 0.2s;
}

.mockup-sidebar-item.active {
  background: #6366f1;
}

.mockup-sidebar-item:not(.active) {
  background: #e2e8f0;
  opacity: 0.5;
}

.mockup-main {
  flex: 1;
  display: flex;
  flex-direction: column;
  padding: 16px;
  gap: 12px;
  overflow: hidden;
}

.mockup-toolbar {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.mockup-toolbar-title {
  font-size: 13px;
  font-weight: 700;
  color: #0f172a;
}

.mockup-toolbar-actions {
  display: flex;
  gap: 6px;
}

.mockup-toolbar-btn {
  width: 20px;
  height: 20px;
  border-radius: 4px;
  background: #e2e8f0;
}

.mockup-calendar {
  border: 1px solid #f1f5f9;
  border-radius: 8px;
  overflow: hidden;
}

.mockup-cal-header {
  display: grid;
  grid-template-columns: repeat(7, 1fr);
  text-align: center;
  font-size: 10px;
  color: #94a3b8;
  font-weight: 600;
  padding: 6px 0;
  background: #f8fafc;
  border-bottom: 1px solid #f1f5f9;
}

.mockup-cal-body {
  padding: 4px;
}

.mockup-cal-row {
  display: grid;
  grid-template-columns: repeat(7, 1fr);
  text-align: center;
}

.cal-day {
  font-size: 10px;
  color: #64748b;
  padding: 3px 0;
  border-radius: 4px;
  width: 22px;
  height: 22px;
  display: flex;
  align-items: center;
  justify-content: center;
  margin: 1px auto;
}

.cal-today {
  background: #6366f1;
  color: #fff;
  font-weight: 600;
}

.cal-has-event {
  position: relative;
  font-weight: 600;
  color: #0f172a;
}

.cal-has-event::after {
  content: '';
  position: absolute;
  bottom: 1px;
  left: 50%;
  transform: translateX(-50%);
  width: 4px;
  height: 4px;
  border-radius: 50%;
  background: #6366f1;
}

.mockup-list {
  display: flex;
  flex-direction: column;
  gap: 6px;
}

.mockup-list-item {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 6px 10px;
  background: #f8fafc;
  border-radius: 6px;
  border: 1px solid #f1f5f9;
}

.mockup-list-dot {
  width: 6px;
  height: 6px;
  border-radius: 50%;
  flex-shrink: 0;
}

.mockup-list-info {
  flex: 1;
  min-width: 0;
}

.mockup-list-name {
  font-size: 11px;
  font-weight: 600;
  color: #0f172a;
  line-height: 1.3;
}

.mockup-list-time {
  font-size: 10px;
  color: #94a3b8;
  line-height: 1.3;
}

/* ===== Pricing ===== */
.section-pricing {
  background: #fff;
}

.loading-state {
  text-align: center;
  padding: 60px 0;
}

.loading-text {
  color: #6366f1;
  font-size: 16px;
}

.pricing-row {
  display: flex;
  gap: 20px;
  justify-content: center;
  flex-wrap: wrap;
}

.pricing-card {
  flex: 1;
  min-width: 200px;
  max-width: 224px;
  padding: 36px 24px;
  border-radius: 20px;
  background: #fff;
  border: 1px solid #f1f5f9;
  position: relative;
  display: flex;
  flex-direction: column;
  transition: transform 0.3s, box-shadow 0.3s, border-color 0.3s;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.04);
}

.pricing-card:hover {
  transform: translateY(-6px);
  box-shadow: 0 12px 40px rgba(0, 0, 0, 0.06);
  border-color: #e2e8f0;
}

.pricing-card-rec {
  border-color: #e0e7ff;
  box-shadow: 0 4px 20px rgba(99, 102, 241, 0.08);
}

.pricing-card-rec:hover {
  border-color: #6366f1;
  box-shadow: 0 12px 40px rgba(99, 102, 241, 0.12);
}

.pricing-badge {
  position: absolute;
  top: -12px;
  left: 50%;
  transform: translateX(-50%);
  background: linear-gradient(135deg, #6366f1, #8b5cf6);
  color: #fff;
  font-size: 12px;
  font-weight: 600;
  padding: 4px 16px;
  border-radius: 20px;
  white-space: nowrap;
}

.pricing-card-header {
  margin-bottom: 24px;
}

.pricing-name {
  font-size: 20px;
  font-weight: 700;
  color: #0f172a;
  margin: 0 0 4px;
}

.pricing-subtitle {
  font-size: 13px;
  color: #94a3b8;
  margin: 0;
}

.pricing-price {
  margin-bottom: 4px;
}

.pricing-symbol {
  font-size: 18px;
  font-weight: 600;
  color: #6366f1;
  vertical-align: top;
}

.pricing-amount {
  font-size: 40px;
  font-weight: 800;
  color: #0f172a;
  line-height: 1;
}

.pricing-period {
  font-size: 14px;
  color: #94a3b8;
}

.pricing-note {
  font-size: 13px;
  color: #94a3b8;
  margin: 0 0 24px;
}

.pricing-btn {
  width: 100%;
  margin-bottom: 24px;
  font-weight: 600;
  border-radius: 10px;
  font-size: 14px;
}

.pricing-btn-ghost {
  background: transparent !important;
  border-color: #e2e8f0 !important;
  color: #475569 !important;
}

.pricing-btn-ghost:hover {
  border-color: #6366f1 !important;
  color: #6366f1 !important;
}

.pricing-features {
  list-style: none;
  padding: 0;
  margin: 0;
  flex: 1;
}

.pricing-features li {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 8px 0;
  font-size: 13px;
  color: #64748b;
  border-bottom: 1px solid #f8fafc;
}

.pricing-features li:last-child {
  border-bottom: none;
}

.feat-check {
  color: #22c55e;
  font-size: 14px;
  flex-shrink: 0;
}

.pricing-perm {
  margin-top: 16px;
  padding-top: 12px;
  border-top: 1px solid #f1f5f9;
  text-align: center;
  font-size: 12px;
  color: #6366f1;
  font-weight: 500;
}

/* ===== Features ===== */
.section-features {
  background: #f8fafc;
}

.feature-grid {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 24px;
}

.feature-card {
  padding: 36px 32px;
  border-radius: 16px;
  background: #fff;
  border: 1px solid #f1f5f9;
  transition: transform 0.3s, box-shadow 0.3s;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.04);
}

.feature-card:hover {
  transform: translateY(-4px);
  box-shadow: 0 12px 32px rgba(0, 0, 0, 0.06);
}

.feature-icon {
  width: 48px;
  height: 48px;
  border-radius: 14px;
  display: flex;
  align-items: center;
  justify-content: center;
  margin-bottom: 20px;
}

.feature-svg {
  font-size: 22px;
  color: #fff;
}

.feature-title {
  font-size: 18px;
  font-weight: 700;
  color: #0f172a;
  margin: 0 0 10px;
}

.feature-desc {
  font-size: 14px;
  color: #64748b;
  line-height: 1.7;
  margin: 0;
}

/* ===== Reviews ===== */
.section-reviews {
  background: #fff;
}

.review-grid {
  display: grid;
  grid-template-columns: repeat(2, 1fr);
  gap: 20px;
  max-width: 800px;
  margin: 0 auto;
}

.review-card {
  padding: 28px 28px;
  border-radius: 16px;
  background: #fff;
  border: 1px solid #f1f5f9;
  display: flex;
  flex-direction: column;
  transition: transform 0.3s, box-shadow 0.3s;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.04);
}

.review-card:hover {
  transform: translateY(-4px);
  box-shadow: 0 12px 32px rgba(0, 0, 0, 0.06);
}

.review-stars {
  display: flex;
  gap: 2px;
  margin-bottom: 14px;
}

.star-icon {
  color: #f59e0b;
  font-size: 14px;
}

.review-text {
  font-size: 14px;
  color: #475569;
  line-height: 1.7;
  margin: 0 0 20px;
  flex: 1;
}

.review-author {
  display: flex;
  align-items: center;
  gap: 12px;
  padding-top: 16px;
  border-top: 1px solid #f1f5f9;
}

.review-avatar {
  width: 38px;
  height: 38px;
  border-radius: 50%;
  background: linear-gradient(135deg, #6366f1, #8b5cf6);
  color: #fff;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 14px;
  font-weight: 600;
  flex-shrink: 0;
}

.review-name {
  font-size: 14px;
  font-weight: 600;
  color: #0f172a;
}

.review-role {
  font-size: 12px;
  color: #94a3b8;
}

/* ===== FAQ ===== */
.section-faq {
  background: #f8fafc;
}

.faq-grid {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 16px;
  max-width: 900px;
  margin: 0 auto;
}

.faq-col {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.faq-item {
  padding: 20px 24px;
  border-radius: 12px;
  background: #fff;
  border: 1px solid #f1f5f9;
  cursor: pointer;
  transition: border-color 0.3s, box-shadow 0.3s;
}

.faq-item:hover {
  border-color: #e2e8f0;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.04);
}

.faq-active {
  border-color: #e0e7ff !important;
  box-shadow: 0 2px 12px rgba(99, 102, 241, 0.06) !important;
}

.faq-q {
  display: flex;
  justify-content: space-between;
  align-items: center;
  font-size: 15px;
  font-weight: 600;
  color: #0f172a;
  gap: 12px;
}

.faq-chevron {
  font-size: 16px;
  color: #94a3b8;
  transition: transform 0.3s;
  flex-shrink: 0;
}

.faq-active .faq-chevron {
  transform: rotate(180deg);
  color: #6366f1;
}

.faq-a {
  overflow: hidden;
  max-height: 0;
  transition: max-height 0.3s ease, padding 0.3s ease;
}

.faq-a-open {
  max-height: 300px;
  padding-top: 14px;
}

.faq-a p {
  font-size: 14px;
  color: #64748b;
  line-height: 1.8;
  margin: 0;
}

/* ===== Bottom CTA ===== */
.section-cta {
  padding: 100px 0;
  background: linear-gradient(135deg, #6366f1, #7c3aed, #8b5cf6);
  position: relative;
  overflow: hidden;
}

.section-cta::before {
  content: '';
  position: absolute;
  inset: 0;
  background: radial-gradient(ellipse at 30% 50%, rgba(255, 255, 255, 0.15) 0%, transparent 60%);
}

.cta-inner {
  position: relative;
  text-align: center;
}

.cta-title {
  font-size: 38px;
  font-weight: 800;
  color: #fff;
  margin: 0 0 12px;
  letter-spacing: -0.5px;
}

.cta-desc {
  font-size: 17px;
  color: rgba(255, 255, 255, 0.8);
  margin: 0 0 36px;
}

.section-cta :deep(.btn-cta-final) {
  background: #fff !important;
  border: none !important;
  color: #6366f1 !important;
  font-weight: 700;
  font-size: 17px;
  padding: 16px 44px;
  border-radius: 12px;
  transition: transform 0.2s, box-shadow 0.2s !important;
}

.section-cta :deep(.btn-cta-final:hover) {
  transform: translateY(-2px);
  box-shadow: 0 12px 36px rgba(0, 0, 0, 0.15) !important;
}

/* ===== Footer ===== */
.footer {
  padding: 60px 0 24px;
  background: #0f172a;
}

.footer-inner {
  display: flex;
  justify-content: space-between;
  gap: 60px;
  margin-bottom: 40px;
}

.footer-logo {
  font-size: 20px;
  font-weight: 800;
  background: linear-gradient(135deg, #a78bfa, #6366f1);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
}

.footer-tagline {
  font-size: 14px;
  color: #64748b;
  margin: 8px 0 0;
  max-width: 240px;
  line-height: 1.6;
}

.footer-links {
  display: flex;
  gap: 60px;
}

.footer-col h4 {
  font-size: 14px;
  font-weight: 600;
  color: #e2e8f0;
  margin: 0 0 16px;
}

.footer-col a {
  display: block;
  font-size: 13px;
  color: #64748b;
  text-decoration: none;
  margin-bottom: 10px;
  transition: color 0.2s;
}

.footer-col a:hover {
  color: #a78bfa;
}

.footer-bottom {
  padding-top: 24px;
  border-top: 1px solid rgba(255, 255, 255, 0.08);
  text-align: center;
  font-size: 13px;
  color: #475569;
}

/* ===== Responsive ===== */
@media (max-width: 1024px) {
  .hero-content { gap: 40px; }
  .hero-title { font-size: 40px; }
  .mockup-body { height: 280px; }
  .mockup-frame { transform: none; }
}

@media (max-width: 768px) {
  .hero-content { flex-direction: column; gap: 40px; }
  .hero-text { max-width: 100%; }
  .hero-title { font-size: 32px; }
  .hero-desc { font-size: 16px; }
  .nav-links { display: none; }
  .nav-actions :deep(.nav-btn-register) { display: none; }
  .hero-mockup { width: 100%; }
  .mockup-frame { transform: none; }
  .mockup-body { height: 280px; }
  .pricing-row { flex-direction: column; align-items: center; }
  .pricing-card { max-width: 360px; width: 100%; }
  .feature-grid { grid-template-columns: 1fr; }
  .review-grid { grid-template-columns: 1fr; }
  .faq-grid { grid-template-columns: 1fr; }
  .hero-stats { flex-direction: column; gap: 8px; }
  .hero-stat-dot { display: none; }
  .footer-inner { flex-direction: column; gap: 32px; }
  .footer-links { gap: 32px; }
  .section-title { font-size: 28px; }
  .cta-title { font-size: 28px; }
}
</style>