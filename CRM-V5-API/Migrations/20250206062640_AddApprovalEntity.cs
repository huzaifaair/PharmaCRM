using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CRM_V5_API.Migrations
{
    public partial class AddApprovalEntity : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Approvals",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FormSubmissionId = table.Column<int>(type: "integer", nullable: true),
                    UserIdAssignedTo = table.Column<int>(type: "integer", nullable: true),
                    UserIdAssignedBy = table.Column<int>(type: "integer", nullable: true),
                    IsApproved = table.Column<bool>(type: "boolean", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Approvals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Approvals_Users_UserIdAssignedBy",
                        column: x => x.UserIdAssignedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Approvals_Users_UserIdAssignedTo",
                        column: x => x.UserIdAssignedTo,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Approvals",
                columns: new[] { "Id", "FormSubmissionId", "IsApproved", "UserIdAssignedBy", "UserIdAssignedTo" },
                values: new object[,]
                {
                    { 1, 1, true, 2, 1 },
                    { 2, 2, false, 1, 2 }
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_Approvals_UserIdAssignedBy",
                table: "Approvals",
                column: "UserIdAssignedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Approvals_UserIdAssignedTo",
                table: "Approvals",
                column: "UserIdAssignedTo");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Approvals");

            migrationBuilder.UpdateData(
                table: "FormSubmissions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 2, 4, 9, 8, 49, 81, DateTimeKind.Utc).AddTicks(6796));

            migrationBuilder.UpdateData(
                table: "FormSubmissions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 2, 4, 9, 8, 49, 81, DateTimeKind.Utc).AddTicks(6801));
        }
    }
}
