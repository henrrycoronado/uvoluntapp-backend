using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Uvoluntapp.Backend.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RecoveryOtpCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_password_recovery_tokens_token_hash",
                table: "password_recovery_tokens");

            migrationBuilder.AddColumn<int>(
                name: "attempts",
                table: "password_recovery_tokens",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_password_recovery_tokens_normalized_email",
                table: "password_recovery_tokens",
                column: "normalized_email");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_password_recovery_tokens_normalized_email",
                table: "password_recovery_tokens");

            migrationBuilder.DropColumn(
                name: "attempts",
                table: "password_recovery_tokens");

            migrationBuilder.CreateIndex(
                name: "IX_password_recovery_tokens_token_hash",
                table: "password_recovery_tokens",
                column: "token_hash",
                unique: true);
        }
    }
}
