using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoulMedic.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddIsActiveToAvailabilitySlots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "AvailabilitySlots",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "AvailabilitySlots");
        }
    }
}
