using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SpanishLearningApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "QuizQuestions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnglishSentence = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SpanishSentence = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DifficultyLevel = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuizQuestions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserProgresses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CorrectAnswers = table.Column<int>(type: "int", nullable: false),
                    TotalAttempts = table.Column<int>(type: "int", nullable: false),
                    Points = table.Column<int>(type: "int", nullable: false),
                    LastAttemptDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserProgresses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserProgresses_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserAnswers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    QuestionId = table.Column<int>(type: "int", nullable: false),
                    UserTranslation = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false),
                    AIFeedback = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    PointsEarned = table.Column<int>(type: "int", nullable: false),
                    AnsweredAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserAnswers_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserAnswers_QuizQuestions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "QuizQuestions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "QuizQuestions",
                columns: new[] { "Id", "CreatedAt", "DifficultyLevel", "EnglishSentence", "IsActive", "SpanishSentence" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 3, 21, 42, 58, 348, DateTimeKind.Utc).AddTicks(8063), "Beginner", "Hello, how are you?", true, "Hola, ¿cómo estás?" },
                    { 2, new DateTime(2025, 11, 3, 21, 42, 58, 348, DateTimeKind.Utc).AddTicks(8069), "Beginner", "I love learning Spanish", true, "Me encanta aprender español" },
                    { 3, new DateTime(2025, 11, 3, 21, 42, 58, 348, DateTimeKind.Utc).AddTicks(8071), "Beginner", "Where is the library?", true, "¿Dónde está la biblioteca?" },
                    { 4, new DateTime(2025, 11, 3, 21, 42, 58, 348, DateTimeKind.Utc).AddTicks(8073), "Beginner", "I would like a coffee, please", true, "Me gustaría un café, por favor" },
                    { 5, new DateTime(2025, 11, 3, 21, 42, 58, 348, DateTimeKind.Utc).AddTicks(8074), "Beginner", "What time is it?", true, "¿Qué hora es?" },
                    { 6, new DateTime(2025, 11, 3, 21, 42, 58, 348, DateTimeKind.Utc).AddTicks(8076), "Beginner", "Thank you very much", true, "Muchas gracias" },
                    { 7, new DateTime(2025, 11, 3, 21, 42, 58, 348, DateTimeKind.Utc).AddTicks(8078), "Beginner", "My name is John", true, "Me llamo John" },
                    { 8, new DateTime(2025, 11, 3, 21, 42, 58, 348, DateTimeKind.Utc).AddTicks(8080), "Beginner", "I don't understand", true, "No entiendo" },
                    { 9, new DateTime(2025, 11, 3, 21, 42, 58, 348, DateTimeKind.Utc).AddTicks(8081), "Beginner", "Good morning", true, "Buenos días" },
                    { 10, new DateTime(2025, 11, 3, 21, 42, 58, 348, DateTimeKind.Utc).AddTicks(8083), "Beginner", "See you tomorrow", true, "Hasta mañana" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserAnswers_QuestionId",
                table: "UserAnswers",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_UserAnswers_UserId",
                table: "UserAnswers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProgresses_UserId",
                table: "UserProgresses",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserAnswers");

            migrationBuilder.DropTable(
                name: "UserProgresses");

            migrationBuilder.DropTable(
                name: "QuizQuestions");
        }
    }
}
