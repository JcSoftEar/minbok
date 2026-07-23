using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MinBok.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantApproval : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE biz_tenant ADD COLUMN IF NOT EXISTS ApprovalTime datetime(6) NULL");
            migrationBuilder.Sql("ALTER TABLE biz_tenant ADD COLUMN IF NOT EXISTS ApproverId bigint NULL");

            migrationBuilder.DeleteData(
                table: "sys_permission",
                keyColumn: "Id",
                keyValue: 54L);

            migrationBuilder.DeleteData(
                table: "sys_permission",
                keyColumn: "Id",
                keyValue: 55L);

            migrationBuilder.DeleteData(
                table: "sys_permission",
                keyColumn: "Id",
                keyValue: 56L);

            migrationBuilder.DeleteData(
                table: "sys_permission",
                keyColumn: "Id",
                keyValue: 57L);

            migrationBuilder.DeleteData(
                table: "sys_permission",
                keyColumn: "Id",
                keyValue: 58L);

            migrationBuilder.DeleteData(
                table: "sys_permission",
                keyColumn: "Id",
                keyValue: 59L);

            migrationBuilder.UpdateData(
                table: "sys_user",
                keyColumn: "Id",
                keyValue: 1L,
                column: "Password",
                value: "$2a$11$L09W1gZ.DUk6yGmCm7l5MODka9UO/ktjlp1Ag2R3QvWoMyG9xOzpC");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE biz_tenant DROP COLUMN IF EXISTS ApprovalTime");
            migrationBuilder.Sql("ALTER TABLE biz_tenant DROP COLUMN IF EXISTS ApproverId");

            migrationBuilder.InsertData(
                table: "sys_permission",
                columns: new[] { "Id", "Code", "Component", "CreateTime", "Icon", "Name", "ParentId", "Path", "Sort", "Type", "UpdateTime", "Visible" },
                values: new object[,]
                {
                    { 54L, "system:tenant-approval", "system/tenant-approval/index", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Finished", "租户审批", 1L, "/system/tenant-approval", 11, (byte)0, null, (byte)1 },
                    { 55L, "system:tenant-approval:query", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "查询租户审批", 54L, null, 0, (byte)1, null, (byte)0 },
                    { 56L, "system:tenant-approval:approve", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "审批租户", 54L, null, 1, (byte)1, null, (byte)0 },
                    { 57L, "system:notification", "system/config/notification", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Bell", "通知配置", 25L, "/system/notification", 5, (byte)0, null, (byte)1 },
                    { 58L, "system:notification:query", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "查询通知配置", 57L, null, 0, (byte)1, null, (byte)0 },
                    { 59L, "system:notification:edit", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "编辑通知配置", 57L, null, 1, (byte)1, null, (byte)0 }
                });

            migrationBuilder.UpdateData(
                table: "sys_user",
                keyColumn: "Id",
                keyValue: 1L,
                column: "Password",
                value: "$2a$11$zKRCRFJetp1g2FfRVt22Iud5yo2bL6OewkzqlRUmFpAmYXxVmhIcW");
        }
    }
}
