using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Spika.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMebSchoolRegistry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MebCode",
                table: "Schools",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "MebSchools",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    InstitutionCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Province = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    District = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Latitude = table.Column<double>(type: "double precision", nullable: false),
                    Longitude = table.Column<double>(type: "double precision", nullable: false),
                    StudentCount = table.Column<int>(type: "integer", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MebSchools", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Schools_MebCode",
                table: "Schools",
                column: "MebCode",
                unique: true,
                filter: "\"MebCode\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MebSchools_InstitutionCode",
                table: "MebSchools",
                column: "InstitutionCode",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MebSchools");

            migrationBuilder.DropIndex(
                name: "IX_Schools_MebCode",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "MebCode",
                table: "Schools");
        }
    }
}
