using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Spika.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSchoolIsRejected : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsRejected",
                table: "Schools",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsRejected",
                table: "Schools");
        }
    }
}
