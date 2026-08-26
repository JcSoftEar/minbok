<template>
  <view class="home">
    <!-- 顶部状态栏占位（custom 导航模式） -->
    <view class="status-bar" :style="{ paddingTop: safeTop + 'px' }">
      <view class="top-nav">
        <view class="nav-left" @click="goStorePicker">
          <Icon name="pin" :size="18" color="var(--brand)" />
          <text class="nav-store">{{ selectedStore?.storeName || tenantName || '选择门店' }}</text>
          <text class="nav-arrow">▾</text>
        </view>
        <view class="nav-right">
          <view class="nav-icon" @click="goSearch">
            <Icon name="search" :size="22" color="var(--ink)" />
          </view>
          <view class="nav-icon msg-icon" @click="goMessages">
            <Icon name="bell" :size="22" color="var(--ink)" />
            <view v-if="unreadCount > 0" class="badge">{{ unreadCount > 99 ? '99+' : unreadCount }}</view>
          </view>
        </view>
      </view>
    </view>

    <scroll-view scroll-y class="scroll-wrap" refresher-enabled @refresherrefresh="onRefresh" :refresher-triggered="refreshing">
      <!-- Banner 轮播 -->
      <view class="banner-wrap">
        <swiper
          class="banner-swiper"
          :indicator-dots="true"
          :autoplay="true"
          :interval="4000"
          :duration="300"
          indicator-active-color="#fff"
          indicator-color="rgba(255,255,255,0.4)"
          circular
        >
          <swiper-item v-for="(b, i) in banners" :key="i" @click="goBanner(b)">
            <view class="banner-slide" :style="{ background: 'linear-gradient(135deg, var(--brand), var(--brand-2))' }">
              <text class="banner-title">{{ b.title }}</text>
              <text class="banner-sub">{{ b.subtitle }}</text>
            </view>
          </swiper-item>
        </swiper>
      </view>

      <!-- 金刚区 5 入口 -->
      <view class="knight-grid">
        <view class="knight-item" @click="goBooking">
          <view class="knight-icon" :style="{ background: 'var(--brand-soft)' }">
            <Icon name="book" :size="26" color="var(--brand)" />
          </view>
          <text class="knight-label">立即预约</text>
        </view>
        <view class="knight-item" @click="goCardPkg">
          <view class="knight-icon" :style="{ background: 'var(--brand-soft)' }">
            <Icon name="card" :size="26" color="var(--brand)" />
          </view>
          <text class="knight-label">我的卡包</text>
        </view>
        <view class="knight-item" @click="goCoupons">
          <view class="knight-icon" :style="{ background: 'var(--brand-soft)' }">
            <Icon name="ticket" :size="26" color="var(--brand)" />
          </view>
          <text class="knight-label">优惠券</text>
        </view>
        <view class="knight-item" @click="goGroupClass">
          <view class="knight-icon" :style="{ background: 'var(--brand-soft)' }">
            <Icon name="users" :size="26" color="var(--brand)" />
          </view>
          <text class="knight-label">团课</text>
        </view>
        <view class="knight-item" @click="goMember">
          <view class="knight-icon" :style="{ background: 'var(--brand-soft)' }">
            <Icon name="crown" :size="26" color="var(--brand)" />
          </view>
          <text class="knight-label">会员中心</text>
        </view>
      </view>

      <!-- 服务分类 chips -->
      <view class="section">
        <view class="section-header">
          <text class="section-title">服务分类</text>
        </view>
        <scroll-view class="chip-scroll" scroll-x show-scrollbar="false">
          <view class="chip-list">
            <view
              v-for="cat in categories"
              :key="cat.id"
              :class="['chip', { active: activeCategory === cat.id }]"
              @click="activeCategory = cat.id"
            >
              {{ cat.name }}
            </view>
          </view>
        </scroll-view>
      </view>

      <!-- 热门服务 -->
      <view class="section">
        <view class="section-header">
          <text class="section-title">热门服务</text>
          <view class="section-more" @click="goAllServices">
            <text>查看全部</text>
            <Icon name="chevron-right" :size="16" color="var(--ink-3)" />
          </view>
        </view>
        <scroll-view class="svc-scroll" scroll-x show-scrollbar="false">
          <view
            v-for="svc in hotServices"
            :key="svc.id"
            class="svc-card"
            @click="goServiceDetail(svc)"
          >
            <view class="svc-img" :style="{ background: 'var(--brand-soft)' }">
              <Icon name="cut" :size="36" color="var(--brand)" />
            </view>
            <view class="svc-body">
              <text class="svc-name">{{ svc.name }}</text>
              <text class="svc-desc">{{ svc.description || svc.duration + '分钟' }}</text>
              <view class="svc-footer">
                <view class="svc-rating">
                  <Icon name="star" :size="14" color="var(--star)" />
                  <text>{{ svc.rating || '5.0' }}</text>
                  <text class="svc-sold">已约 {{ svc.soldCount || 0 }}</text>
                </view>
                <view class="svc-price">
                  <text class="price-symbol">¥</text>
                  <text class="price-num">{{ svc.price }}</text>
                </view>
              </view>
            </view>
          </view>
        </scroll-view>
      </view>

      <!-- 推荐技师横滑 -->
      <view class="section">
        <view class="section-header">
          <text class="section-title">推荐技师</text>
          <view class="section-more" @click="goAllStaff">
            <text>查看全部</text>
            <Icon name="chevron-right" :size="16" color="var(--ink-3)" />
          </view>
        </view>
        <scroll-view class="staff-scroll" scroll-x show-scrollbar="false">
          <view
            v-for="st in staffList"
            :key="st.id"
            class="staff-card"
            @click="goStaffDetail(st)"
          >
            <view class="staff-avatar">
              <u-avatar :src="st.avatar || ''" size="120rpx" />
            </view>
            <text class="staff-name">{{ st.name }}</text>
            <text class="staff-role">{{ st.title || '高级技师' }}</text>
            <view class="staff-tags">
              <text v-for="tag in (st.tags || ['经验丰富'])" :key="tag" class="tag-sm">{{ tag }}</text>
            </view>
            <view class="staff-rating">
              <Icon name="star" :size="14" color="var(--star)" />
              <text>{{ st.rating || '5.0' }}</text>
            </view>
            <view class="staff-book-btn" @click.stop="goBookStaff(st)">预约</view>
          </view>
        </scroll-view>
      </view>

      <!-- 本周团课 -->
      <view class="section">
        <view class="section-header">
          <text class="section-title">本周团课</text>
          <view class="section-more" @click="goAllClasses">
            <text>查看全部</text>
            <Icon name="chevron-right" :size="16" color="var(--ink-3)" />
          </view>
        </view>
        <view v-if="groupClasses.length === 0" class="empty-state">暂无团课安排</view>
        <view v-else class="class-list">
          <view
            v-for="cls in groupClasses"
            :key="cls.id"
            class="class-card"
            @click="goClassDetail(cls)"
          >
            <view class="class-date">
              <text class="class-date-day">{{ cls.day }}</text>
              <text class="class-date-week">{{ cls.weekday }}</text>
            </view>
            <view class="class-body">
              <text class="class-name">{{ cls.name }}</text>
              <view class="class-meta">
                <view class="meta-item">
                  <Icon name="clock" :size="14" color="var(--ink-3)" />
                  <text>{{ cls.startTime }}-{{ cls.endTime }}</text>
                </view>
                <view class="meta-item">
                  <Icon name="users" :size="14" color="var(--ink-3)" />
                  <text>{{ cls.currentCount }}/{{ cls.maxCount }}</text>
                </view>
              </view>
              <view class="class-footer">
                <text class="class-price">¥{{ cls.price }}</text>
                <text :class="['class-status', cls.remaining <= 0 ? 'full' : '']">
                  {{ cls.remaining <= 0 ? '已满' : '余' + cls.remaining + '席' }}
                </text>
              </view>
            </view>
          </view>
        </view>
      </view>

      <!-- 底部安全区 -->
      <view style="height: 120rpx" />
    </scroll-view>
    <!-- 自定义 TabBar -->
    <TabBar :current="0" />
  </view>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { onShow } from '@dcloudio/uni-app'
