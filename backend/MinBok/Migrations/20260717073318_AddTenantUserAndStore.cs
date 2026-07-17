using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MinBok.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantUserAndStore : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sys_store",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    TenantId = table.Column<long>(type: "bigint", nullable: false),
                    StoreName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ContactName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ContactPhone = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Address = table.Column<string>(type: "varchar(300)", maxLength: 300, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    BusinessHours = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Status = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sys_store", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "sys_tenant_user",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    TenantId = table.Column<long>(type: "bigint", nullable: false),
                    Username = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Password = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RealName = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Phone = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Email = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Status = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sys_tenant_user", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "sys_permission",
                columns: new[] { "Id", "Code", "Component", "CreateTime", "Icon", "Name", "ParentId", "Path", "Sort", "Type", "UpdateTime", "Visible" },
                values: new object[,]
                {
                    { 36L, "system:tenant-user", "system/tenant-user/index", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "User", "租户用户管理", 1L, "/system/tenant-users", 8, (byte)0, null, (byte)1 },
                    { 37L, "system:tenant-user:query", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "查询租户用户", 36L, null, 0, (byte)1, null, (byte)0 },
                    { 38L, "system:tenant-user:add", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "新增租户用户", 36L, null, 1, (byte)1, null, (byte)0 },
                    { 39L, "system:tenant-user:edit", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "编辑租户用户", 36L, null, 2, (byte)1, null, (byte)0 },
                    { 40L, "system:tenant-user:delete", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "删除租户用户", 36L, null, 3, (byte)1, null, (byte)0 },
                    { 41L, "system:store", "system/store/index", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Shop", "门店管理", 1L, "/system/stores", 9, (byte)0, null, (byte)1 },
                    { 42L, "system:store:query", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "查询门店", 41L, null, 0, (byte)1, null, (byte)0 },
                    { 43L, "system:store:add", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "新增门店", 41L, null, 1, (byte)1, null, (byte)0 },
                    { 44L, "system:store:edit", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "编辑门店", 41L, null, 2, (byte)1, null, (byte)0 },
                    { 45L, "system:store:delete", null, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "删除门店", 41L, null, 3, (byte)1, null, (byte)0 }
                });

            migrationBuilder.UpdateData(
                table: "sys_user",
                keyColumn: "Id",
                keyValue: 1L,
                column: "Password",
                value: "$2a$11$fOLpjEPoPVMlbJZQzIuLpOiNrYzV0KXqomp679Yhb/sxNzjQzwsHK");

            migrationBuilder.InsertData(
                table: "sys_role_permission",
                columns: new[] { "Id", "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { 36L, 36L, 1L },
                    { 37L, 37L, 1L },
                    { 38L, 38L, 1L },
                    { 39L, 39L, 1L },
                    { 40L, 40L, 1L },
                    { 41L, 41L, 1L },
                    { 42L, 42L, 1L },
                    { 43L, 43L, 1L },
                    { 44L, 44L, 1L },
                    { 45L, 45L, 1L }
                });

            migrationBuilder.CreateIndex(
                name: "IX_sys_store_TenantId_StoreName",
                table: "sys_store",
                columns: new[] { "TenantId", "StoreName" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sys_tenant_user_TenantId_Username",
                table: "sys_tenant_user",
                columns: new[] { "TenantId", "Username" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sys_store");

            migrationBuilder.DropTable(
                name: "sys_tenant_user");

            migrationBuilder.DeleteData(
                table: "sys_role_permission",
                keyColumn: "Id",
                keyValue: 36L);

            migrationBuilder.DeleteData(
                table: "sys_role_permission",
                keyColumn: "Id",
                keyValue: 37L);

            migrationBuilder.DeleteData(
                table: "sys_role_permission",
                keyColumn: "Id",
                keyValue: 38L);

            migrationBuilder.DeleteData(
                table: "sys_role_permission",
                keyColumn: "Id",
                keyValue: 39L);

            migrationBuilder.DeleteData(
                table: "sys_role_permission",
                keyColumn: "Id",
                keyValue: 40L);

            migrationBuilder.DeleteData(
                table: "sys_role_permission",
                keyColumn: "Id",
                keyValue: 41L);

            migrationBuilder.DeleteData(
                table: "sys_role_permission",
                keyColumn: "Id",
                keyValue: 42L);

            migrationBuilder.DeleteData(
                table: "sys_role_permission",
                keyColumn: "Id",
                keyValue: 43L);

            migrationBuilder.DeleteData(
                table: "sys_role_permission",
                keyColumn: "Id",
                keyValue: 44L);

            migrationBuilder.DeleteData(
                table: "sys_role_permission",
                keyColumn: "Id",
                keyValue: 45L);

            migrationBuilder.DeleteData(
                table: "sys_permission",
                keyColumn: "Id",
                keyValue: 36L);

            migrationBuilder.DeleteData(
                table: "sys_permission",
                keyColumn: "Id",
                keyValue: 37L);

            migrationBuilder.DeleteData(
                table: "sys_permission",
                keyColumn: "Id",
                keyValue: 38L);

            migrationBuilder.DeleteData(
                table: "sys_permission",
                keyColumn: "Id",
                keyValue: 39L);

            migrationBuilder.DeleteData(
                table: "sys_permission",
                keyColumn: "Id",
                keyValue: 40L);

            migrationBuilder.DeleteData(
                table: "sys_permission",
                keyColumn: "Id",
                keyValue: 41L);

            migrationBuilder.DeleteData(
                table: "sys_permission",
                keyColumn: "Id",
                keyValue: 42L);

            migrationBuilder.DeleteData(
                table: "sys_permission",
                keyColumn: "Id",
                keyValue: 43L);

            migrationBuilder.DeleteData(
                table: "sys_permission",
                keyColumn: "Id",
                keyValue: 44L);

            migrationBuilder.DeleteData(
                table: "sys_permission",
                keyColumn: "Id",
                keyValue: 45L);

            migrationBuilder.UpdateData(
                table: "sys_user",
                keyColumn: "Id",
                keyValue: 1L,
                column: "Password",
                value: "$2a$11$mBwlJbMqU5g6ybSVLfX9h.WVrvakpMBYLrLsjzgewmQnG/O2ENnd.");
        }
    }
}
