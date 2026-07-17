# 租户用户管理 + 门店管理模块

## 后端
- **TenantUserController.cs**: 租户用户 CRUD + 重置密码接口
  - GET `/api/v1/tenant-users` - 分页查询
  - POST `/api/v1/tenant-users` - 新增
  - PUT `/api/v1/tenant-users/{id}` - 编辑
  - DELETE `/api/v1/tenant-users/{id}` - 删除
  - PUT `/api/v1/tenant-users/{id}/reset-password` - 重置密码为 123456
- **StoreController.cs**: 门店 CRUD 接口
  - GET `/api/v1/stores` - 分页查询
  - POST `/api/v1/stores` - 新增
  - PUT `/api/v1/stores/{id}` - 编辑
  - DELETE `/api/v1/stores/{id}` - 删除
- **TenantService.Create 改造**: 创建租户时自动创建租户管理员用户(默认 admin/123456，支持自定义)
- **Program.cs**: 注册 TenantUserService、StoreService
- **EF 迁移**: `AddTenantUserAndStore` 生成成功

## 前端
- **API 文件**: `src/api/tenant-users.js`, `src/api/stores.js`
- **页面**: `src/views/system/tenant-user/index.vue`, `src/views/system/store/index.vue`
- **路由**: 添加 `/system/tenant-users`(租户用户管理)、`/system/stores`(门店管理)
