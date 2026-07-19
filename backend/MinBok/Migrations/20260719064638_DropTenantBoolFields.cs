using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinBok.Migrations
{
    /// <inheritdoc />
    public partial class DropTenantBoolFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HasCard",
                table: "sys_tenant_info");

            migrationBuilder.DropColumn(
                name: "HasMarketing",
                table: "sys_tenant_info");

            migrationBuilder.DropColumn(
                name: "HasMember",
                table: "sys_tenant_info");

            migrationBuilder.DropColumn(
                name: "HasMultiStore",
                table: "sys_tenant_info");

            migrationBuilder.DropColumn(
                name: "HasReport",
                table: "sys_tenant_info");

            migrationBuilder.DropColumn(
                name: "HasSchedule",
                table: "sys_tenant_info");

            migrationBuilder.UpdateData(
                table: "sys_user",
                keyColumn: "Id",
                keyValue: 1L,
                column: "Password",
                value: "$2a$11$jv1OXHCCju3BeTAwIozzW.z3mvzWgiRDStZJ5eYZR6XSpQE/qZoKK");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HasCard",
                table: "sys_tenant_info",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasMarketing",
                table: "sys_tenant_info",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasMember",
                table: "sys_tenant_info",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasMultiStore",
                table: "sys_tenant_info",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasReport",
                table: "sys_tenant_info",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasSchedule",
                table: "sys_tenant_info",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "sys_user",
                keyColumn: "Id",
                keyValue: 1L,
                column: "Password",
                value: "$2a$11$IO7uNZKEgGuUUVd/HUe3AOen/gM8jN00WkBsnJ4yMiHXpGwz.bLFW");
        }
    }
}
