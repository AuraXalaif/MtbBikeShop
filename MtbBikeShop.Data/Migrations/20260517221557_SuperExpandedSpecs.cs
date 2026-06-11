using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MtbBikeShop.Data.Migrations
{
    /// <inheritdoc />
    public partial class SuperExpandedSpecs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BikeType",
                table: "MtbSpecifications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "BrakeRotors",
                table: "MtbSpecifications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Brakes",
                table: "MtbSpecifications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Fork",
                table: "MtbSpecifications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FrameMaterial",
                table: "MtbSpecifications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<double>(
                name: "MaxLoadKg",
                table: "MtbSpecifications",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<int>(
                name: "ModelYear",
                table: "MtbSpecifications",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "RearDerailleur",
                table: "MtbSpecifications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Shifters",
                table: "MtbSpecifications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "SpeedsCount",
                table: "MtbSpecifications",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "SuspensionType",
                table: "MtbSpecifications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Tires",
                table: "MtbSpecifications",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BikeType",
                table: "MtbSpecifications");

            migrationBuilder.DropColumn(
                name: "BrakeRotors",
                table: "MtbSpecifications");

            migrationBuilder.DropColumn(
                name: "Brakes",
                table: "MtbSpecifications");

            migrationBuilder.DropColumn(
                name: "Fork",
                table: "MtbSpecifications");

            migrationBuilder.DropColumn(
                name: "FrameMaterial",
                table: "MtbSpecifications");

            migrationBuilder.DropColumn(
                name: "MaxLoadKg",
                table: "MtbSpecifications");

            migrationBuilder.DropColumn(
                name: "ModelYear",
                table: "MtbSpecifications");

            migrationBuilder.DropColumn(
                name: "RearDerailleur",
                table: "MtbSpecifications");

            migrationBuilder.DropColumn(
                name: "Shifters",
                table: "MtbSpecifications");

            migrationBuilder.DropColumn(
                name: "SpeedsCount",
                table: "MtbSpecifications");

            migrationBuilder.DropColumn(
                name: "SuspensionType",
                table: "MtbSpecifications");

            migrationBuilder.DropColumn(
                name: "Tires",
                table: "MtbSpecifications");
        }
    }
}
