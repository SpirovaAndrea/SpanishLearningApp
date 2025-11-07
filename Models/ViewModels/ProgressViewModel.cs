namespace SpanishLearningApp.Models.ViewModels
{
    public class ProgressViewModel
    {
        public int CorrectAnswers { get; set; }
        public int TotalAttempts { get; set; }
        public int Points { get; set; }
        public double CompletionPercentage { get; set; }
        public bool HasPassed { get; set; }
        public int RemainingForPass { get; set; }
        public double AccuracyRate => TotalAttempts > 0 ? (CorrectAnswers * 100.0 / TotalAttempts) : 0;
    }
}
