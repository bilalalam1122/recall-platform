using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecallPlatform.Data.Migrations
{
    /// <inheritdoc />
    public partial class AlignRecallNoticeWithDataset : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RecallNotices_RecallNumber",
                table: "RecallNotices");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "RecallNotices");

            migrationBuilder.RenameColumn(
                name: "DateInitiated",
                table: "RecallNotices",
                newName: "TerminationDate");

            migrationBuilder.AlterColumn<string>(
                name: "ProductCode",
                table: "RecallNotices",
                type: "TEXT",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ClassificationDate",
                table: "RecallNotices",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "FeiNumber",
                table: "RecallNotices",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PostedDate",
                table: "RecallNotices",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProductCodeName",
                table: "RecallNotices",
                type: "TEXT",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RegulationNumber",
                table: "RecallNotices",
                type: "TEXT",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TradeName",
                table: "RecallNotices",
                type: "TEXT",
                maxLength: 200,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RecallNotices_RecallNumber_ProductCode",
                table: "RecallNotices",
                columns: new[] { "RecallNumber", "ProductCode" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RecallNotices_RecallNumber_ProductCode",
                table: "RecallNotices");

            migrationBuilder.DropColumn(
                name: "ClassificationDate",
                table: "RecallNotices");

            migrationBuilder.DropColumn(
                name: "FeiNumber",
                table: "RecallNotices");

            migrationBuilder.DropColumn(
                name: "PostedDate",
                table: "RecallNotices");

            migrationBuilder.DropColumn(
                name: "ProductCodeName",
                table: "RecallNotices");

            migrationBuilder.DropColumn(
                name: "RegulationNumber",
                table: "RecallNotices");

            migrationBuilder.DropColumn(
                name: "TradeName",
                table: "RecallNotices");

            migrationBuilder.RenameColumn(
                name: "TerminationDate",
                table: "RecallNotices",
                newName: "DateInitiated");

            migrationBuilder.AlterColumn<string>(
                name: "ProductCode",
                table: "RecallNotices",
                type: "TEXT",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldMaxLength: 20);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "RecallNotices",
                type: "TEXT",
                maxLength: 50,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_RecallNotices_RecallNumber",
                table: "RecallNotices",
                column: "RecallNumber",
                unique: true);
        }
    }
}
