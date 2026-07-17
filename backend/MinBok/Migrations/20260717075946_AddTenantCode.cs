using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinBok.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TenantCode",
                table: "sys_tenant_info",
                type: "varchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "sys_permission",
                keyColumn: "Id",
                keyValue: 36L,
                column: "ParentId",
                value: 46L);

            migrationBuilder.UpdateData(
                table: "sys_permission",
                keyColumn: "Id",
                keyValue: 41L,
                column: "ParentId",
                value: 46L);

            migrationBuilder.InsertData(
                table: "sys_permission",
                columns: new[] { "Id", "Code", "Component", "CreateTime", "Icon", "Name", "ParentId", "Path", "Sort", "Type", "UpdateTime", "Visible" },
                values: new object[] { 46L, "tenant", "Layout", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Avatar", "租户系统", 0L, "/tenant", 7, (byte)0, null, (byte)1 });

            migrationBuilder.UpdateData(
                table: "sys_user",
                keyColumn: "Id",
                keyValue: 1L,
                column: "Password",
                value: "$2a$11$36JqobPqGmWA0XlUHGVyE.yN5yT6BJ8A.l90dJYyit2NRr2AInSR.");

            migrationBuilder.InsertData(
                table: "sys_role_permission",
                columns: new[] { "Id", "PermissionId", "RoleId" },
                values: new object[] { 46L, 46L, 1L });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "sys_role_permission",
                keyColumn: "Id",
                keyValue: 46L);

            migrationBuilder.DeleteData(
                table: "sys_permission",
                keyColumn: "Id",
                keyValue: 46L);

            migrationBuilder.DropColumn(
                name: "TenantCode",
                table: "sys_tenant_info");

            migrationBuilder.UpdateData(
                table: "sys_permission",
                keyColumn: "Id",
                keyValue: 36L,
                column: "ParentId",
                value: 1L);

            migrationBuilder.UpdateData(
                table: "sys_permission",
                keyColumn: "Id",
                keyValue: 41L,
                column: "ParentId",
                value: 1L);

            migrationBuilder.UpdateData(
                table: "sys_user",
                keyColumn: "Id",
                keyValue: 1L,
                column: "Password",
                value: "$2a$11$fOLpjEPoPVMlbJZQzIuLpOiNrYzV0KXqomp679Yhb/sxNzjQzwsHK");
        }
    }
}
