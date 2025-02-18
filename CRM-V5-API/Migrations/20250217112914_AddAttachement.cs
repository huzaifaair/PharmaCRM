using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CRM_V5_API.Migrations
{
    public partial class AddAttachement : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "doctor_attachments",
                schema: "public",
                columns: table => new
                {
                    attachmentid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    doctorid = table.Column<int>(type: "integer", nullable: false),
                    filename = table.Column<string>(type: "text", nullable: false),
                    filepath = table.Column<string>(type: "text", nullable: false),
                    attachment_type = table.Column<string>(type: "text", nullable: false),
                    uploadeddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_doctor_attachments", x => x.attachmentid);
                    table.ForeignKey(
                        name: "FK_doctor_attachments_das_doctor_doctorid",
                        column: x => x.doctorid,
                        principalSchema: "public",
                        principalTable: "das_doctor",
                        principalColumn: "doctorid",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_doctor_attachments_doctorid",
                schema: "public",
                table: "doctor_attachments",
                column: "doctorid");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "doctor_attachments",
                schema: "public");

            migrationBuilder.UpdateData(
                table: "FormSubmissions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 2, 14, 20, 32, 24, 650, DateTimeKind.Utc).AddTicks(4813));

            migrationBuilder.UpdateData(
                table: "FormSubmissions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 2, 14, 20, 32, 24, 650, DateTimeKind.Utc).AddTicks(4820));
        }
    }
}
