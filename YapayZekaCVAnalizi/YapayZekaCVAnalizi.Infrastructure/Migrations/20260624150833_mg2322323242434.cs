using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YapayZekaCVAnalizi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mg2322323242434 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CvAnalyses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<string>(type: "varchar(50)", nullable: false),
                    ProcessedCVCount = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CvAnalyses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CvCandidates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Rank = table.Column<int>(type: "int", nullable: false),
                    CandidateName = table.Column<string>(type: "varchar(255)", nullable: false),
                    PdfFileName = table.Column<string>(type: "varchar(500)", nullable: false),
                    AverageScore = table.Column<double>(type: "float", nullable: false),
                    ShortEvaluation = table.Column<string>(type: "varchar(1000)", nullable: false),
                    CvAnalysisId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CvCandidates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CvCandidates_CvAnalyses_CvAnalysisId",
                        column: x => x.CvAnalysisId,
                        principalTable: "CvAnalyses",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DetailedScores",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UniversityAndDepartment = table.Column<int>(type: "int", nullable: false),
                    ForeignLanguages = table.Column<int>(type: "int", nullable: false),
                    Projects = table.Column<int>(type: "int", nullable: false),
                    Internships = table.Column<int>(type: "int", nullable: false),
                    AiCompetency = table.Column<int>(type: "int", nullable: false),
                    CvCandidateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetailedScores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DetailedScores_CvCandidates_CvCandidateId",
                        column: x => x.CvCandidateId,
                        principalTable: "CvCandidates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CvCandidates_CvAnalysisId",
                table: "CvCandidates",
                column: "CvAnalysisId");

            migrationBuilder.CreateIndex(
                name: "IX_DetailedScores_CvCandidateId",
                table: "DetailedScores",
                column: "CvCandidateId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DetailedScores");

            migrationBuilder.DropTable(
                name: "CvCandidates");

            migrationBuilder.DropTable(
                name: "CvAnalyses");
        }
    }
}
