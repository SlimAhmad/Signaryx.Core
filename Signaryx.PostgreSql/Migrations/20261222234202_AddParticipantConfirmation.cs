using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Signaryx.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class AddParticipantConfirmation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ConfirmedDate",
                table: "Participants",
                type: "timestamp(6) with time zone",
                precision: 6,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "RequiresCode",
                table: "Participants",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ConfirmedDate",
                table: "Participants");

            migrationBuilder.DropColumn(
                name: "RequiresCode",
                table: "Participants");
        }
    }
}
