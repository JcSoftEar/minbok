using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MinBok.Migrations
{
    /// <inheritdoc />
    public partial class AddPackageQuotaFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Use IF NOT EXISTS to handle the case where columns already exist
            // (e.g., manual migration or partial apply)
            migrationBuilder.Sql("ALTER TABLE sys_package ADD COLUMN IF NOT EXISTS DataRetentionDays int NOT NULL DEFAULT 0;");
            migrationBuilder.Sql("ALTER TABLE sys_package ADD COLUMN IF NOT EXISTS MaxAdminUsers int NOT NULL DEFAULT 0;");
            migrationBuilder.Sql("ALTER TABLE sys_package ADD COLUMN IF NOT EXISTS MaxDailyReservations int NOT NULL DEFAULT 0;");

            // UpdateData below is safe to re-run: it generates UPDATE statements on existing rows
            migrationBuilder.UpdateData(
                table: "sys_package",
                keyColumn: "Id",
                keyValue: 1L,
                columns: new[] { "DataRetentionDays", "Features", "MaxAdminUsers", "MaxDailyReservations", "MaxStaff" },
                values: new object[] { 7, "基础预约服务", 0, 10, 1 });

            migrationBuilder.UpdateData(
                table: "sys_package",
                keyColumn: "Id",
                keyValue: 2L,
                columns: new[] { "DataRetentionDays", "Features", "MaxAdminUsers", "MaxDailyReservations", "MaxServices", "MaxStaff", "MaxStores" },
                values: new object[] { 90, "预约管理,员工管理,排班管理,客户小程序", 1, 100, 20, 3, 1 });

            migrationBuilder.UpdateData(
                table: "sys_package",
                keyColumn: "Id",
                keyValue: 3L,
                columns: new[] { "DataRetentionDays", "Features", "MaxAdminUsers", "MaxDailyReservations", "MaxServices", "MaxStaff", "MaxStores" },
                values: new object[] { 365, "预约管理,员工管理,排班管理,多门店,会员管理,基础报表", 3, 500, 50, 10, 3 });

            migrationBuilder.UpdateData(
                table: "sys_package",
                keyColumn: "Id",
                keyValue: 4L,
                columns: new[] { "DataRetentionDays", "Features", "MaxAdminUsers", "MaxDailyReservations", "MaxServices", "MaxStaff", "MaxStores" },
                values: new object[] { 730, "全功能,多门店,营销活动,高级报表,会员管理", 10, 2000, 200, 50, 10 });

            migrationBuilder.UpdateData(
                table: "sys_package",
                keyColumn: "Id",
                keyValue: 5L,
                columns: new[] { "DataRetentionDays", "MaxAdminUsers", "MaxDailyReservations", "MaxServices", "MaxStaff", "MaxStores" },
                values: new object[] { -1, -1, -1, -1, -1, -1 });

            migrationBuilder.UpdateData(
                table: "sys_user",
                keyColumn: "Id",
                keyValue: 1L,
                column: "Password",
                value: "$2a$11$ueyds9K.y4PR3dF04KDWh.xconAdlKmGfjubfPXYjjxqU.PXKlKiG");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // PackagePermission seed data handled by AppDbContext (no DeleteData needed)
            migrationBuilder.DropColumn(
                name: "DataRetentionDays",
                table: "sys_package");

            migrationBuilder.DropColumn(
                name: "MaxAdminUsers",
                table: "sys_package");

            migrationBuilder.DropColumn(
                name: "MaxDailyReservations",
                table: "sys_package");

            migrationBuilder.UpdateData(
                table: "sys_package",
                keyColumn: "Id",
                keyValue: 1L,
                columns: new[] { "Features", "MaxStaff" },
                values: new object[] { "基础预约服务,单门店管理", 5 });

            migrationBuilder.UpdateData(
                table: "sys_package",
                keyColumn: "Id",
                keyValue: 2L,
                columns: new[] { "Features", "MaxServices", "MaxStaff", "MaxStores" },
                values: new object[] { "预约管理,员工管理,多门店支持(3个),基础数据统计", 50, 20, 3 });

            migrationBuilder.UpdateData(
                table: "sys_package",
                keyColumn: "Id",
                keyValue: 3L,
                columns: new[] { "Features", "MaxServices", "MaxStaff", "MaxStores" },
                values: new object[] { "预约管理,员工管理,多门店支持(10个),营销活动,数据统计,会员管理", 200, 50, 10 });

            migrationBuilder.UpdateData(
                table: "sys_package",
                keyColumn: "Id",
                keyValue: 4L,
                columns: new[] { "Features", "MaxServices", "MaxStaff", "MaxStores" },
                values: new object[] { "全功能开放,多门店支持(50个),批量操作,自定义品牌,API接口", 1000, 200, 50 });

            migrationBuilder.UpdateData(
                table: "sys_package",
                keyColumn: "Id",
                keyValue: 5L,
                columns: new[] { "MaxServices", "MaxStaff", "MaxStores" },
                values: new object[] { 99999, 99999, 999 });

            migrationBuilder.UpdateData(
                table: "sys_user",
                keyColumn: "Id",
                keyValue: 1L,
                column: "Password",
                value: "$2a$11$OSLfv/5vsthHR0uqPZeBSujvwgW6ccpLoE0v8BTGo2lJ0KCDMYoii");
        }
    }
}
