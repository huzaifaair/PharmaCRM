using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CRM_V5_API.Migrations
{
    public partial class SeedDoctorForm : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Fields",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FieldName = table.Column<string>(type: "text", nullable: true),
                    FieldType = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fields", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Forms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FormName = table.Column<string>(type: "text", nullable: true),
                    Type = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Forms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: true),
                    Email = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FieldOptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: true),
                    FieldId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FieldOptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FieldOptions_Fields_FieldId",
                        column: x => x.FieldId,
                        principalTable: "Fields",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FormFields",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FieldId = table.Column<int>(type: "integer", nullable: true),
                    FormId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormFields", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FormFields_Fields_FieldId",
                        column: x => x.FieldId,
                        principalTable: "Fields",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FormFields_Forms_FormId",
                        column: x => x.FormId,
                        principalTable: "Forms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FormSubmissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FormId = table.Column<int>(type: "integer", nullable: true),
                    CreatedBy = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EntityId = table.Column<int>(type: "integer", nullable: true),
                    SubmittedBy = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormSubmissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FormSubmissions_Forms_FormId",
                        column: x => x.FormId,
                        principalTable: "Forms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.CreateTable(
                name: "FormSubmissionData",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FieldId = table.Column<int>(type: "integer", nullable: true),
                    SubmissionId = table.Column<int>(type: "integer", nullable: true),
                    UserId = table.Column<int>(type: "integer", nullable: true),
                    FieldValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormSubmissionData", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FormSubmissionData_Fields_FieldId",
                        column: x => x.FieldId,
                        principalTable: "Fields",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FormSubmissionData_FormSubmissions_SubmissionId",
                        column: x => x.SubmissionId,
                        principalTable: "FormSubmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FormSubmissionData_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FormSubmissionSelection",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FieldId = table.Column<int>(type: "integer", nullable: true),
                    SelectedValueId = table.Column<int>(type: "integer", nullable: true),
                    SubmissionId = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FormSubmissionSelection", x => x.Id);
                    table.ForeignKey(
                        name: "FK_FormSubmissionSelection_Fields_FieldId",
                        column: x => x.FieldId,
                        principalTable: "Fields",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_FormSubmissionSelection_FormSubmissionData_SelectedValueId",
                        column: x => x.SelectedValueId,
                        principalTable: "FormSubmissionData",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FormSubmissionSelection_FormSubmissions_SelectedValueId",
                        column: x => x.SelectedValueId,
                        principalTable: "FormSubmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Fields",
                columns: new[] { "Id", "FieldName", "FieldType" },
                values: new object[,]
                {
                    { 1, "Name", "Text" },
                    { 2, "PhoneNo", "Text" },
                    { 3, "CNICNo", "Text" },
                    { 4, "Gender", "Dropdown" },
                    { 5, "PMDCNo", "Text" },
                    { 6, "Designation", "Dropdown" },
                    { 7, "Qualification", "Text" },
                    { 8, "Specialty", "Dropdown" },
                    { 9, "Brick", "Dropdown" },
                    { 10, "Address", "Text" },
                    { 11, "SetupLocationOnMap", "Text" },
                    { 12, "City", "Dropdown" },
                    { 13, "Class", "Dropdown" },
                    { 14, "Frequency", "Dropdown" },
                    { 15, "Attachment1", "Attachment" },
                    { 16, "Attachment2", "Attachment" }
                });

            migrationBuilder.InsertData(
                table: "Forms",
                columns: new[] { "Id", "FormName", "Type" },
                values: new object[,]
                {
                    { 1, "General", "Public" },
                    { 2, "Medical", "Private" },
                    { 3, "Doctor", "Private" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "Name" },
                values: new object[,]
                {
                    { 1, "johndoe@example.com", "John Doe" },
                    { 2, "janesmith@example.com", "Jane Smith" }
                });

            migrationBuilder.InsertData(
                table: "Approvals",
                columns: new[] { "Id", "FormSubmissionId", "IsApproved", "UserIdAssignedBy", "UserIdAssignedTo" },
                values: new object[,]
                {
                    { 1, 1, true, 2, 1 },
                    { 2, 2, false, 1, 2 }
                });

            migrationBuilder.InsertData(
                table: "FieldOptions",
                columns: new[] { "Id", "FieldId", "Name" },
                values: new object[,]
                {
                    { 1, 1, "Option 1" },
                    { 2, 1, "Option 2" },
                    { 3, 2, "Option 3" }
                });

            migrationBuilder.InsertData(
                table: "FormFields",
                columns: new[] { "Id", "FieldId", "FormId" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 2, 1 },
                    { 3, 3, 2 },
                    { 4, 1, 3 },
                    { 5, 2, 3 },
                    { 6, 3, 3 },
                    { 7, 4, 3 },
                    { 8, 5, 3 },
                    { 9, 6, 3 },
                    { 10, 7, 3 },
                    { 11, 8, 3 },
                    { 12, 9, 3 },
                    { 13, 10, 3 },
                    { 14, 11, 3 },
                    { 15, 12, 3 },
                    { 16, 13, 3 },
                    { 17, 14, 3 },
                    { 18, 15, 3 },
                    { 19, 16, 3 }
                });

            migrationBuilder.InsertData(
                table: "FormSubmissionSelection",
                columns: new[] { "Id", "FieldId", "SelectedValueId", "SubmissionId" },
                values: new object[,]
                {
                    { 1, 1, null, 1 },
                    { 2, 2, null, 1 }
                });

            migrationBuilder.InsertData(
                table: "FormSubmissions",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "DeletedAt", "EntityId", "FormId", "SubmittedBy" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 2, 13, 6, 18, 51, 955, DateTimeKind.Utc).AddTicks(2162), 1, null, 1, 1, "John Doe" },
                    { 2, new DateTime(2025, 2, 13, 6, 18, 51, 955, DateTimeKind.Utc).AddTicks(2165), 2, null, 2, 2, "Jane Smith" }
                });

            migrationBuilder.InsertData(
                table: "FormSubmissionData",
                columns: new[] { "Id", "FieldId", "FieldValue", "SubmissionId", "UserId" },
                values: new object[,]
                {
                    { 1, 1, "John", 1, 1 },
                    { 2, 2, "Doe", 1, 1 },
                    { 3, 3, "janesmith@example.com", 2, 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Approvals_UserIdAssignedBy",
                table: "Approvals",
                column: "UserIdAssignedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Approvals_UserIdAssignedTo",
                table: "Approvals",
                column: "UserIdAssignedTo");

            migrationBuilder.CreateIndex(
                name: "IX_FieldOptions_FieldId",
                table: "FieldOptions",
                column: "FieldId");

            migrationBuilder.CreateIndex(
                name: "IX_Fields_FieldName",
                table: "Fields",
                column: "FieldName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FormFields_FieldId",
                table: "FormFields",
                column: "FieldId");

            migrationBuilder.CreateIndex(
                name: "IX_FormFields_FormId",
                table: "FormFields",
                column: "FormId");

            migrationBuilder.CreateIndex(
                name: "IX_FormSubmissionData_FieldId",
                table: "FormSubmissionData",
                column: "FieldId");

            migrationBuilder.CreateIndex(
                name: "IX_FormSubmissionData_SubmissionId",
                table: "FormSubmissionData",
                column: "SubmissionId");

            migrationBuilder.CreateIndex(
                name: "IX_FormSubmissionData_UserId",
                table: "FormSubmissionData",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_FormSubmissions_FormId",
                table: "FormSubmissions",
                column: "FormId");

            migrationBuilder.CreateIndex(
                name: "IX_FormSubmissionSelection_FieldId",
                table: "FormSubmissionSelection",
                column: "FieldId");

            migrationBuilder.CreateIndex(
                name: "IX_FormSubmissionSelection_SelectedValueId",
                table: "FormSubmissionSelection",
                column: "SelectedValueId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Approvals");

            migrationBuilder.DropTable(
                name: "FieldOptions");

            migrationBuilder.DropTable(
                name: "FormFields");

            migrationBuilder.DropTable(
                name: "FormSubmissionSelection");

            migrationBuilder.DropTable(
                name: "FormSubmissionData");

            migrationBuilder.DropTable(
                name: "Fields");

            migrationBuilder.DropTable(
                name: "FormSubmissions");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Forms");
        }
    }
}
