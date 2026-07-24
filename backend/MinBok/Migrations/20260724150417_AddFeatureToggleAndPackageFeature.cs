using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MinBok.Migrations
{
    /// <inheritdoc />
    public partial class AddFeatureToggleAndPackageFeature : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 1L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 2L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 3L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 4L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 5L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 6L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 7L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 8L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 9L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 10L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 11L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 12L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 13L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 14L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 15L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 16L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 17L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 18L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 19L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 20L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 21L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 22L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 23L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 24L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 25L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 26L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 27L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 28L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 29L);

            migrationBuilder.DeleteData(
                table: "biz_package_permission",
                keyColumn: "Id",
                keyValue: 30L);

            migrationBuilder.CreateTable(
                name: "biz_feature_toggle",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Code = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Icon = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Sort = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_biz_feature_toggle", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "biz_package_feature",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    PackageId = table.Column<long>(type: "bigint", nullable: false),
                    FeatureCode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CreateTime = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_biz_package_feature", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "sys_user",
                keyColumn: "Id",
                keyValue: 1L,
                column: "Password",
                value: "$2a$11$Eu95LsneXZ1nsPV5VWqTxOjFLZRX4Dfxt8cKFRZbSSDtqEh00WsRW");

            migrationBuilder.CreateIndex(
                name: "IX_biz_feature_toggle_Code",
                table: "biz_feature_toggle",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_biz_package_feature_PackageId_FeatureCode",
                table: "biz_package_feature",
                columns: new[] { "PackageId", "FeatureCode" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "biz_feature_toggle");

            migrationBuilder.DropTable(
                name: "biz_package_feature");

            migrationBuilder.InsertData(
                table: "biz_package_permission",
                columns: new[] { "Id", "CreateTime", "PackageId", "PermissionCode" },
                values: new object[,]
                {
                    { 1L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1L, "feature:booking" },
                    { 2L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2L, "feature:booking" },
                    { 3L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2L, "feature:scheduling" },
                    { 4L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2L, "feature:staff" },
                    { 5L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2L, "feature:client_miniapp" },
                    { 6L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3L, "feature:booking" },
                    { 7L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3L, "feature:scheduling" },
                    { 8L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3L, "feature:staff" },
                    { 9L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3L, "feature:client_miniapp" },
                    { 10L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3L, "feature:store" },
                    { 11L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3L, "feature:member" },
                    { 12L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3L, "feature:report_basic" },
                    { 13L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4L, "feature:booking" },
                    { 14L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4L, "feature:scheduling" },
                    { 15L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4L, "feature:staff" },
                    { 16L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4L, "feature:client_miniapp" },
                    { 17L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4L, "feature:store" },
                    { 18L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4L, "feature:member" },
                    { 19L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4L, "feature:report_basic" },
                    { 20L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 4L, "feature:marketing" },
                    { 21L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5L, "feature:booking" },
                    { 22L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5L, "feature:scheduling" },
                    { 23L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5L, "feature:staff" },
                    { 24L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5L, "feature:client_miniapp" },
                    { 25L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5L, "feature:store" },
                    { 26L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5L, "feature:member" },
                    { 27L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5L, "feature:report_basic" },
                    { 28L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5L, "feature:marketing" },
                    { 29L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5L, "feature:report_advanced" },
                    { 30L, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5L, "feature:api" }
                });

            migrationBuilder.UpdateData(
                table: "sys_user",
                keyColumn: "Id",
                keyValue: 1L,
                column: "Password",
                value: "$2a$11$ueyds9K.y4PR3dF04KDWh.xconAdlKmGfjubfPXYjjxqU.PXKlKiG");
        }
    }
}
