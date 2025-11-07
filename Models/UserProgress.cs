using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace SpanishLearningApp.Models
{
    public class UserProgress
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public IdentityUser User { get; set; }

        public int CorrectAnswers { get; set; } = 0;

        public int TotalAttempts { get; set; } = 0;

        public int Points { get; set; } = 0;

        public DateTime LastAttemptDate { get; set; } = DateTime.UtcNow;

        [NotMapped]
        public double CompletionPercentage => CorrectAnswers >= 20 ? 100 : (CorrectAnswers * 5);

        [NotMapped]
        public bool HasPassed => CorrectAnswers >= 20;

        [NotMapped]
        public int RemainingForPass => Math.Max(0, 20 - CorrectAnswers);
    }
}