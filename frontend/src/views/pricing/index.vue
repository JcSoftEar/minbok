<template>
  <div class="pricing-page">
    <!-- Hero -->
    <section class="hero">
      <div class="container">
        <div class="hero-badge">🚀 个体服务者的私域经营工具</div>
        <h1 class="hero-title">高效经营你的生意，从 MinBok 开始</h1>
        <p class="hero-desc">免费版满足基础经营需求，专业版解锁全部增长能力</p>
        <div class="hero-price-anchor">
          <div class="price-tag">
            <span class="price-label">免费版</span>
            <span class="price-value">¥0</span>
            <span class="price-note">永久免费</span>
          </div>
          <div class="price-divider"></div>
          <div class="price-tag pro">
            <span class="price-label">专业版</span>
            <span class="price-value">¥365/年起</span>
            <span class="price-note">日均不到 ¥1</span>
          </div>
        </div>
        <div class="hero-actions">
          <el-button type="primary" size="large" class="btn-primary" @click="$router.push('/register')">
            免费使用 · 无需信用卡
          </el-button>
          <el-button size="large" class="btn-outline" @click="scrollToCards">
            查看套餐详情
          </el-button>
        </div>
      </div>
    </section>

    <!-- Price Cards -->
    <section id="price-cards" class="price-section" ref="cardsSection">
      <div class="container">
        <div class="billing-toggle">
          <span :class="{ active: plan === 'annual' }" @click="plan = 'annual'">年付</span>
          <span class="toggle-badge" v-if="plan === 'annual'">省 ¥334</span>
          <el-switch v-model="isMonthly" active-text="" inactive-text="" />
          <span :class="{ active: plan === 'monthly' }" @click="plan = 'monthly'">月付</span>
        </div>
        <div class="card-row">
          <div
            v-for="p in pricingPlans"
            :key="p.id"
            class="price-card"
            :class="{ recommended: p.recommended }"
          >
            <div v-if="p.badge" class="card-badge">{{ p.badge }}</div>
            <h3 class="card-title">{{ p.title }}</h3>
            <p class="card-subtitle">{{ p.subtitle }}</p>
            <div class="card-price">
              <span class="price-symbol">¥</span>
              <span class="price-number">{{ plan === 'annual' ? p.prices.annual : p.prices.monthly }}</span>
              <span class="price-period">/{{ plan === 'annual' ? '年' : '月' }}</span>
            </div>
            <p class="card-price-note">{{ p.priceNote }}</p>
            <el-button
              :type="p.recommended ? 'primary' : 'default'"
              size="large"
              class="card-btn"
              @click="$router.push(p.cta.route)"
            >
              {{ p.cta.text }}
            </el-button>
            <ul class="card-features">
              <li v-for="f in p.features" :key="f">{{ f }}</li>
            </ul>
          </div>
        </div>
      </div>
    </section>

    <!-- Feature Table -->
    <section class="feature-section">
      <div class="container">
        <h2 class="section-title">功能对比</h2>
        <p class="section-desc">详细了解免费版与专业版的功能差异</p>
        <div class="table-wrapper">
          <table class="feature-table">
            <thead>
              <tr>
                <th class="col-name">功能模块</th>
                <th class="col-free">免费版</th>
                <th class="col-pro">专业版</th>
              </tr>
            </thead>
            <tbody>
              <template v-for="group in featureRows" :key="group.category">
                <tr class="group-header">
                  <td colspan="3">{{ group.category }}</td>
                </tr>
                <tr
                  v-for="item in group.items"
                  :key="item.name"
                  :class="{ 'diff-row': item.free.startsWith('❌') }"
                >
                  <td class="col-name">{{ item.name }}</td>
                  <td class="col-free" :class="{ disabled: item.free.startsWith('❌') }">{{ item.free }}</td>
                  <td class="col-pro">{{ item.pro }}</td>
                </tr>
              </template>
            </tbody>
          </table>
        </div>
      </div>
    </section>

    <!-- FAQ -->
    <section class="faq-section">
      <div class="container">
        <h2 class="section-title">常见问题</h2>
        <el-collapse v-model="activeFaq" accordion>
          <el-collapse-item v-for="(item, i) in faqItems" :key="i" :name="i">
            <template #title>
              <span class="faq-q">{{ item.q }}</span>
            </template>
            <p class="faq-a">{{ item.a }}</p>
          </el-collapse-item>
        </el-collapse>
      </div>
    </section>

    <!-- CTA -->
    <section class="cta-section">
      <div class="container">
        <h2 class="cta-title">还在犹豫？先免费试用 14 天</h2>
        <p class="cta-desc">无需信用卡 · 无隐藏费用 · 随时取消</p>
        <el-button type="primary" size="large" class="btn-primary btn-lg" @click="$router.push('/register')">
          立即免费试用
        </el-button>
      </div>
    </section>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue'
