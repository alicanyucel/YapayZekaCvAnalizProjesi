using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YapayZekaCVAnalizi.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCvAnalysisIdAndAnalysisType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AnalysisType",
                table: "CvInfos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "CvAnalysisId",
                table: "CvInfos",
                type: "uniqueidentifier",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AnalysisType",
                table: "CvInfos");

            migrationBuilder.DropColumn(
                name: "CvAnalysisId",
                table: "CvInfos");
        }
    }
}
