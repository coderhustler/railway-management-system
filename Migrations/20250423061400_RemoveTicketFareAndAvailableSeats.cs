using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RailWayManager.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTicketFareAndAvailableSeats : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AvailableSeats",
                table: "TrainTable");

            migrationBuilder.DropColumn(
                name: "TicketFare",
                table: "TrainTable");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AvailableSeats",
                table: "TrainTable",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "TicketFare",
                table: "TrainTable",
                type: "float",
                nullable: false,
                defaultValue: 0.0);
        }
    }
}
