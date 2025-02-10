using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRM_V5_API.Migrations
{
    public partial class AutoIncrementForEntities : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "FormSubmissions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 2, 7, 13, 11, 35, 370, DateTimeKind.Utc).AddTicks(7563));

            migrationBuilder.UpdateData(
                table: "FormSubmissions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 2, 7, 13, 11, 35, 370, DateTimeKind.Utc).AddTicks(7567));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "FormSubmissions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 2, 6, 6, 26, 39, 206, DateTimeKind.Utc).AddTicks(8546));

            migrationBuilder.UpdateData(
                table: "FormSubmissions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 2, 6, 6, 26, 39, 206, DateTimeKind.Utc).AddTicks(8554));
        }
    }
}
