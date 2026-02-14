using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HEMS.Migrations
{
    /// <inheritdoc />
    public partial class MakeChoiceIdNullableInExamAttempt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExamAttempts_Choices_ChoiceId",
                table: "ExamAttempts");

            migrationBuilder.AlterColumn<int>(
                name: "ChoiceId",
                table: "ExamAttempts",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_ExamAttempts_Choices_ChoiceId",
                table: "ExamAttempts",
                column: "ChoiceId",
                principalTable: "Choices",
                principalColumn: "ChoiceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ExamAttempts_Choices_ChoiceId",
                table: "ExamAttempts");

            migrationBuilder.AlterColumn<int>(
                name: "ChoiceId",
                table: "ExamAttempts",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ExamAttempts_Choices_ChoiceId",
                table: "ExamAttempts",
                column: "ChoiceId",
                principalTable: "Choices",
                principalColumn: "ChoiceId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
