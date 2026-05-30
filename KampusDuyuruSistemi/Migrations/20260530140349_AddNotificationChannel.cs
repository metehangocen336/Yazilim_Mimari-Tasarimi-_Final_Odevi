using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KampusDuyuruSistemi.Migrations
{
    /// <inheritdoc />
    public partial class AddNotificationChannel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NotificationChannel",
                table: "Announcements",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NotificationChannel",
                table: "Announcements");
        }
    }
}
