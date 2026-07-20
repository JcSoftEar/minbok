using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinBok.Migrations
{
    /// <inheritdoc />
    public partial class AddReminderSentColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ReminderSent",
                table: "tenant_reservation",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "sys_user",
                keyColumn: "Id",
                keyValue: 1L,
                column: "Password",
                value: "$2a$11$pto/.EVmIQzILwiVcsDXvOedfq..zTuh3YnsGCv2JLefVOLDXD6T6");

            migrationBuilder.CreateIndex(
                name: "IX_tenant_reservation_item_ReservationId",
                table: "tenant_reservation_item",
                column: "ReservationId");

            migrationBuilder.AddForeignKey(
                name: "FK_tenant_reservation_item_tenant_reservation_ReservationId",
                table: "tenant_reservation_item",
                column: "ReservationId",
                principalTable: "tenant_reservation",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tenant_reservation_item_tenant_reservation_ReservationId",
                table: "tenant_reservation_item");

            migrationBuilder.DropIndex(
                name: "IX_tenant_reservation_item_ReservationId",
                table: "tenant_reservation_item");

            migrationBuilder.DropColumn(
                name: "ReminderSent",
                table: "tenant_reservation");

            migrationBuilder.UpdateData(
                table: "sys_user",
                keyColumn: "Id",
                keyValue: 1L,
                column: "Password",
                value: "$2a$11$IOHtQZRi0dgUtUZCMFlayuWqzEqL/jupv8hnC.UaAn75YHuMtT0HG");
        }
    }
}