import { pricingPlans, featureRows, faqItems } from '../../config/pricing'

const plan = ref('annual')
const isMonthly = computed({
  get: () => plan.value === 'monthly',
  set: (v) => { plan.value = v ? 'monthly' : 'annual' }
})
const activeFaq = ref(0)
const cardsSection = ref(null)

function scrollToCards() {
  document.getElementById('price-cards')?.scrollIntoView({ behavior: 'smooth' })
}
</script>

<style scoped>
.pricing-page {
  background: #fff;
  color: #1E293B;
}
.container {
  max-width: 1100px;
  margin: 0 auto;
  padding: 0 24px;
}

/* Hero */
.hero {
  text-align: center;
  padding: 80px 0 60px;
  background: linear-gradient(180deg, #F8F9FF 0%, #fff 100%);
}
.hero-badge {
  display: inline-block;
  padding: 6px 16px;
  background: #EEF2FF;
  color: #6366F1;
  border-radius: 20px;
  font-size: 14px;
  font-weight: 500;
  margin-bottom: 24px;
}
.hero-title {
  font-size: 42px;
  font-weight: 800;
  line-height: 1.2;
  margin: 0 0 16px;
  color: #0F172A;
}
.hero-desc {
  font-size: 18px;
  color: #64748B;
  margin: 0 0 40px;
}
.hero-price-anchor {
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 32px;
  margin-bottom: 40px;
}
.price-tag {
  text-align: center;
}
.price-tag .price-label {
  display: block;
  font-size: 14px;
  color: #94A3B8;
  margin-bottom: 4px;
}
.price-tag .price-value {
  display: block;
  font-size: 32px;
  font-weight: 700;
  color: #0F172A;
}
.price-tag.pro .price-value {
  color: #6366F1;
}
.price-tag .price-note {
  display: block;
  font-size: 13px;
  color: #94A3B8;
  margin-top: 2px;
}
.price-divider {
  width: 1px;
  height: 60px;
  background: #E2E8F0;
}
.hero-actions {
  display: flex;
  justify-content: center;
  gap: 16px;
}
.btn-primary {
  background: #6366F1 !important;
  border-color: #6366F1 !important;
  font-weight: 600;
  padding: 12px 28px;
  font-size: 16px;
  border-radius: 10px;
}
.btn-primary:hover {
  background: #4F46E5 !important;
  border-color: #4F46E5 !important;
}
.btn-outline {
  border-color: #E2E8F0 !important;
  color: #475569 !important;
  font-weight: 600;
  padding: 12px 28px;
  font-size: 16px;
  border-radius: 10px;
}
.btn-outline:hover {
  border-color: #6366F1 !important;
  color: #6366F1 !important;
}

/* Price Cards */
.price-section {
  padding: 60px 0;
}
.billing-toggle {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 12px;
  margin-bottom: 40px;
  font-size: 15px;
  color: #94A3B8;
}
.billing-toggle span.active {
  color: #6366F1;
  font-weight: 600;
}
.toggle-badge {
  background: #FEF3C7;
  color: #D97706;
  font-size: 12px;
  padding: 2px 8px;
  border-radius: 4px;
  font-weight: 600;
}
.card-row {
  display: flex;
  gap: 32px;
  justify-content: center;
  align-items: stretch;
}
.price-card {
  flex: 1;
  max-width: 400px;
  padding: 40px 32px;
  border-radius: 16px;
  border: 1px solid #E2E8F0;
  background: #fff;
  position: relative;
  display: flex;
  flex-direction: column;
}
.price-card.recommended {
  border-color: #6366F1;
  box-shadow: 0 4px 24px rgba(99, 102, 241, 0.12);
}
.card-badge {
  position: absolute;
  top: -12px;
  left: 50%;
  transform: translateX(-50%);
  background: #6366F1;
  color: #fff;
  font-size: 13px;
  font-weight: 600;
  padding: 4px 16px;
  border-radius: 20px;
}
.card-title {
  font-size: 20px;
  font-weight: 700;
  margin: 0 0 4px;
}
.card-subtitle {
  font-size: 14px;
  color: #94A3B8;
  margin: 0 0 24px;
}
.card-price {
  margin-bottom: 4px;
}
.price-symbol {
  font-size: 20px;
  font-weight: 600;
  vertical-align: top;
}
.price-number {
  font-size: 42px;
  font-weight: 800;
  line-height: 1;
}
.price-period {
  font-size: 16px;
  color: #94A3B8;
}
.card-price-note {
  font-size: 13px;
  color: #94A3B8;
  margin: 0 0 24px;
}
.card-btn {
  width: 100%;
  margin-bottom: 24px;
  font-weight: 600;
  border-radius: 10px;
}
.card-features {
  list-style: none;
  padding: 0;
  margin: 0;
  flex: 1;
}
.card-features li {
  padding: 8px 0;
  font-size: 14px;
  color: #475569;
  border-bottom: 1px solid #F1F5F9;
}
.card-features li:last-child {
  border-bottom: none;
}
.card-features li::before {
  content: '✓ ';
  color: #22C55E;
  font-weight: 700;
}

/* Feature Table */
.feature-section {
  padding: 60px 0;
  background: #F8F9FF;
}
.section-title {
  text-align: center;
  font-size: 28px;
  font-weight: 700;
  margin: 0 0 8px;
}
.section-desc {
  text-align: center;
  color: #94A3B8;
  margin: 0 0 40px;
}
.table-wrapper {
  overflow-x: auto;
  border-radius: 12px;
  border: 1px solid #E2E8F0;
  background: #fff;
}
.feature-table {
  width: 100%;
  border-collapse: collapse;
  font-size: 14px;
}
.feature-table th {
  padding: 14px 20px;
  text-align: left;
  font-weight: 600;
  background: #F8FAFC;
  border-bottom: 1px solid #E2E8F0;
}
.feature-table th.col-name { width: 40%; }
.feature-table th.col-free { width: 30%; }
.feature-table th.col-pro { width: 30%; }
.feature-table td {
  padding: 12px 20px;
  border-bottom: 1px solid #F1F5F9;
}
.feature-table .group-header td {
  background: #F1F5F9;
  font-weight: 700;
  font-size: 13px;
  color: #475569;
  text-transform: uppercase;
  letter-spacing: 0.5px;
}
.feature-table .col-free.disabled {
  color: #94A3B8;
}
.feature-table .diff-row {
  background: #FFFBEB;
}
.feature-table .diff-row .col-free {
  color: #F59E0B;
}
.feature-table tbody tr:hover {
  background: #FAFBFC;
}

/* FAQ */
.faq-section {
  padding: 60px 0;
}
.faq-section :deep(.el-collapse) {
  border: none;
  max-width: 700px;
  margin: 0 auto;
}
.faq-section :deep(.el-collapse-item__header) {
  font-size: 15px;
  font-weight: 500;
  padding: 16px 0;
  border-bottom: 1px solid #F1F5F9;
}
.faq-section :deep(.el-collapse-item__content) {
  padding-bottom: 20px;
}
.faq-q {
  color: #0F172A;
}
.faq-a {
  font-size: 14px;
  color: #64748B;
  line-height: 1.8;
  margin: 0;
}

/* CTA */
.cta-section {
  padding: 80px 0;
  text-align: center;
  background: linear-gradient(135deg, #6366F1, #4F46E5);
  color: #fff;
}
.cta-title {
  font-size: 32px;
  font-weight: 700;
  margin: 0 0 12px;
}
.cta-desc {
  font-size: 16px;
  opacity: 0.85;
  margin: 0 0 32px;
}
.cta-section .btn-primary {
  background: #fff !important;
  border-color: #fff !important;
  color: #6366F1 !important;
  font-size: 18px;
  padding: 16px 40px;
}
.cta-section .btn-primary:hover {
  background: #F8F9FF !important;
}
</style>