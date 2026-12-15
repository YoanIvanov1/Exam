using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Exam.Migrations
{
    /// <inheritdoc />
    public partial class seedMoreMatches : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Matches",
                columns: new[] { "Id", "Date", "Location", "TeamAId", "TeamBId", "TournamentId", "WinnerTeamId" },
                values: new object[,]
                {
                    { 5, new DateTime(2027, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stadium A", 1, 3, 2, null },
                    { 6, new DateTime(2027, 4, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stadium B", 2, 4, 2, null },
                    { 7, new DateTime(2027, 4, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stadium C", 3, 4, 2, null },
                    { 8, new DateTime(2027, 4, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Stadium D", 1, 2, 2, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Matches",
                keyColumn: "Id",
                keyValue: 8);
        }
    }
}
