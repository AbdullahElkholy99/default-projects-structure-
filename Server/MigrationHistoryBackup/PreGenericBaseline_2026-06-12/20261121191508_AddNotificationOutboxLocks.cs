using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedRepTracking.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddNotificationOutboxLocks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LockedBy",
                table: "NotificationOutboxMessages",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "LockedUntil",
                table: "NotificationOutboxMessages",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_NotificationOutboxMessages_ProcessedAt_LockedUntil_NextAttemptAt_CreatedAt",
                table: "NotificationOutboxMessages",
                columns: new[] { "ProcessedAt", "LockedUntil", "NextAttemptAt", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_NotificationOutboxMessages_ProcessedAt_LockedUntil_NextAttemptAt_CreatedAt",
                table: "NotificationOutboxMessages");

            migrationBuilder.DropColumn(
                name: "LockedBy",
                table: "NotificationOutboxMessages");

            migrationBuilder.DropColumn(
                name: "LockedUntil",
                table: "NotificationOutboxMessages");
        }
    }
}
