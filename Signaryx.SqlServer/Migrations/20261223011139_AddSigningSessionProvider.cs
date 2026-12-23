using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Signaryx.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AddSigningSessionProvider : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProviderName",
                table: "SigningSessions",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProviderName",
                table: "SigningSessions");
        }
    }
}
