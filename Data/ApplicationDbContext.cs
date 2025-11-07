using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SpanishLearningApp.Models;

namespace SpanishLearningApp.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // These create tables in the database
        public DbSet<QuizQuestion> QuizQuestions { get; set; }
        public DbSet<UserProgress> UserProgresses { get; set; }
        public DbSet<UserAnswer> UserAnswers { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Seed some initial quiz questions (pre-load data)
            builder.Entity<QuizQuestion>().HasData(
                new QuizQuestion
                {
                    Id = 1,
                    EnglishSentence = "Hello, how are you?",
                    SpanishSentence = "Hola, ¿cómo estás?",
                    DifficultyLevel = "Beginner"
                },
                new QuizQuestion
                {
                    Id = 2,
                    EnglishSentence = "I love learning Spanish",
                    SpanishSentence = "Me encanta aprender español",
                    DifficultyLevel = "Beginner"
                },
                new QuizQuestion
                {
                    Id = 3,
                    EnglishSentence = "Where is the library?",
                    SpanishSentence = "¿Dónde está la biblioteca?",
                    DifficultyLevel = "Beginner"
                },
                new QuizQuestion
                {
                    Id = 4,
                    EnglishSentence = "I would like a coffee, please",
                    SpanishSentence = "Me gustaría un café, por favor",
                    DifficultyLevel = "Beginner"
                },
                new QuizQuestion
                {
                    Id = 5,
                    EnglishSentence = "What time is it?",
                    SpanishSentence = "¿Qué hora es?",
                    DifficultyLevel = "Beginner"
                },
                new QuizQuestion
                {
                    Id = 6,
                    EnglishSentence = "Thank you very much",
                    SpanishSentence = "Muchas gracias",
                    DifficultyLevel = "Beginner"
                },
                new QuizQuestion
                {
                    Id = 7,
                    EnglishSentence = "My name is John",
                    SpanishSentence = "Me llamo John",
                    DifficultyLevel = "Beginner"
                },
                new QuizQuestion
                {
                    Id = 8,
                    EnglishSentence = "I don't understand",
                    SpanishSentence = "No entiendo",
                    DifficultyLevel = "Beginner"
                },
                new QuizQuestion
                {
                    Id = 9,
                    EnglishSentence = "Good morning",
                    SpanishSentence = "Buenos días",
                    DifficultyLevel = "Beginner"
                },
                new QuizQuestion
                {
                    Id = 10,
                    EnglishSentence = "See you tomorrow",
                    SpanishSentence = "Hasta mañana",
                    DifficultyLevel = "Beginner"
                }
            );
        }
    }
}