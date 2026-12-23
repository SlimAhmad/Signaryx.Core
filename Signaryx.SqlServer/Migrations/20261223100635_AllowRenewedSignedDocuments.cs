using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Signaryx.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AllowRenewedSignedDocuments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Documents_SigningSessionId",
                table: "Documents");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_SigningSessionId",
                table: "Documents",
                column: "SigningSessionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Documents_SigningSessionId",
                table: "Documents");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_SigningSessionId",
                table: "Documents",
                column: "SigningSessionId",
                unique: true,
                filter: "[SigningSessionId] IS NOT NULL");
        }
    }
}