import { useTenantStore } from '@/store/tenant'
import { getStores } from '@/api/store'
import { getItems } from '@/api/service'
import { getStaff } from '@/api/staff'
import Icon from '@/components/Icon.vue'
import TabBar from '@/components/TabBar.vue'
import type { Store, ServiceItem, Staff } from '@/types/models'

const tenantStore = useTenantStore()
const tenantName = computed(() => tenantStore.info?.name || '')

// 安全区域
const safeTop = ref(0)

// 门店
const stores = ref<Store[]>([])
const selectedStore = ref<Store | null>(null)

// Banner
const banners = ref([
  { title: '新客专享', subtitle: '首次到店享 8 折优惠', link: '' },
  { title: '夏日特惠', subtitle: '全场护理项目 7 折起', link: '' },
  { title: '会员充值', subtitle: '充 1000 送 200，限时活动', link: '' }
])

// 分类
const categories = ref([
  { id: 'all', name: '全部' },
  { id: '1', name: '剪发' },
  { id: '2', name: '烫染' },
  { id: '3', name: '护理' },
  { id: '4', name: 'SPA' },
  { id: '5', name: '美甲' },
  { id: '6', name: '私教' }
])
const activeCategory = ref('all')

// 服务
const hotServices = ref<any[]>([])
const staffList = ref<any[]>([])
const groupClasses = ref<any[]>([])

