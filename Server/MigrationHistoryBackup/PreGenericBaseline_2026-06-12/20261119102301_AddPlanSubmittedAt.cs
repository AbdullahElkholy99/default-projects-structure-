using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedRepTracking.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPlanSubmittedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "SubmittedAt",
                table: "Plan",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SubmittedAt",
                table: "Plan");
        }
    }
}
