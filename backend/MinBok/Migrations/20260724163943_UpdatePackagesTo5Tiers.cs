using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinBok.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePackagesTo5Tiers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "sys_package",
                keyColumn: "Id",
                keyValue: 1L,
                column: "Features",
                value: "feature:booking");

            migrationBuilder.UpdateData(
                table: "sys_package",
                keyColumn: "Id",
                keyValue: 2L,
                columns: new[] { "DataRetentionDays", "Description", "Features", "MaxAdminUsers", "MaxDailyReservations", "MaxServices", "MaxStaff", "MaxStores", "Name", "Price" },
                values: new object[] { 90, "适合小型店铺", "feature:booking,feature:staff", 1, 100, 20, 3, 1, "基础版", 99m });

            migrationBuilder.UpdateData(
                table: "sys_package",
                keyColumn: "Id",
                keyValue: 3L,
                columns: new[] { "DataRetentionDays", "Description", "Features", "MaxAdminUsers", "MaxDailyReservations", "MaxServices", "MaxStaff", "MaxStores", "Name", "Price" },
                values: new object[] { 365, "适合中型店铺", "feature:booking,feature:staff,feature:customer,feature:report_basic", 3, 500, 50, 10, 3, "标准版", 199m });

            migrationBuilder.UpdateData(
                table: "sys_package",
                keyColumn: "Id",
                keyValue: 4L,
                columns: new[] { "DataRetentionDays", "Description", "Features", "MaxAdminUsers", "MaxDailyReservations", "MaxServices", "MaxStaff", "MaxStores", "Name", "Price" },
                values: new object[] { 730, "适合大型连锁", "feature:booking,feature:staff,feature:customer,feature:report_basic,feature:client_miniapp,feature:member,feature:multi-store,feature:online_payment", 10, 2000, 200, 50, 10, "商务版", 399m });

            migrationBuilder.InsertData(
                table: "sys_package",
                columns: new[] { "Id", "CreateTime", "DataRetentionDays", "Description", "Features", "Level", "MaxAdminUsers", "MaxDailyReservations", "MaxServices", "MaxStaff", "MaxStores", "Name", "Price", "UpdateTime" },
                values: new object[] { 5L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), -1, "全功能开放", "feature:booking,feature:staff,feature:customer,feature:report_basic,feature:client_miniapp,feature:member,feature:multi-store,feature:online_payment,feature:user_role,feature:card,feature:marketing,feature:report_advanced,feature:api", 4, -1, -1, -1, -1, -1, "旗舰版", 599m, null });

            migrationBuilder.UpdateData(
                table: "sys_user",
                keyColumn: "Id",
                keyValue: 1L,
                column: "Password",
                value: "$2a$11$xhdL2RgzpzPcvFw9mMazHu/Qpa2pJWFeXx4evXsuiG.Zg1F7pS1vK");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "sys_package",
                keyColumn: "Id",
                keyValue: 5L);

            migrationBuilder.UpdateData(
                table: "sys_package",
                keyColumn: "Id",
                keyValue: 1L,
                column: "Features",
                value: "基础预约服务");

            migrationBuilder.UpdateData(
                table: "sys_package",
                keyColumn: "Id",
                keyValue: 2L,
                columns: new[] { "DataRetentionDays", "Description", "Features", "MaxAdminUsers", "MaxDailyReservations", "MaxServices", "MaxStaff", "MaxStores", "Name", "Price" },
                values: new object[] { 365, "适合中型店铺", "预约管理,员工管理,排班管理,客户管理,客户小程序,用户角色", 3, 500, 50, 10, 3, "标准版", 199m });

            migrationBuilder.UpdateData(
                table: "sys_package",
                keyColumn: "Id",
                keyValue: 3L,
                columns: new[] { "DataRetentionDays", "Description", "Features", "MaxAdminUsers", "MaxDailyReservations", "MaxServices", "MaxStaff", "MaxStores", "Name", "Price" },
                values: new object[] { 730, "适合大型连锁", "全功能,多门店,会员管理,基础报表", 10, 2000, 200, 50, 10, "商务版", 399m });

            migrationBuilder.UpdateData(
                table: "sys_package",
                keyColumn: "Id",
                keyValue: 4L,
                columns: new[] { "DataRetentionDays", "Description", "Features", "MaxAdminUsers", "MaxDailyReservations", "MaxServices", "MaxStaff", "MaxStores", "Name", "Price" },
                values: new object[] { -1, "适合集团客户", "全功能开放,不限门店,专属客服,定制开发,私有部署可选", -1, -1, -1, -1, -1, "企业版", 599m });

            migrationBuilder.UpdateData(
                table: "sys_user",
                keyColumn: "Id",
                keyValue: 1L,
                column: "Password",
                value: "$2a$11$Ud2Yn2yCE0OvRklzLW6T3up6YEmjJk3NfiPDijpoqBGDpGBlX79i.");
        }
    }
}