// 未读消息数
const unreadCount = ref(0)

// 刷新
const refreshing = ref(false)

async function loadData() {
  try {
    stores.value = await getStores()
    if (stores.value.length > 0 && !selectedStore.value) {
      selectedStore.value = stores.value[0]
    }
  } catch {}
  try {
    const items = await getItems()
    hotServices.value = (items || []).slice(0, 8).map((i: any) => ({
      ...i,
      rating: '5.0',
      soldCount: Math.floor(Math.random() * 200) + 50
    }))
  } catch {}
  try {
    const staff = await getStaff()
    staffList.value = (staff || []).slice(0, 6).map((s: any) => ({
      ...s,
      rating: '5.0',
      tags: ['经验丰富', '好评如潮']
    }))
  } catch {}
  // 模拟团课数据
  groupClasses.value = [
    { id: '1', name: '哈他瑜伽', day: '15', weekday: '周一', startTime: '09:00', endTime: '10:00', currentCount: 8, maxCount: 15, price: 68, remaining: 7 },
    { id: '2', name: '流瑜伽', day: '16', weekday: '周二', startTime: '10:30', endTime: '11:30', currentCount: 12, maxCount: 15, price: 68, remaining: 3 },
    { id: '3', name: '冥想放松', day: '17', weekday: '周三', startTime: '14:00', endTime: '15:00', currentCount: 15, maxCount: 15, price: 48, remaining: 0 }
  ]
}

async function onRefresh() {
  refreshing.value = true
  await loadData()
  refreshing.value = false
}

// 页面跳转
function goStorePicker() {}
function goSearch() { uni.navigateTo({ url: '/pages/service/list' }) }
function goMessages() {}
function goBanner(b: any) {}
function goBooking() { uni.navigateTo({ url: '/pages/booking/create' }) }
function goCardPkg() {}
function goCoupons() {}
function goGroupClass() {}
function goMember() {}
function goAllServices() { uni.navigateTo({ url: '/pages/service/list' }) }
function goServiceDetail(svc: any) { uni.navigateTo({ url: `/pages/booking/create?serviceItemId=${svc.id}` }) }
function goAllStaff() {}
function goStaffDetail(st: any) {}
function goBookStaff(st: any) {}
function goAllClasses() {}
function goClassDetail(cls: any) {}

