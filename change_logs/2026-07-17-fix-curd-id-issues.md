# 修复 CRUD 中 Snowflake ID 精度丢失问题

## 问题描述
1. **更新请求体缺少 id** — 所有 PUT 接口请求体未包含实体 ID
2. **Snowflake ID 精度丢失** — JS 无法精确表示超过 `Number.MAX_SAFE_INTEGER` (9e15) 的 64 位 Snowflake ID，导致 CRUD 操作中的 ID 被截断/错误

## 修改内容

### 一、后端 - Long 转 String JSON 序列化

新增 `Common/LongToStringJsonConverter.cs` — 自定义 `JsonConverter<long>`，将所有 `long` 值序列化为字符串以保留精度（前端 JS 可精确解析字符串形式的 ID）

在 `Program.cs` 中注册全局：
```csharp
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new LongToStringJsonConverter());
})
```

### 二、后端 - DTO 增加 Id 字段

1. **UpdateTenantRequest** — 增加 `long? Id`
2. **UpdateUserRequest** — 增加 `long? Id`
3. **UpdateRoleRequest** — 增加 `long? Id`
4. **UpdatePermissionRequest** — 增加 `long? Id`

### 三、前端 - 更新调用传入 id

1. **tenant/index.vue** — `updateTenant` 加入 `id: editId.value`
2. **package/index.vue** — `updatePackage` 加入 `id: editId.value`
3. **user/index.vue** — `updateUser` 加入 `id: editId.value`
4. **role/index.vue** — `updateRole` 加入 `id: editId.value`
5. **permission/index.vue** — `updatePermission` 加入 `id: editId.value`

### 四、前端 - 适配字符串 ID 的对比

1. **tenant/index.vue** — `row.packageId === 5` 改为 `Number(row.packageId) === 5`
2. **tenant/index.vue** — `{...[row.packageId]}` 改为 `{...[Number(row.packageId)]}`
3. **tenant/index.vue** — `openPackageEdit` 中 `row.packageId ?? 0` 改为 `Number(row.packageId ?? 0)`
