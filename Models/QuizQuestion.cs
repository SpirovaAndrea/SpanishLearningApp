using System.ComponentModel.DataAnnotations;

namespace SpanishLearningApp.Models
{
    public class QuizQuestion
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(500)]
        public string EnglishSentence { get; set; }

        [Required]
        [MaxLength(500)]
        public string SpanishSentence { get; set; }

        [MaxLength(100)]
        public string DifficultyLevel { get; set; } = "Beginner";

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}