using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRM_V5_API.Migrations
{
    public partial class updateAttachement : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "FormSubmissions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 2, 17, 12, 8, 23, 306, DateTimeKind.Utc).AddTicks(9237));

            migrationBuilder.UpdateData(
                table: "FormSubmissions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 2, 17, 12, 8, 23, 306, DateTimeKind.Utc).AddTicks(9243));
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "FormSubmissions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 2, 17, 11, 29, 13, 402, DateTimeKind.Utc).AddTicks(7524));

            migrationBuilder.UpdateData(
                table: "FormSubmissions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 2, 17, 11, 29, 13, 402, DateTimeKind.Utc).AddTicks(7528));
        }
    }
}
