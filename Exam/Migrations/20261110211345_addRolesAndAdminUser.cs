using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Exam.Migrations
{
    /// <inheritdoc />
    public partial class addRolesAndAdminUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "1db653cc-9b44-4616-9e90-dde95018e415", "3b04c634-f827-41af-9515-bee7c14a4588", "Administrator", "ADMINISTRATOR" },
                    { "e5813707-b718-4eec-9cdc-b2be4034955a", "b16f7f3d-bff6-472d-9bc6-539fcf9ae56c", "User", "USER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName", "WalletBalance" },
                values: new object[] { "9e58066f-d7ab-405f-9637-513808e8b9fa", 0, "c2f8a3e1-5d4b-4f6a-9e7c-1b2d3e4f5a6b", "admin@esports.com", true, false, null, "ADMIN@ESPORTS.COM", "ADMIN@ESPORTS.COM", "AQAAAAIAAYagAAAAEM3pe8igR+kGkAMuCszDygOc4BmeF7dpc0MTMSPM6jshwwhrC5tS8ODbwQmb1Mf75Q==", null, false, "7a04b3cf-b558-4bdf-8ac6-cad4f6460104", false, "admin@esports.com", 5000 });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "1db653cc-9b44-4616-9e90-dde95018e415", "9e58066f-d7ab-405f-9637-513808e8b9fa" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "e5813707-b718-4eec-9cdc-b2be4034955a");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "1db653cc-9b44-4616-9e90-dde95018e415", "9e58066f-d7ab-405f-9637-513808e8b9fa" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1db653cc-9b44-4616-9e90-dde95018e415");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "9e58066f-d7ab-405f-9637-513808e8b9fa");
        }
    }
}
