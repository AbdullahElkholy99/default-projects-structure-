using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedRepTracking.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUserDomainProfile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserDomainProfile",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApplicationUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ProfileType = table.Column<byte>(type: "tinyint", nullable: false),
                    ManagerId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    MedRepId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserDomainProfile", x => x.Id);
                    table.CheckConstraint("CK_UserDomainProfile_ProfileType_TargetConsistency", "([ProfileType] = 1 AND [ManagerId] IS NOT NULL AND [MedRepId] IS NULL) OR ([ProfileType] = 2 AND [MedRepId] IS NOT NULL AND [ManagerId] IS NULL)");
                    table.ForeignKey(
                        name: "FK_UserDomainProfile_Manager_ManagerId",
                        column: x => x.ManagerId,
                        principalTable: "Manager",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserDomainProfile_MedRep_MedRepId",
                        column: x => x.MedRepId,
                        principalTable: "MedRep",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_UserDomainProfile_Users_ApplicationUserId",
                        column: x => x.ApplicationUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserDomainProfile_ApplicationUserId",
                table: "UserDomainProfile",
                column: "ApplicationUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserDomainProfile_ManagerId",
                table: "UserDomainProfile",
                column: "ManagerId",
                unique: true,
                filter: "[ManagerId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_UserDomainProfile_MedRepId",
                table: "UserDomainProfile",
                column: "MedRepId",
                unique: true,
                filter: "[MedRepId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserDomainProfile");
        }
    }
}
