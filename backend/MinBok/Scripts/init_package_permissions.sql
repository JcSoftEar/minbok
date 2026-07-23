-- Initialize PackagePermission data for all 5 packages
-- Run this after migration: dotnet ef database update

-- Free (Id=1): feature:booking
INSERT IGNORE INTO biz_package_permission (Id, CreateTime, PackageId, PermissionCode) VALUES
(1, '2026-01-01 00:00:00', 1, 'feature:booking');

-- Basic (Id=2): feature:booking, feature:scheduling, feature:staff, feature:client_miniapp
INSERT IGNORE INTO biz_package_permission (Id, CreateTime, PackageId, PermissionCode) VALUES
(2, '2026-01-01 00:00:00', 2, 'feature:booking'),
(3, '2026-01-01 00:00:00', 2, 'feature:scheduling'),
(4, '2026-01-01 00:00:00', 2, 'feature:staff'),
(5, '2026-01-01 00:00:00', 2, 'feature:client_miniapp');

-- Standard (Id=3): feature:booking, feature:scheduling, feature:staff, feature:client_miniapp, feature:store, feature:member, feature:report_basic
INSERT IGNORE INTO biz_package_permission (Id, CreateTime, PackageId, PermissionCode) VALUES
(6, '2026-01-01 00:00:00', 3, 'feature:booking'),
(7, '2026-01-01 00:00:00', 3, 'feature:scheduling'),
(8, '2026-01-01 00:00:00', 3, 'feature:staff'),
(9, '2026-01-01 00:00:00', 3, 'feature:client_miniapp'),
(10, '2026-01-01 00:00:00', 3, 'feature:store'),
(11, '2026-01-01 00:00:00', 3, 'feature:member'),
(12, '2026-01-01 00:00:00', 3, 'feature:report_basic');

-- Business (Id=4): feature:booking, feature:scheduling, feature:staff, feature:client_miniapp, feature:store, feature:member, feature:report_basic, feature:marketing
INSERT IGNORE INTO biz_package_permission (Id, CreateTime, PackageId, PermissionCode) VALUES
(13, '2026-01-01 00:00:00', 4, 'feature:booking'),
(14, '2026-01-01 00:00:00', 4, 'feature:scheduling'),
(15, '2026-01-01 00:00:00', 4, 'feature:staff'),
(16, '2026-01-01 00:00:00', 4, 'feature:client_miniapp'),
(17, '2026-01-01 00:00:00', 4, 'feature:store'),
(18, '2026-01-01 00:00:00', 4, 'feature:member'),
(19, '2026-01-01 00:00:00', 4, 'feature:report_basic'),
(20, '2026-01-01 00:00:00', 4, 'feature:marketing');

-- Enterprise (Id=5): all 10 modules
INSERT IGNORE INTO biz_package_permission (Id, CreateTime, PackageId, PermissionCode) VALUES
(21, '2026-01-01 00:00:00', 5, 'feature:booking'),
(22, '2026-01-01 00:00:00', 5, 'feature:scheduling'),
(23, '2026-01-01 00:00:00', 5, 'feature:staff'),
(24, '2026-01-01 00:00:00', 5, 'feature:client_miniapp'),
(25, '2026-01-01 00:00:00', 5, 'feature:store'),
(26, '2026-01-01 00:00:00', 5, 'feature:member'),
(27, '2026-01-01 00:00:00', 5, 'feature:report_basic'),
(28, '2026-01-01 00:00:00', 5, 'feature:marketing'),
(29, '2026-01-01 00:00:00', 5, 'feature:report_advanced'),
(30, '2026-01-01 00:00:00', 5, 'feature:api');
