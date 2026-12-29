using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Spika.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DirectCargoShipping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DeliveryStops");

            migrationBuilder.DropTable(
                name: "Deliveries");

            migrationBuilder.DropTable(
                name: "Warehouses");

            migrationBuilder.DropColumn(
                name: "DeliveryMethod",
                table: "Donations");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "Schools",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<Guid>(
                name: "ChangedById",
                table: "DonationStatusHistories",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddColumn<string>(
                name: "CargoCompany",
                table: "Donations",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeliveredAt",
                table: "Donations",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ShippedAt",
                table: "Donations",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TrackingCheck",
                table: "Donations",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "NotChecked");

            migrationBuilder.AddColumn<DateTime>(
                name: "TrackingCheckedAt",
                table: "Donations",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TrackingCheckedById",
                table: "Donations",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TrackingNumber",
                table: "Donations",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            // Depo kalktı: eski ara durumlar yeni akışa eşlenir. Depoya giden ya da yoldaki paket kargoya verilmiş sayılır.
            foreach (var (table, columns) in new[]
            {
                ("Donations", new[] { "Status" }),
                ("DonationStatusHistories", new[] { "OldStatus", "NewStatus" })
            })
            {
                foreach (var column in columns)
                {
                    migrationBuilder.Sql($"""
                        UPDATE "{table}" SET "{column}" = CASE "{column}"
                            WHEN 'Created' THEN 'AwaitingShipment'
                            WHEN 'AtWarehouse' THEN 'Shipped'
                            WHEN 'Inspected' THEN 'Shipped'
                            WHEN 'InTransit' THEN 'Shipped'
                            WHEN 'RejectedAtWarehouse' THEN 'Cancelled'
                            ELSE "{column}" END;
                        """);
                }
            }

            migrationBuilder.CreateIndex(
                name: "IX_Donations_Status_CreatedAt",
                table: "Donations",
                columns: new[] { "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Donations_TrackingCheckedById",
                table: "Donations",
                column: "TrackingCheckedById");

            migrationBuilder.AddForeignKey(
                name: "FK_Donations_Users_TrackingCheckedById",
                table: "Donations",
                column: "TrackingCheckedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            foreach (var (table, column) in new[] { ("Donations", "Status"), ("DonationStatusHistories", "OldStatus"), ("DonationStatusHistories", "NewStatus") })
            {
                migrationBuilder.Sql($"""
                    UPDATE "{table}" SET "{column}" = CASE "{column}"
                        WHEN 'AwaitingShipment' THEN 'Created'
                        WHEN 'Shipped' THEN 'InTransit'
                        ELSE "{column}" END;
                    """);
            }

            migrationBuilder.DropForeignKey(
                name: "FK_Donations_Users_TrackingCheckedById",
                table: "Donations");

            migrationBuilder.DropIndex(
                name: "IX_Donations_Status_CreatedAt",
                table: "Donations");

            migrationBuilder.DropIndex(
                name: "IX_Donations_TrackingCheckedById",
                table: "Donations");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "Schools");

            migrationBuilder.DropColumn(
                name: "CargoCompany",
                table: "Donations");

            migrationBuilder.DropColumn(
                name: "DeliveredAt",
                table: "Donations");

            migrationBuilder.DropColumn(
                name: "ShippedAt",
                table: "Donations");

            migrationBuilder.DropColumn(
                name: "TrackingCheck",
                table: "Donations");

            migrationBuilder.DropColumn(
                name: "TrackingCheckedAt",
                table: "Donations");

            migrationBuilder.DropColumn(
                name: "TrackingCheckedById",
                table: "Donations");

            migrationBuilder.DropColumn(
                name: "TrackingNumber",
                table: "Donations");

            migrationBuilder.AlterColumn<Guid>(
                name: "ChangedById",
                table: "DonationStatusHistories",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeliveryMethod",
                table: "Donations",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "CargoToWarehouse");

            migrationBuilder.CreateTable(
                name: "Warehouses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Latitude = table.Column<double>(type: "double precision", nullable: false),
                    Longitude = table.Column<double>(type: "double precision", nullable: false),
                    Name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Province = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Warehouses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Deliveries",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    WarehouseId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    DeliveryDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    TotalKm = table.Column<double>(type: "double precision", nullable: true),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Deliveries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Deliveries_Warehouses_WarehouseId",
                        column: x => x.WarehouseId,
                        principalTable: "Warehouses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DeliveryStops",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DeliveryId = table.Column<Guid>(type: "uuid", nullable: false),
                    SchoolId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Order = table.Column<int>(type: "integer", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeliveryStops", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DeliveryStops_Deliveries_DeliveryId",
                        column: x => x.DeliveryId,
                        principalTable: "Deliveries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DeliveryStops_Schools_SchoolId",
                        column: x => x.SchoolId,
                        principalTable: "Schools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Deliveries_WarehouseId",
                table: "Deliveries",
                column: "WarehouseId");

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryStops_DeliveryId",
                table: "DeliveryStops",
                column: "DeliveryId");

            migrationBuilder.CreateIndex(
                name: "IX_DeliveryStops_SchoolId",
                table: "DeliveryStops",
                column: "SchoolId");
        }
    }
}
