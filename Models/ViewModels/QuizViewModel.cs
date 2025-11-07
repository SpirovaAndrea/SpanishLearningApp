using SpanishLearningApp.Models;

namespace SpanishLearningApp.Models.ViewModels
{
    public class QuizViewModel
    {
        public QuizQuestion CurrentQuestion { get; set; }
        public int CurrentQuestionNumber { get; set; }
        public int TotalQuestions { get; set; }
        public int CurrentPoints { get; set; }
    }

    public class QuizAnswerViewModel
    {
        public int QuestionId { get; set; }
        public string UserAnswer { get; set; }
    }

    public class QuizResultViewModel
    {
        public bool IsCorrect { get; set; }
        public string AIFeedback { get; set; }
        public string CorrectAnswer { get; set; }
        public int PointsEarned { get; set; }
    }
}