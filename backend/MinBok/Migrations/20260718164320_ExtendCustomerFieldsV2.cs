using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinBok.Migrations
{
    /// <inheritdoc />
    public partial class ExtendCustomerFieldsV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Avatar",
                table: "sys_customer",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<byte>(
                name: "Gender",
                table: "sys_customer",
                type: "tinyint unsigned",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastLoginTime",
                table: "sys_customer",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OpenId",
                table: "sys_customer",
                type: "varchar(64)",
                maxLength: 64,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "sys_user",
                keyColumn: "Id",
                keyValue: 1L,
                column: "Password",
                value: "$2a$11$m4BKgyWkUoTcOKGuLBzSTegRJ.yzOBOPHy/owiar.pOy.DPPZ7HtS");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Avatar",
                table: "sys_customer");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "sys_customer");

            migrationBuilder.DropColumn(
                name: "LastLoginTime",
                table: "sys_customer");

            migrationBuilder.DropColumn(
                name: "OpenId",
                table: "sys_customer");

            migrationBuilder.UpdateData(
                table: "sys_user",
                keyColumn: "Id",
                keyValue: 1L,
                column: "Password",
                value: "$2a$11$ELc.Y/xR.IkjNFPug3mVlua.oZ.Iad5RcD/Gqz0WFabZaCch7EXtO");
        }
    }
}
