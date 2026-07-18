# 修复租户到期时间时区错位问题

## 问题

在商户平台 `system/tenants` 编辑租户时，el-date-picker 选择"7月8日"，但保存到数据库后实际存储的是"7月7日"。

## 根因分析

el-date-picker 默认返回本地 `Date` 对象，axios 通过 `JSON.stringify` 序列化时调用 `Date.prototype.toISOString()`，将本地时间转为 UTC 字符串：

| 步骤 | 值 |
|------|------|
| 用户选择 | 本地时间 `2026-07-08 00:00:00` (中国 UTC+8) |
| `toISOString()` 转换 | `"2026-07-07T16:00:00.000Z"` (UTC) |
| 后端接收并反序列化 | `DateTime(2026-07-07T16:00:00, Kind=Utc)` |
| MySQL 存储 | `2026-07-07 16:00:00`（丢失时区信息） |
| 后端读取返回 | `"2026-07-07T16:00:00"`（Kind=Unspecified，无 Z） |
| 前端 `new Date()` 解析 | 本地时间 `2026-07-07 16:00:00`（无 Z 时按本地解析） |
| el-date-picker 显示 | `2026-07-07` |

时间来回转换导致日期"前一天"。

## 修复方案

前端用 `value-format="YYYY-MM-DD"` 让 el-date-picker 直接产出日期字符串，绕开 `toISOString()` 转换；同时把后端返回的 DateTime 字符串通过 `Date` 对象重新取本地年月日。

## 改动清单

### 1. 前端 `frontend/src/views/system/tenant/index.vue`

**el-date-picker 加 `value-format`**（两处）：

```vue
<el-date-picker v-model="form.packageExpireTime" type="date" 
  placeholder="选择到期时间" style="width: 100%" 
  value-format="YYYY-MM-DD" />
```

- 租户编辑表单中的"到期时间"
- "设置套餐"对话框中的"到期时间"

**新增 `formatDateToYYYYMMDD(dateStr)` 工具函数**：

```js
function formatDateToYYYYMMDD(dateStr) {
  if (!dateStr) return null
  const d = new Date(dateStr)
  if (isNaN(d.getTime())) return null
  const year = d.getFullYear()
  const month = String(d.getMonth() + 1).padStart(2, '0')
  const day = String(d.getDate()).padStart(2, '0')
  return `${year}-${month}-${day}`
}
```

通过 `Date` 对象取本地 `getFullYear/getMonth/getDate`，对带时区（Z）和不带时区的字符串都能正确处理。

**`openEdit` 和 `openPackageEdit` 改用工具函数**：

```js
// 之前：form.packageExpireTime = row.packageExpireTime ? new Date(row.packageExpireTime) : null
form.packageExpireTime = formatDateToYYYYMMDD(row.packageExpireTime)
```

提交时 `form.packageExpireTime` 已经是 `"2026-07-08"` 字符串，无需再处理。

### 2. 后端 `backend/MinBok/Services/Tenant/TenantAuthService.cs`

到期比较从 `DateTime.UtcNow` 改为 `DateTime.Now`：

```csharp
// 之前：if (tenant.PackageExpireTime.HasValue && tenant.PackageExpireTime.Value.AddDays(1) < DateTime.UtcNow)
if (tenant.PackageExpireTime.HasValue && tenant.PackageExpireTime.Value.AddDays(1) < DateTime.Now)
```

**原因:** 前端现在传 `"2026-07-08"` 字符串，后端反序列化为 `DateTime(2026-07-08T00:00:00, Kind=Unspecified)`，表示用户选择的本地日期。`DateTime.Now` 是本地时间，与之同尺度比较；`DateTime.UtcNow` 是 UTC，会多出 8 小时时差导致提前到期。

## 修复后流程

| 步骤 | 值 |
|------|------|
| 用户选择 | `2026-07-08` |
| `value-format` 产出 | `"2026-07-08"`（字符串） |
| 后端反序列化 | `DateTime(2026-07-08T00:00:00, Kind=Unspecified)` |
| MySQL 存储 | `2026-07-08 00:00:00` |
| 后端读取返回 | `"2026-07-08T00:00:00"` |
| `formatDateToYYYYMMDD` 转换 | `"2026-07-08"` |
| el-date-picker 显示 | `2026-07-08` ✓ |

## 验证

- `cd backend/MinBok && dotnet build` - 后端编译通过
- `cd frontend && npm run build` - 前端构建通过（585ms）

## 注意事项

- 服务器时区必须与目标用户时区一致（中国 UTC+8），`DateTime.Now` 才能正确表示用户所在地的当前时间
- 此修复仅处理 `tenant/index.vue` 的到期时间字段，其他模块（如租户用户、套餐分配）若存在同样问题可参照修复
