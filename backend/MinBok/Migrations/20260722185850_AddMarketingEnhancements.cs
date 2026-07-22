using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinBok.Migrations
{
    /// <inheritdoc />
    public partial class AddMarketingEnhancements : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "LimitPerUser",
                table: "biz_coupon",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "biz_activity_service_item",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    TenantId = table.Column<long>(type: "bigint", nullable: false),
                    ActivityId = table.Column<long>(type: "bigint", nullable: false),
                    ServiceItemId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_biz_activity_service_item", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "biz_user_coupon",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    TenantId = table.Column<long>(type: "bigint", nullable: false),
                    CouponId = table.Column<long>(type: "bigint", nullable: false),
                    CustomerId = table.Column<long>(type: "bigint", nullable: false),
                    ClaimTime = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UseTime = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    Status = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    ReservationId = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_biz_user_coupon", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "sys_user",
                keyColumn: "Id",
                keyValue: 1L,
                column: "Password",
                value: "$2a$11$OSLfv/5vsthHR0uqPZeBSujvwgW6ccpLoE0v8BTGo2lJ0KCDMYoii");

            migrationBuilder.CreateIndex(
                name: "IX_biz_activity_service_item_ActivityId_ServiceItemId",
                table: "biz_activity_service_item",
                columns: new[] { "ActivityId", "ServiceItemId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_biz_activity_service_item_TenantId_ActivityId",
                table: "biz_activity_service_item",
                columns: new[] { "TenantId", "ActivityId" });

            migrationBuilder.CreateIndex(
                name: "IX_biz_user_coupon_TenantId_CouponId",
                table: "biz_user_coupon",
                columns: new[] { "TenantId", "CouponId" });

            migrationBuilder.CreateIndex(
                name: "IX_biz_user_coupon_TenantId_CustomerId_Status",
                table: "biz_user_coupon",
                columns: new[] { "TenantId", "CustomerId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_biz_user_coupon_TenantId_Status",
                table: "biz_user_coupon",
                columns: new[] { "TenantId", "Status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "biz_activity_service_item");

            migrationBuilder.DropTable(
                name: "biz_user_coupon");

            migrationBuilder.DropColumn(
                name: "LimitPerUser",
                table: "biz_coupon");

            migrationBuilder.UpdateData(
                table: "sys_user",
                keyColumn: "Id",
                keyValue: 1L,
                column: "Password",
                value: "$2a$11$IAiaazWBtWGXUBEb5K3J3Om.wRREQdalMPeWobe4JiK/cheMRz6g2");
        }
    }
}
