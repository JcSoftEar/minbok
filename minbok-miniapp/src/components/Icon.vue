<template>
  <svg
    class="icon"
    :width="size"
    :height="size"
    viewBox="0 0 24 24"
    fill="none"
    :stroke="color"
    stroke-width="1.8"
    stroke-linecap="round"
    stroke-linejoin="round"
    v-html="paths[name] || ''"
  />
</template>

<script setup lang="ts">
const props = defineProps<{
  name: string
  size?: string | number
  color?: string
}>()

// 默认值
const size = props.size || 24
const color = props.color || 'currentColor'

// SVG path 数据
const paths: Record<string, string> = {
  // 导航
  'pin': '<path d="M12 21s7-5.1 7-11a7 7 0 1 0-14 0c0 5.9 7 11 7 11z"/><circle cx="12" cy="10" r="2.6"/>',
  'search': '<circle cx="11" cy="11" r="7"/><path d="m20 20-3.2-3.2"/>',
  'bell': '<path d="M18 8a6 6 0 1 0-12 0c0 7-3 8-3 8h18s-3-1-3-8"/><path d="M13.7 20a2 2 0 0 1-3.4 0"/>',
  'chevron-right': '<path d="m9 6 6 6-6 6"/>',

  // 金刚区
  'book': '<path d="M12 7v13"/><path d="M4 6a3 3 0 0 1 3-3h5v16H7a3 3 0 0 0-3 3z"/><path d="M20 6a3 3 0 0 0-3-3h-5v16h5a3 3 0 0 1 3 3z"/>',
  'card': '<rect x="3" y="5" width="18" height="14" rx="2.5"/><path d="M3 10h18"/>',
  'ticket': '<path d="M3 8a2 2 0 0 1 2-2h14a2 2 0 0 1 2 2v2a2 2 0 0 0 0 4v2a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-2a2 2 0 0 0 0-4z"/><path d="M13 6v12" stroke-dasharray="2 2"/>',
  'users': '<circle cx="9" cy="8" r="3.4"/><path d="M3 20a6 6 0 0 1 12 0"/><path d="M16 5.2a3.4 3.4 0 0 1 0 5.6"/><path d="M17.5 14.2A6 6 0 0 1 21 20"/>',
  'crown': '<path d="M3 8l4 4 5-7 5 7 4-4v10H3z"/>',

  // TabBar
  'home': '<path d="M3 11l9-8 9 8"/><path d="M5 10v10h14V10"/><path d="M10 20v-6h4v6"/>',
  'order': '<rect x="5" y="3" width="14" height="18" rx="2.5"/><path d="M9 8h6M9 12h6M9 16h4"/>',
  'user': '<circle cx="12" cy="8" r="4"/><path d="M4 20a8 8 0 0 1 16 0"/>',
  'plus': '<path d="M12 5v14M5 12h14"/>',

  // 服务
  'cut': '<circle cx="6" cy="6" r="2.6"/><circle cx="6" cy="18" r="2.6"/><path d="M8.2 7.6 20 19M8.2 16.4 20 5M14 12l6 7M14 12l6-7"/>',
  'spa': '<path d="M4 20c4-6 12-6 16 0"/><path d="M7 13c2-5 8-5 10 0"/><path d="M10 6c1.5-3 6-3 7 0"/>',
  'flower': '<circle cx="12" cy="12" r="2.4"/><path d="M12 9.6c2.4-2.4 4.4-.8 4.4 1.2s-2 2.4-4.4 0M12 14.4c-2.4 2.4-4.4.8-4.4-1.2s2-2.4 4.4 0M14.4 12c2.4-2.4 3.6.4 2.4 2.4s-2.4 0-2.4-2.4M9.6 12c-2.4 2.4-3.6-.4-2.4-2.4s2.4 0 2.4 2.4"/>',
  'dumbbell': '<path d="M6.5 8.5v7M17.5 8.5v7M3 12h3.5M17.5 12H21"/><rect x="6.5" y="6" width="11" height="12" rx="2.4"/>',

  // 元信息
  'clock': '<circle cx="12" cy="12" r="8.5"/><path d="M12 7v5l3 2"/>',
  'star': '<path d="M12 3l2.9 5.9 6.5.9-4.7 4.6 1.1 6.5L12 18l-5.8 3 1.1-6.5L2.6 9.8l6.5-.9z"/>',
  'calendar': '<rect x="3" y="5" width="18" height="16" rx="2.5"/><path d="M3 10h18M8 3v4M16 3v4"/>',

  // 我的页
  'phone': '<path d="M5 4h4l2 5-2.5 1.5a12 12 0 0 0 5 5L15 13l5 2v4a2 2 0 0 1-2 2A16 16 0 0 1 3 6a2 2 0 0 1 2-2z"/>',
  'gear': '<circle cx="12" cy="12" r="3"/><path d="M12 2v3M12 19v3M2 12h3M19 12h3M4.9 4.9l2.1 2.1M17 17l2.1 2.1M19.1 4.9 17 7M7 17l-2.1 2.1"/>',
  'headset': '<path d="M4 14v-2a8 8 0 0 1 16 0v2"/><rect x="3" y="14" width="4" height="6" rx="1.5"/><rect x="17" y="14" width="4" height="6" rx="1.5"/><path d="M20 20a3 3 0 0 1-3 3h-3"/>',
  'wallet': '<rect x="3" y="6" width="18" height="13" rx="2.5"/><path d="M3 10h18M16 15h2"/>',
  'gift': '<rect x="4" y="10" width="16" height="11" rx="1.5"/><path d="M4 14h16M12 10v11M12 10c-3 0-4-2-4-3s1.5-3 4-1M12 10c3 0 4-2 4-3s-1.5-3-4-1"/>',
  'coin': '<circle cx="12" cy="12" r="8.5"/><path d="M12 8v8M9.5 10.5c0-1 1-1.8 2.5-1.8s2.5.8 2.5 1.8-1 1.5-2.5 1.5-2.5.8-2.5 1.8 1 1.8 2.5 1.8 2.5-.8 2.5-1.8"/>',
  'edit': '<path d="M4 20h4L20 8l-4-4L4 16z"/><path d="M14 6l4 4"/>',
  'loc': '<path d="M12 21s7-5.1 7-11a7 7 0 1 0-14 0c0 5.9 7 11 7 11z"/><circle cx="12" cy="10" r="2.6"/>',
  'back': '<path d="m15 6-6 6 6 6"/>',
}
</script>

<style scoped>
.icon {
  display: inline-block;
  vertical-align: middle;
}
</style>