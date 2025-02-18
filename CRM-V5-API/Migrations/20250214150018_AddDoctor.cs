using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace CRM_V5_API.Migrations
{
    public partial class AddDoctor : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "public");

            migrationBuilder.AddColumn<string>(
                name: "SubmitUrl",
                table: "Forms",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "SyncData",
                table: "Forms",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Table",
                table: "Forms",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "das_classification",
                schema: "public",
                columns: table => new
                {
                    cid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    compcode = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    code = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    name = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    userid = table.Column<string>(type: "text", nullable: true),
                    applicationid = table.Column<string>(type: "text", nullable: true),
                    formid = table.Column<string>(type: "text", nullable: true),
                    userempid = table.Column<int>(type: "integer", nullable: true),
                    userempname = table.Column<string>(type: "text", nullable: true),
                    userempcode = table.Column<string>(type: "text", nullable: true),
                    entterminal = table.Column<string>(type: "text", nullable: true),
                    entterminalip = table.Column<string>(type: "text", nullable: true),
                    entoperation = table.Column<string>(type: "text", nullable: true),
                    entdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_das_classification", x => x.cid);
                });

            migrationBuilder.CreateTable(
                name: "das_designation",
                schema: "public",
                columns: table => new
                {
                    did = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    compcode = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    code = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    userid = table.Column<string>(type: "text", nullable: true),
                    applicationid = table.Column<string>(type: "text", nullable: true),
                    formid = table.Column<string>(type: "text", nullable: true),
                    userempid = table.Column<int>(type: "integer", nullable: true),
                    userempname = table.Column<string>(type: "text", nullable: true),
                    userempcode = table.Column<string>(type: "text", nullable: true),
                    entterminal = table.Column<string>(type: "text", nullable: true),
                    entterminalip = table.Column<string>(type: "text", nullable: true),
                    entoperation = table.Column<string>(type: "text", nullable: true),
                    entdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_das_designation", x => x.did);
                });

            migrationBuilder.CreateTable(
                name: "das_qualification",
                schema: "public",
                columns: table => new
                {
                    qid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    compcode = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    code = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    userid = table.Column<string>(type: "text", nullable: true),
                    applicationid = table.Column<string>(type: "text", nullable: true),
                    formid = table.Column<string>(type: "text", nullable: true),
                    userempid = table.Column<int>(type: "integer", nullable: true),
                    userempname = table.Column<string>(type: "text", nullable: true),
                    userempcode = table.Column<string>(type: "text", nullable: true),
                    entterminal = table.Column<string>(type: "text", nullable: true),
                    entterminalip = table.Column<string>(type: "text", nullable: true),
                    entoperation = table.Column<string>(type: "text", nullable: true),
                    entdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_das_qualification", x => x.qid);
                });

            migrationBuilder.CreateTable(
                name: "speciality",
                schema: "public",
                columns: table => new
                {
                    sid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    compcode = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    code = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    userid = table.Column<string>(type: "text", nullable: true),
                    applicationid = table.Column<string>(type: "text", nullable: true),
                    formid = table.Column<string>(type: "text", nullable: true),
                    userempid = table.Column<int>(type: "integer", nullable: true),
                    userempname = table.Column<string>(type: "text", nullable: true),
                    userempcode = table.Column<string>(type: "text", nullable: true),
                    entterminal = table.Column<string>(type: "text", nullable: true),
                    entterminalip = table.Column<string>(type: "text", nullable: true),
                    entoperation = table.Column<string>(type: "text", nullable: true),
                    entdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_speciality", x => x.sid);
                });

            migrationBuilder.CreateTable(
                name: "das_doctor",
                schema: "public",
                columns: table => new
                {
                    doctorid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    compcode = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    code = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    qid = table.Column<int>(type: "integer", nullable: true),
                    pmdcno = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    did = table.Column<int>(type: "integer", nullable: true),
                    sid = table.Column<int>(type: "integer", nullable: true),
                    classification = table.Column<string>(type: "character varying(5)", maxLength: 5, nullable: true),
                    cell1 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    cell2 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    cell3 = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    userid = table.Column<string>(type: "text", nullable: true),
                    applicationid = table.Column<string>(type: "text", nullable: true),
                    formid = table.Column<string>(type: "text", nullable: true),
                    userempid = table.Column<int>(type: "integer", nullable: true),
                    userempname = table.Column<string>(type: "text", nullable: true),
                    userempcode = table.Column<string>(type: "text", nullable: true),
                    entterminal = table.Column<string>(type: "text", nullable: true),
                    entterminalip = table.Column<string>(type: "text", nullable: true),
                    entoperation = table.Column<string>(type: "text", nullable: true),
                    entdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    cnic = table.Column<string>(type: "character varying(25)", maxLength: 25, nullable: true),
                    enlisteddate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    cid = table.Column<int>(type: "integer", nullable: true),
                    frequency = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_das_doctor", x => x.doctorid);
                    table.ForeignKey(
                        name: "FK_das_doctor_das_classification_cid",
                        column: x => x.cid,
                        principalSchema: "public",
                        principalTable: "das_classification",
                        principalColumn: "cid",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_das_doctor_das_designation_did",
                        column: x => x.did,
                        principalSchema: "public",
                        principalTable: "das_designation",
                        principalColumn: "did",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_das_doctor_das_qualification_qid",
                        column: x => x.qid,
                        principalSchema: "public",
                        principalTable: "das_qualification",
                        principalColumn: "qid",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_das_doctor_speciality_sid",
                        column: x => x.sid,
                        principalSchema: "public",
                        principalTable: "speciality",
                        principalColumn: "sid",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "das_doctorlocation",
                schema: "public",
                columns: table => new
                {
                    locationid = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    doctorid = table.Column<int>(type: "integer", nullable: true),
                    compcode = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    cityid = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    brickid = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: true),
                    address = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    longitude = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    latitute = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    userid = table.Column<string>(type: "text", nullable: true),
                    applicationid = table.Column<string>(type: "text", nullable: true),
                    formid = table.Column<string>(type: "text", nullable: true),
                    userempid = table.Column<int>(type: "integer", nullable: true),
                    userempname = table.Column<string>(type: "text", nullable: true),
                    userempcode = table.Column<string>(type: "text", nullable: true),
                    entterminal = table.Column<string>(type: "text", nullable: true),
                    entterminalip = table.Column<string>(type: "text", nullable: true),
                    entoperation = table.Column<string>(type: "text", nullable: true),
                    entdate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_das_doctorlocation", x => x.locationid);
                    table.ForeignKey(
                        name: "FK_das_doctorlocation_das_doctor_doctorid",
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
                value: new DateTime(2025, 2, 14, 15, 0, 17, 700, DateTimeKind.Utc).AddTicks(5584));

            migrationBuilder.UpdateData(
                table: "FormSubmissions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 2, 14, 15, 0, 17, 700, DateTimeKind.Utc).AddTicks(5588));

            migrationBuilder.CreateIndex(
                name: "IX_das_doctor_cid",
                schema: "public",
                table: "das_doctor",
                column: "cid");

            migrationBuilder.CreateIndex(
                name: "IX_das_doctor_did",
                schema: "public",
                table: "das_doctor",
                column: "did");

            migrationBuilder.CreateIndex(
                name: "IX_das_doctor_qid",
                schema: "public",
                table: "das_doctor",
                column: "qid");

            migrationBuilder.CreateIndex(
                name: "IX_das_doctor_sid",
                schema: "public",
                table: "das_doctor",
                column: "sid");

            migrationBuilder.CreateIndex(
                name: "IX_das_doctorlocation_doctorid",
                schema: "public",
                table: "das_doctorlocation",
                column: "doctorid");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "das_doctorlocation",
                schema: "public");

            migrationBuilder.DropTable(
                name: "das_doctor",
                schema: "public");

            migrationBuilder.DropTable(
                name: "das_classification",
                schema: "public");

            migrationBuilder.DropTable(
                name: "das_designation",
                schema: "public");

            migrationBuilder.DropTable(
                name: "das_qualification",
                schema: "public");

            migrationBuilder.DropTable(
                name: "speciality",
                schema: "public");

            migrationBuilder.DropColumn(
                name: "SubmitUrl",
                table: "Forms");

            migrationBuilder.DropColumn(
                name: "SyncData",
                table: "Forms");

            migrationBuilder.DropColumn(
                name: "Table",
                table: "Forms");

            migrationBuilder.UpdateData(
                table: "FormSubmissions",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 2, 13, 6, 18, 51, 955, DateTimeKind.Utc).AddTicks(2162));

            migrationBuilder.UpdateData(
                table: "FormSubmissions",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 2, 13, 6, 18, 51, 955, DateTimeKind.Utc).AddTicks(2165));
        }
    }
}
