using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Signaryx.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class AddSigningCodeSendNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SigningCodes_ParticipantId",
                table: "SigningCodes");

            migrationBuilder.AddColumn<int>(
                name: "SendNumber",
                table: "SigningCodes",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SigningCodes_ParticipantId_SendNumber",
                table: "SigningCodes",
                columns: new[] { "ParticipantId", "SendNumber" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SigningCodes_ParticipantId_SendNumber",
                table: "SigningCodes");

            migrationBuilder.DropColumn(
                name: "SendNumber",
                table: "SigningCodes");

            migrationBuilder.CreateIndex(
                name: "IX_SigningCodes_ParticipantId",
                table: "SigningCodes",
                column: "ParticipantId");
        }
    }
}
