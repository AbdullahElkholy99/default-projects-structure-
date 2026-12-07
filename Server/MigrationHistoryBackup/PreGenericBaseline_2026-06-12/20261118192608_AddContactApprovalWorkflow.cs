using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedRepTracking.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddContactApprovalWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte>(
                name: "ApprovalStatus",
                table: "Contacts",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<DateTime>(
                name: "ApprovedAt",
                table: "Contacts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ApprovedByManagerId",
                table: "Contacts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastReviewedAt",
                table: "Contacts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastReviewedById",
                table: "Contacts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RejectionReason",
                table: "Contacts",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SubmittedAt",
                table: "Contacts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SubmittedByMedRepId",
                table: "Contacts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_ApprovalStatus",
                table: "Contacts",
                column: "ApprovalStatus");

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_SubmittedByMedRepId",
                table: "Contacts",
                column: "SubmittedByMedRepId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Contacts_ApprovalStatus",
                table: "Contacts");

            migrationBuilder.DropIndex(
                name: "IX_Contacts_SubmittedByMedRepId",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "ApprovalStatus",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "ApprovedAt",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "ApprovedByManagerId",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "LastReviewedAt",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "LastReviewedById",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "RejectionReason",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "SubmittedAt",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "SubmittedByMedRepId",
                table: "Contacts");
        }
    }
}
