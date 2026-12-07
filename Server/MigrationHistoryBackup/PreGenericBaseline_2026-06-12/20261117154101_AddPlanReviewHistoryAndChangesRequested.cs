using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedRepTracking.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPlanReviewHistoryAndChangesRequested : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "LastReviewedAt",
                table: "Plan",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastReviewedById",
                table: "Plan",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PlanReviewHistory",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PlanId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReviewerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Action = table.Column<byte>(type: "tinyint", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanReviewHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlanReviewHistory_Plan_PlanId",
                        column: x => x.PlanId,
                        principalTable: "Plan",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PlanReviewHistory_PlanId_CreatedAt",
                table: "PlanReviewHistory",
                columns: new[] { "PlanId", "CreatedAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlanReviewHistory");

            migrationBuilder.DropColumn(
                name: "LastReviewedAt",
                table: "Plan");

            migrationBuilder.DropColumn(
                name: "LastReviewedById",
                table: "Plan");
        }
    }
}
