using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedRepTracking.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddWeeklyPlanContactId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ContactId",
                table: "PlanItem",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlanItem_ContactId",
                table: "PlanItem",
                column: "ContactId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_PlanItem_DoctorVisitReference",
                table: "PlanItem",
                sql: "[ItemType] <> 1 OR [DoctorId] IS NULL OR [ContactId] IS NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_PlanItem_Contacts_ContactId",
                table: "PlanItem",
                column: "ContactId",
                principalTable: "Contacts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PlanItem_Contacts_ContactId",
                table: "PlanItem");

            migrationBuilder.DropIndex(
                name: "IX_PlanItem_ContactId",
                table: "PlanItem");

            migrationBuilder.DropCheckConstraint(
                name: "CK_PlanItem_DoctorVisitReference",
                table: "PlanItem");

            migrationBuilder.DropColumn(
                name: "ContactId",
                table: "PlanItem");
        }
    }
}
