using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace SpanishLearningApp.Models
{
    public class UserAnswer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public IdentityUser User { get; set; }

        public int QuestionId { get; set; }

        [ForeignKey("QuestionId")]
        public QuizQuestion Question { get; set; }

        [Required]
        [MaxLength(500)]
        public string UserTranslation { get; set; }

        public bool IsCorrect { get; set; }

        [MaxLength(1000)]
        public string AIFeedback { get; set; }

        public int PointsEarned { get; set; }

        public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;
    }
}