onMounted(() => {
  // #ifdef H5
  const sys = uni.getSystemInfoSync()
  safeTop.value = sys.statusBarHeight || 0
  // #endif
  loadData()
})

onShow(() => {
  if (hotServices.value.length === 0) loadData()
})
</script>

<style lang="scss" scoped>
.home {
  min-height: 100vh;
  background: var(--bg);
}

/* 顶部状态栏 */
.status-bar {
  background: var(--card);
  position: sticky;
  top: 0;
  z-index: 100;
}

.top-nav {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 16rpx 32rpx;
}

.nav-left {
  display: flex;
  align-items: center;
  gap: 8rpx;
}

.nav-store {
  font-size: 32rpx;
  font-weight: 700;
  color: var(--ink);
}

.nav-arrow {
  font-size: 20rpx;
  color: var(--ink-3);
}

.nav-right {
  display: flex;
  align-items: center;
  gap: 24rpx;
}

.nav-icon {
  position: relative;
  display: flex;
  align-items: center;
  justify-content: center;
  width: 64rpx;
  height: 64rpx;
  border-radius: 50%;
  background: var(--brand-soft);
}

.msg-icon {
  position: relative;
}

.badge {
  position: absolute;
  top: -4rpx;
  right: -4rpx;
  min-width: 28rpx;
  height: 28rpx;
  background: var(--danger);
  color: #fff;
  font-size: 18rpx;
  border-radius: 14rpx;
  text-align: center;
  line-height: 28rpx;
  padding: 0 6rpx;
}

/* 滚动区 */
.scroll-wrap {
  height: calc(100vh - 100rpx);
}

/* Banner */
.banner-wrap {
  padding: 16rpx 32rpx;
}

.banner-swiper {
  height: 320rpx;
  border-radius: var(--radius);
  overflow: hidden;
}

.banner-slide {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  height: 100%;
  color: #fff;
}

.banner-title {
  font-size: 40rpx;
  font-weight: 700;
  margin-bottom: 12rpx;
}

.banner-sub {
  font-size: 26rpx;
  opacity: 0.9;
}

/* 金刚区 */
.knight-grid {
  display: flex;
  justify-content: space-around;
  padding: 24rpx 32rpx;
  background: var(--card);
  margin: 0 32rpx;
  border-radius: var(--radius);
  box-shadow: var(--shadow);
}

.knight-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 8rpx;
}

.knight-icon {
  width: 96rpx;
  height: 96rpx;
  border-radius: 50%;
  display: flex;
  align-items: center;
  justify-content: center;
}

.knight-label {
  font-size: 24rpx;
  color: var(--ink-2);
}

/* 区块通用 */
.section {
  padding: 32rpx 32rpx 0;
}

.section-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
  margin-bottom: 20rpx;
}

.section-title {
  font-size: 32rpx;
  font-weight: 700;
  color: var(--ink);
}

.section-more {
  display: flex;
  align-items: center;
  gap: 4rpx;
  font-size: 26rpx;
  color: var(--ink-3);
}

/* 分类 chips */
.chip-scroll {
  white-space: nowrap;
}

.chip-list {
  display: inline-flex;
  gap: 16rpx;
  padding-bottom: 8rpx;
}

.chip {
  display: inline-block;
  padding: 12rpx 32rpx;
  background: var(--card);
  border: 1.5px solid var(--line);
  border-radius: var(--chip);
  font-size: 26rpx;
  color: var(--ink-2);
  transition: all 0.2s;
}

.chip.active {
  background: var(--brand);
  color: #fff;
  border-color: var(--brand);
}

/* 热门服务横向滚动 */
.svc-scroll {
  white-space: nowrap;
}

.svc-card {
  display: inline-block;
  width: 320rpx;
  background: var(--card);
  border-radius: var(--radius);
  box-shadow: var(--shadow);
  margin-right: 24rpx;
  overflow: hidden;
  vertical-align: top;
}

