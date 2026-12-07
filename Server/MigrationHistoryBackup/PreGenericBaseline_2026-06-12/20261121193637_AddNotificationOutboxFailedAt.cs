using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedRepTracking.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddNotificationOutboxFailedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_NotificationOutboxMessages_ProcessedAt_LockedUntil_NextAttemptAt_CreatedAt",
                table: "NotificationOutboxMessages");

            migrationBuilder.DropIndex(
                name: "IX_NotificationOutboxMessages_ProcessedAt_NextAttemptAt_CreatedAt",
                table: "NotificationOutboxMessages");

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "FailedAt",
                table: "NotificationOutboxMessages",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_NotificationOutboxMessages_ProcessedAt_FailedAt_LockedUntil_NextAttemptAt_CreatedAt",
                table: "NotificationOutboxMessages",
                columns: new[] { "ProcessedAt", "FailedAt", "LockedUntil", "NextAttemptAt", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_NotificationOutboxMessages_ProcessedAt_FailedAt_NextAttemptAt_CreatedAt",
                table: "NotificationOutboxMessages",
                columns: new[] { "ProcessedAt", "FailedAt", "NextAttemptAt", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_NotificationOutboxMessages_ProcessedAt_FailedAt_LockedUntil_NextAttemptAt_CreatedAt",
                table: "NotificationOutboxMessages");

            migrationBuilder.DropIndex(
                name: "IX_NotificationOutboxMessages_ProcessedAt_FailedAt_NextAttemptAt_CreatedAt",
                table: "NotificationOutboxMessages");

            migrationBuilder.DropColumn(
                name: "FailedAt",
                table: "NotificationOutboxMessages");

            migrationBuilder.CreateIndex(
                name: "IX_NotificationOutboxMessages_ProcessedAt_LockedUntil_NextAttemptAt_CreatedAt",
                table: "NotificationOutboxMessages",
                columns: new[] { "ProcessedAt", "LockedUntil", "NextAttemptAt", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_NotificationOutboxMessages_ProcessedAt_NextAttemptAt_CreatedAt",
                table: "NotificationOutboxMessages",
                columns: new[] { "ProcessedAt", "NextAttemptAt", "CreatedAt" });
        }
    }
}
