# 租户系统菜单 + 运行时 DataSeeder

## 改动
- **新增 `Data/DataSeeder.cs`**: 运行时种子数据管理器，支持已有数据库的 upsert
  - `SeedPermissionsAsync()` — 按固定 ID 插入/更新种子权限
  - `FixExistingPermissionsAsync()` — 修正已有权限的 parentId（36→46, 41→46）
  - `EnsureRolePermissionsAsync()` — 确保 super_admin 角色拥有新权限
- **修改 `Data/AppDbContext.cs`**:
  - 新增 Permission ID 46（租户系统，parentId=0）
  - 租户用户管理(36) parentId 改到 46
  - 门店管理(41) parentId 改到 46
  - RolePermission 循环上限 45→46
- **修改 `Program.cs`**: 注册 DataSeeder 为 scoped，迁移后调用 SeedAsync()

## 规范
后续租户业务模块的菜单挂到"租户系统"下（parentId=46），权限 code 前缀用 `tenant:`。新种子数据需同时在 AppDbContext.SeedData 和 DataSeeder 中处理。