.svc-img {
  height: 180rpx;
  display: flex;
  align-items: center;
  justify-content: center;
}

.svc-body {
  padding: 20rpx;
}

.svc-name {
  font-size: 28rpx;
  font-weight: 700;
  color: var(--ink);
  display: block;
  margin-bottom: 8rpx;
}

.svc-desc {
  font-size: 24rpx;
  color: var(--ink-3);
  display: block;
  margin-bottom: 16rpx;
}

.svc-footer {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.svc-rating {
  font-size: 22rpx;
  color: var(--ink-2);
  display: flex;
  align-items: center;
  gap: 4rpx;
}

.svc-sold {
  margin-left: 8rpx;
}

.svc-price {
  display: flex;
  align-items: baseline;
  gap: 2rpx;
}

.price-symbol {
  font-size: 22rpx;
  color: var(--brand);
  font-weight: 600;
}

.price-num {
  font-size: 32rpx;
  color: var(--brand);
  font-weight: 700;
}

/* 推荐技师 */
.staff-scroll {
  white-space: nowrap;
}

.staff-card {
  display: inline-flex;
  flex-direction: column;
  align-items: center;
  width: 220rpx;
  background: var(--card);
  border-radius: var(--radius);
  box-shadow: var(--shadow);
  padding: 24rpx 16rpx;
  margin-right: 20rpx;
  vertical-align: top;
}

.staff-avatar {
  margin-bottom: 12rpx;
}

.staff-name {
  font-size: 28rpx;
  font-weight: 600;
  color: var(--ink);
}

.staff-role {
  font-size: 22rpx;
  color: var(--ink-3);
  margin: 4rpx 0 8rpx;
}

.staff-tags {
  display: flex;
  flex-wrap: wrap;
  gap: 4rpx;
  justify-content: center;
  margin-bottom: 8rpx;
}

.tag-sm {
  font-size: 20rpx;
  padding: 2rpx 12rpx;
  background: var(--brand-soft);
  color: var(--brand);
  border-radius: var(--chip);
}

.staff-rating {
  font-size: 22rpx;
  color: var(--ink-2);
  display: flex;
  align-items: center;
  gap: 4rpx;
  margin-bottom: 12rpx;
}

.staff-book-btn {
  width: 100%;
  text-align: center;
  padding: 10rpx 0;
  background: var(--brand);
  color: #fff;
  border-radius: var(--radius-sm);
  font-size: 24rpx;
}

/* 团课 */
.class-list {
  display: flex;
  flex-direction: column;
  gap: 16rpx;
}

.class-card {
  display: flex;
  background: var(--card);
  border-radius: var(--radius);
  box-shadow: var(--shadow);
  padding: 24rpx;
  gap: 20rpx;
}

.class-date {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  min-width: 80rpx;
}

.class-date-day {
  font-size: 40rpx;
  font-weight: 700;
  color: var(--brand);
}

.class-date-week {
  font-size: 22rpx;
  color: var(--ink-3);
}

.class-body {
  flex: 1;
}

.class-name {
  font-size: 28rpx;
  font-weight: 600;
  color: var(--ink);
  display: block;
  margin-bottom: 8rpx;
}

.class-meta {
  display: flex;
  gap: 20rpx;
  margin-bottom: 12rpx;
}

.meta-item {
  display: flex;
  align-items: center;
  gap: 4rpx;
  font-size: 24rpx;
  color: var(--ink-3);
}

.class-footer {
  display: flex;
  align-items: center;
  justify-content: space-between;
}

.class-price {
  font-size: 32rpx;
  font-weight: 700;
  color: var(--brand);
}

.class-status {
  font-size: 24rpx;
  padding: 4rpx 16rpx;
  background: var(--brand-soft);
  color: var(--brand);
  border-radius: var(--chip);
}

.class-status.full {
  background: #FEE2E2;
  color: var(--danger);
}
</style>