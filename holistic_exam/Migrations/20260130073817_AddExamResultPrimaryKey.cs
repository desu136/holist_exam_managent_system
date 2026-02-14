using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HEMS.Migrations
{
    /// <inheritdoc />
    public partial class AddExamResultPrimaryKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ResultId",
                table: "ExamResults",
                newName: "ExamResultId");

            migrationBuilder.UpdateData(
                table: "ExamResults",
                keyColumn: "Grade",
                keyValue: null,
                column: "Grade",
                value: "");

            migrationBuilder.AlterColumn<string>(
                name: "Grade",
                table: "ExamResults",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ExamResultId",
                table: "ExamResults",
                newName: "ResultId");

            migrationBuilder.AlterColumn<string>(
                name: "Grade",
                table: "ExamResults",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");
        }
    }
}
