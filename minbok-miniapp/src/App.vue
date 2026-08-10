<script setup lang="ts">
import { onLaunch } from "@dcloudio/uni-app";
import { useAuthStore } from "@/store/auth";
import { useTenantStore } from "@/store/tenant";
import { getToken } from "@/utils/request";

onLaunch((options) => {
  // 1. 从启动参数解析 tenantId（扫码进入场景，或 index.html 重写的 query）
  const queryTenantId = options?.query?.tenantId as string | undefined;
  if (queryTenantId) {
    const auth = useAuthStore();
    auth.setTenant(String(queryTenantId));
  }

  // 2. 拉取租户信息（仅在 tenantId 已设置时）
  const tenantStore = useTenantStore();
  if (!tenantStore.loaded) {
    const auth = useAuthStore();
    if (auth.tenantId) {
      tenantStore.fetchInfo().catch(() => {});
    }
  }

  // 3. 校验 token 有效性
  const token = getToken();
  if (token) {
    const auth = useAuthStore();
    auth.fetchProfile().catch(() => {});
  }
});
</script>
<style></style>
