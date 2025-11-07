namespace SpanishLearningApp.Services
{
    public interface IAITranslationService
    {
        Task<TranslationCheckResult> CheckTranslation(string englishSentence, string userAnswer, string correctAnswer);
        Task<string> GetTranslation(string englishSentence);
        Task<string> GetPronunciationHelp(string spanishSentence);
    }

    public class TranslationCheckResult
    {
        public bool IsCorrect { get; set; }
        public string Feedback { get; set; }
        public int PointsEarned { get; set; }
        public double AccuracyScore { get; set; }
    }
}