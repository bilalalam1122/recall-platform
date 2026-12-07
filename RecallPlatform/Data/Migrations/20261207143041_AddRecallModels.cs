using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecallPlatform.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRecallModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RecallNotices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RecallNumber = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    ProductDescription = table.Column<string>(type: "TEXT", nullable: false),
                    ReasonForRecall = table.Column<string>(type: "TEXT", nullable: true),
                    RecallingFirm = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Classification = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Status = table.Column<string>(type: "TEXT", maxLength: 50, nullable: true),
                    DateInitiated = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ProductCode = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecallNotices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RiskReviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    CreatedByUserId = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskReviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RiskReviews_AspNetUsers_CreatedByUserId",
                        column: x => x.CreatedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ReviewNotices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RiskReviewId = table.Column<int>(type: "INTEGER", nullable: false),
                    RecallNoticeId = table.Column<int>(type: "INTEGER", nullable: false),
                    Relevance = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    EmployeeNote = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    AddedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReviewNotices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReviewNotices_RecallNotices_RecallNoticeId",
                        column: x => x.RecallNoticeId,
                        principalTable: "RecallNotices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReviewNotices_RiskReviews_RiskReviewId",
                        column: x => x.RiskReviewId,
                        principalTable: "RiskReviews",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ReviewShares",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RiskReviewId = table.Column<int>(type: "INTEGER", nullable: false),
                    CustomerUserId = table.Column<string>(type: "TEXT", nullable: false),
                    SharedByUserId = table.Column<string>(type: "TEXT", nullable: false),
                    SharedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReviewShares", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReviewShares_AspNetUsers_CustomerUserId",
                        column: x => x.CustomerUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReviewShares_AspNetUsers_SharedByUserId",
                        column: x => x.SharedByUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ReviewShares_RiskReviews_RiskReviewId",
                        column: x => x.RiskReviewId,
                        principalTable: "RiskReviews",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RiskReviewId = table.Column<int>(type: "INTEGER", nullable: false),
                    ReviewNoticeId = table.Column<int>(type: "INTEGER", nullable: true),
                    AuthorUserId = table.Column<string>(type: "TEXT", nullable: false),
                    AuthorRole = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Body = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comments_AspNetUsers_AuthorUserId",
                        column: x => x.AuthorUserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Comments_ReviewNotices_ReviewNoticeId",
                        column: x => x.ReviewNoticeId,
                        principalTable: "ReviewNotices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Comments_RiskReviews_RiskReviewId",
                        column: x => x.RiskReviewId,
                        principalTable: "RiskReviews",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Comments_AuthorUserId",
                table: "Comments",
                column: "AuthorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_ReviewNoticeId",
                table: "Comments",
                column: "ReviewNoticeId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_RiskReviewId",
                table: "Comments",
                column: "RiskReviewId");

            migrationBuilder.CreateIndex(
                name: "IX_RecallNotices_RecallNumber",
                table: "RecallNotices",
                column: "RecallNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReviewNotices_RecallNoticeId",
                table: "ReviewNotices",
                column: "RecallNoticeId");

            migrationBuilder.CreateIndex(
                name: "IX_ReviewNotices_RiskReviewId_RecallNoticeId",
                table: "ReviewNotices",
                columns: new[] { "RiskReviewId", "RecallNoticeId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReviewShares_CustomerUserId",
                table: "ReviewShares",
                column: "CustomerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ReviewShares_RiskReviewId_CustomerUserId",
                table: "ReviewShares",
                columns: new[] { "RiskReviewId", "CustomerUserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReviewShares_SharedByUserId",
                table: "ReviewShares",
                column: "SharedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_RiskReviews_CreatedByUserId",
                table: "RiskReviews",
                column: "CreatedByUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "ReviewShares");

            migrationBuilder.DropTable(
                name: "ReviewNotices");

            migrationBuilder.DropTable(
                name: "RecallNotices");

            migrationBuilder.DropTable(
                name: "RiskReviews");
        }
    }
}
