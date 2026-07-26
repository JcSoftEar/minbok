# DataSeeder 套餐权限和功能绑定修复

## 问题
`biz_package_permission` 和 `biz_package_feature` 表始终为空，`EnsurePackagePermissionsAsync()` 和 `EnsurePackageFeaturesAsync()` 方法未成功写入数据。

## 修复内容
1. **`SeedAsync` 方法** — 每个步骤包裹 try-catch，避免一个步骤失败导致后续步骤不执行，异常输出到 Console
2. **`EnsureTenantPermissionCatalogAsync`** — 添加执行流程日志，追踪各子步骤完成情况
3. **`EnsureTenantPermissionsAsync`** — 添加 try-catch 和 Console 日志，输出种子数据量、已有数据量、待新增数据量、SaveChanges 写入行数
4. **`EnsurePackagePermissionsAsync`** — 同上，添加完整异常捕获和日志
5. **`EnsurePackageFeaturesAsync`** — 同上，添加完整异常捕获和日志

## 日志输出示例
```
[DataSeeder] EnsureTenantPermissionCatalogAsync 开始
[DataSeeder] EnsureTenantPermissionsAsync: 种子数据=63 条
[DataSeeder] EnsureTenantPermissionsAsync: 已有=0 条
[DataSeeder] EnsureTenantPermissionsAsync: 待新增=63 条
[DataSeeder] EnsureTenantPermissionsAsync: SaveChangesAsync 写入=63 行
[DataSeeder] EnsureTenantPermissionsAsync 完成
[DataSeeder] EnsurePackagePermissionsAsync: 种子数据=64 条
[DataSeeder] EnsurePackagePermissionsAsync: 已有=0 条
[DataSeeder] EnsurePackagePermissionsAsync: 待新增=64 条
[DataSeeder] EnsurePackagePermissionsAsync: SaveChangesAsync 写入=64 行
[DataSeeder] EnsurePackagePermissionsAsync 完成
[DataSeeder] EnsurePackageFeaturesAsync: 种子数据=29 条
[DataSeeder] EnsurePackageFeaturesAsync: 已有=0 条
[DataSeeder] EnsurePackageFeaturesAsync: 待新增=29 条
[DataSeeder] EnsurePackageFeaturesAsync: SaveChangesAsync 写入=29 行
[DataSeeder] EnsurePackageFeaturesAsync 完成
```

## 潜在根因分析
- 日志可帮助判断是 `SaveChangesAsync` 抛异常、还是 `ToListAsync` 在 SQLite 下行为异常、还是 `AddRange` 后的唯一索引冲突
- 如果异常存在，Console 会输出异常类型、消息和堆栈