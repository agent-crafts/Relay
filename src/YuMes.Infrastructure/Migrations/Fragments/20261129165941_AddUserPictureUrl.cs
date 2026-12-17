using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YuMes.Infrastructure.Migrations
{
    /// <inheritdoc />
    internal static class AddUserPictureUrl
    {
        /// <inheritdoc />
        internal static void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "picture_url",
                table: "users",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        internal static void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "picture_url",
                table: "users");
        }
    }
}
