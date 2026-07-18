-- MinBok 数据库重建脚本
-- 用法: mysql -h 192.168.31.107 -u minbok -p minbok < 此文件
-- 然后重启 API 自动重建表结构 + 种子数据

SET FOREIGN_KEY_CHECKS = 0;

-- 业务表
DROP TABLE IF EXISTS sys_reservation_item;
DROP TABLE IF EXISTS sys_reservation;
DROP TABLE IF EXISTS sys_customer;
DROP TABLE IF EXISTS sys_staff_schedule;
DROP TABLE IF EXISTS sys_staff;
DROP TABLE IF EXISTS sys_store_service;
DROP TABLE IF EXISTS sys_service_item;
DROP TABLE IF EXISTS sys_service_category;
DROP TABLE IF EXISTS sys_store;

-- 租户权限表
DROP TABLE IF EXISTS sys_tenant_role_permission;
DROP TABLE IF EXISTS sys_tenant_role;
DROP TABLE IF EXISTS sys_tenant_user;
DROP TABLE IF EXISTS sys_tenant_info;

-- 平台权限表
DROP TABLE IF EXISTS sys_role_permission;
DROP TABLE IF EXISTS sys_user_role;
DROP TABLE IF EXISTS sys_permission;
DROP TABLE IF EXISTS sys_role;
DROP TABLE IF EXISTS sys_user;

-- 系统表
DROP TABLE IF EXISTS sys_config;
DROP TABLE IF EXISTS sys_package;
DROP TABLE IF EXISTS sys_operation_log;
DROP TABLE IF EXISTS sys_exception_log;

-- EF Core Migration 历史表
DROP TABLE IF EXISTS __EFMigrationsHistory;

SET FOREIGN_KEY_CHECKS = 1;

-- 确认
SELECT 'Database reset complete. Tables dropped: ' AS status,
       (SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = DATABASE()) AS remaining_tables;