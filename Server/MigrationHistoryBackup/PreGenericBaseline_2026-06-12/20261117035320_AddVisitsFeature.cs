using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedRepTracking.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddVisitsFeature : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Samples",
                table: "VisitProduct",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<Guid>(
                name: "MedRepId",
                table: "Visit",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<byte>(
                name: "LocationStatus",
                table: "Visit",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)1,
                oldClrType: typeof(byte),
                oldType: "tinyint");

            migrationBuilder.AlterColumn<bool>(
                name: "IsUnplanned",
                table: "Visit",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "IsAM",
                table: "Visit",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<Guid>(
                name: "DoctorId",
                table: "Visit",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "DoctorCenterId",
                table: "Visit",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<Guid>(
                name: "ContactId",
                table: "Visit",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Visit",
                type: "datetime2",
                nullable: false,
                // Existing Visit rows predate this feature and have no created timestamp.
                // Using SYSUTCDATETIME() avoids the 0001-01-01 sentinel for legacy rows.
                defaultValueSql: "SYSUTCDATETIME()");

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "Visit",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<byte>(
                name: "DayPeriod",
                table: "Visit",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)1);

            migrationBuilder.AddColumn<decimal>(
                name: "DistanceFromSavedLocationMeters",
                table: "Visit",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DoubleMedRepUserId",
                table: "Visit",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsFirstLocationCapture",
                table: "Visit",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "MedRepUserId",
                table: "Visit",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NextCallDate",
                table: "Visit",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NextCallTimeText",
                table: "Visit",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Latitude",
                table: "Contacts",
                type: "decimal(9,6)",
                precision: 9,
                scale: 6,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LocationSavedAt",
                table: "Contacts",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LocationSavedByUserId",
                table: "Contacts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LocationSourceVisitId",
                table: "Contacts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Longitude",
                table: "Contacts",
                type: "decimal(9,6)",
                precision: 9,
                scale: 6,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "VisitGift",
                columns: table => new
                {
                    VisitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    GiftId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Count = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VisitGift", x => new { x.VisitId, x.GiftId });
                    table.ForeignKey(
                        name: "FK_VisitGift_Gift_GiftId",
                        column: x => x.GiftId,
                        principalTable: "Gift",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_VisitGift_Visit_VisitId",
                        column: x => x.VisitId,
                        principalTable: "Visit",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            // ---------------------------------------------------------------------------------
            // Data preservation: every legacy Gift row was a per-visit gift line. Copy those
            // lines into VisitGift BEFORE the legacy Gift shape changes, so nothing is lost.
            // Gift.Id stays the catalog key, which lets the new VisitGift rows reference the
            // existing gift rows directly.
            // ---------------------------------------------------------------------------------
            migrationBuilder.Sql(
                "INSERT INTO [VisitGift] ([VisitId], [GiftId], [Count]) " +
                "SELECT [VisitId], [Id], [Count] FROM [Gift] " +
                "WHERE [VisitId] IS NOT NULL AND [Count] IS NOT NULL;");

            // The legacy Gift.VisitId/Count columns are no longer part of the catalog model.
            // They are kept as nullable shadow columns so the original values remain available
            // for audit/rollback, but they no longer drive the relationship.
            migrationBuilder.DropForeignKey(
                name: "FK_Gift_Visit_VisitId",
                table: "Gift");

            migrationBuilder.AlterColumn<Guid>(
                name: "VisitId",
                table: "Gift",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<int>(
                name: "Count",
                table: "Gift",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            // Backfill the new visit columns from the legacy representation.
            // DayPeriod.AM = 1, DayPeriod.PM = 2 (legacy IsAM bit).
            migrationBuilder.Sql(
                "UPDATE [Visit] SET [DayPeriod] = CASE WHEN [IsAM] = 1 THEN 1 ELSE 2 END;");

            // Legacy NextCallTime was a datetime2; the new model keeps the date and a
            // separate HH:mm text value.
            migrationBuilder.Sql(
                "UPDATE [Visit] SET [NextCallDate] = CAST([NextCallTime] AS date), " +
                "[NextCallTimeText] = CONVERT(varchar(5), [NextCallTime], 108) " +
                "WHERE [NextCallTime] IS NOT NULL;");

            migrationBuilder.CreateIndex(
                name: "IX_Visit_ContactId_Date",
                table: "Visit",
                columns: new[] { "ContactId", "Date" });

            migrationBuilder.CreateIndex(
                name: "IX_Visit_DoubleMedRepUserId",
                table: "Visit",
                column: "DoubleMedRepUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Visit_MedRepUserId_Date",
                table: "Visit",
                columns: new[] { "MedRepUserId", "Date" });

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_LocationSavedByUserId",
                table: "Contacts",
                column: "LocationSavedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_LocationSourceVisitId",
                table: "Contacts",
                column: "LocationSourceVisitId");

            migrationBuilder.CreateIndex(
                name: "IX_VisitGift_GiftId",
                table: "VisitGift",
                column: "GiftId");

            migrationBuilder.AddForeignKey(
                name: "FK_Contacts_Users_LocationSavedByUserId",
                table: "Contacts",
                column: "LocationSavedByUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Visit_Contacts_ContactId",
                table: "Visit",
                column: "ContactId",
                principalTable: "Contacts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Visit_Users_DoubleMedRepUserId",
                table: "Visit",
                column: "DoubleMedRepUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Visit_Users_MedRepUserId",
                table: "Visit",
                column: "MedRepUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Rollback caveat: VisitGift is dropped, so gift lines recorded after this
            // migration are lost and cannot be reconstructed in the legacy Gift shape
            // (legacy Gift is one row per visit line). Legacy gift values stay intact in
            // Gift.VisitId/Count because Up never modified them.
            migrationBuilder.DropForeignKey(
                name: "FK_Contacts_Users_LocationSavedByUserId",
                table: "Contacts");

            migrationBuilder.DropForeignKey(
                name: "FK_Visit_Contacts_ContactId",
                table: "Visit");

            migrationBuilder.DropForeignKey(
                name: "FK_Visit_Users_DoubleMedRepUserId",
                table: "Visit");

            migrationBuilder.DropForeignKey(
                name: "FK_Visit_Users_MedRepUserId",
                table: "Visit");

            migrationBuilder.DropTable(
                name: "VisitGift");

            // Fail fast instead of silently corrupting data: after VisitGift is dropped,
            // catalog-only Gift rows (created without legacy VisitId/Count) cannot be
            // represented by the legacy NOT NULL shape. The migration transaction rolls
            // back if this guard fires, so the database is left unchanged.
            migrationBuilder.Sql(
                "IF EXISTS (SELECT 1 FROM [Gift] WHERE [VisitId] IS NULL OR [Count] IS NULL) " +
                "BEGIN RAISERROR('Cannot roll back AddVisitsFeature: Gift rows without a legacy VisitId/Count exist. Resolve them manually first.', 16, 1); END");

            migrationBuilder.DropIndex(
                name: "IX_Visit_ContactId_Date",
                table: "Visit");

            migrationBuilder.DropIndex(
                name: "IX_Visit_DoubleMedRepUserId",
                table: "Visit");

            migrationBuilder.DropIndex(
                name: "IX_Visit_MedRepUserId_Date",
                table: "Visit");

            migrationBuilder.DropIndex(
                name: "IX_Contacts_LocationSavedByUserId",
                table: "Contacts");

            migrationBuilder.DropIndex(
                name: "IX_Contacts_LocationSourceVisitId",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "Samples",
                table: "VisitProduct");

            migrationBuilder.DropColumn(
                name: "ContactId",
                table: "Visit");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Visit");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "Visit");

            migrationBuilder.DropColumn(
                name: "DayPeriod",
                table: "Visit");

            migrationBuilder.DropColumn(
                name: "DistanceFromSavedLocationMeters",
                table: "Visit");

            migrationBuilder.DropColumn(
                name: "DoubleMedRepUserId",
                table: "Visit");

            migrationBuilder.DropColumn(
                name: "IsFirstLocationCapture",
                table: "Visit");

            migrationBuilder.DropColumn(
                name: "MedRepUserId",
                table: "Visit");

            migrationBuilder.DropColumn(
                name: "NextCallDate",
                table: "Visit");

            migrationBuilder.DropColumn(
                name: "NextCallTimeText",
                table: "Visit");

            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "LocationSavedAt",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "LocationSavedByUserId",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "LocationSourceVisitId",
                table: "Contacts");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "Contacts");

            migrationBuilder.AlterColumn<Guid>(
                name: "MedRepId",
                table: "Visit",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<byte>(
                name: "LocationStatus",
                table: "Visit",
                type: "tinyint",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldDefaultValue: (byte)1);

            migrationBuilder.AlterColumn<bool>(
                name: "IsUnplanned",
                table: "Visit",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<bool>(
                name: "IsAM",
                table: "Visit",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<Guid>(
                name: "DoctorId",
                table: "Visit",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "DoctorCenterId",
                table: "Visit",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "VisitId",
                table: "Gift",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Count",
                table: "Gift",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Gift_Visit_VisitId",
                table: "Gift",
                column: "VisitId",
                principalTable: "Visit",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
