using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Spika.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EnrichMebSchoolRegistry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BookCount",
                table: "MebSchools",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClassroomCount",
                table: "MebSchools",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ComputerLabCount",
                table: "MebSchools",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DistanceToDistrictKm",
                table: "MebSchools",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DistanceToProvinceKm",
                table: "MebSchools",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "FetchedOn",
                table: "MebSchools",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Heating",
                table: "MebSchools",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Internet",
                table: "MebSchools",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsLocationApproximate",
                table: "MebSchools",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "LibraryCount",
                table: "MebSchools",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ScienceLabCount",
                table: "MebSchools",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SegeRank",
                table: "MebSchools",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SegeScore",
                table: "MebSchools",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SourceUrl",
                table: "MebSchools",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TeacherCount",
                table: "MebSchools",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MebSchools_Province_District",
                table: "MebSchools",
                columns: new[] { "Province", "District" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MebSchools_Province_District",
                table: "MebSchools");

            migrationBuilder.DropColumn(
                name: "BookCount",
                table: "MebSchools");

            migrationBuilder.DropColumn(
                name: "ClassroomCount",
                table: "MebSchools");

            migrationBuilder.DropColumn(
                name: "ComputerLabCount",
                table: "MebSchools");

            migrationBuilder.DropColumn(
                name: "DistanceToDistrictKm",
                table: "MebSchools");

            migrationBuilder.DropColumn(
                name: "DistanceToProvinceKm",
                table: "MebSchools");

            migrationBuilder.DropColumn(
                name: "FetchedOn",
                table: "MebSchools");

            migrationBuilder.DropColumn(
                name: "Heating",
                table: "MebSchools");

            migrationBuilder.DropColumn(
                name: "Internet",
                table: "MebSchools");

            migrationBuilder.DropColumn(
                name: "IsLocationApproximate",
                table: "MebSchools");

            migrationBuilder.DropColumn(
                name: "LibraryCount",
                table: "MebSchools");

            migrationBuilder.DropColumn(
                name: "ScienceLabCount",
                table: "MebSchools");

            migrationBuilder.DropColumn(
                name: "SegeRank",
                table: "MebSchools");

            migrationBuilder.DropColumn(
                name: "SegeScore",
                table: "MebSchools");

            migrationBuilder.DropColumn(
                name: "SourceUrl",
                table: "MebSchools");

            migrationBuilder.DropColumn(
                name: "TeacherCount",
                table: "MebSchools");
        }
    }
}
