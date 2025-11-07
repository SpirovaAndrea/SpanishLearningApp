using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpanishLearningApp.Data;
using SpanishLearningApp.Models;
using SpanishLearningApp.Models.ViewModels;
using SpanishLearningApp.Services;
using System.Security.Claims;

namespace SpanishLearningApp.Controllers
{
    [Authorize]
    public class QuizController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IAITranslationService _aiService;
        private readonly ILogger<QuizController> _logger;

        public QuizController(
            ApplicationDbContext context,
            IAITranslationService aiService,
            ILogger<QuizController> logger)
        {
            _context = context;
            _aiService = aiService;
            _logger = logger;
        }

        // GET: Quiz
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var progress = await GetOrCreateUserProgress(userId);

            var questions = await _context.QuizQuestions
                .Where(q => q.IsActive)
                .OrderBy(q => Guid.NewGuid())
                .Take(5)
                .ToListAsync();

            if (!questions.Any())
            {
                TempData["Error"] = "No questions available. Please contact admin.";
                return RedirectToAction("Index", "Home");
            }

            var firstQuestion = questions.First();
            var viewModel = new QuizViewModel
            {
                CurrentQuestion = firstQuestion,
                CurrentQuestionNumber = 1,
                TotalQuestions = questions.Count,
                CurrentPoints = progress.Points
            };

            // Store question IDs in session for this quiz
            HttpContext.Session.SetString("CurrentQuizQuestions",
                string.Join(",", questions.Select(q => q.Id)));
            HttpContext.Session.SetInt32("CurrentQuestionIndex", 0);

            return View(viewModel);
        }

        // POST: Quiz/SubmitAnswer
        [HttpPost]
        public async Task<IActionResult> SubmitAnswer([FromBody] QuizAnswerViewModel model)
        {
            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var question = await _context.QuizQuestions.FindAsync(model.QuestionId);

                if (question == null)
                {
                    return Json(new { success = false, message = "Question not found" });
                }

                // Check translation with AI
                var result = await _aiService.CheckTranslation(
                    question.EnglishSentence,
                    model.UserAnswer,
                    question.SpanishSentence
                );

                // Save user answer
                var userAnswer = new UserAnswer
                {
                    UserId = userId,
                    QuestionId = model.QuestionId,
                    UserTranslation = model.UserAnswer,
                    IsCorrect = result.IsCorrect,
                    AIFeedback = result.Feedback,
                    PointsEarned = result.PointsEarned
                };
                _context.UserAnswers.Add(userAnswer);

                // Update user progress
                var progress = await GetOrCreateUserProgress(userId);
                progress.TotalAttempts++;
                if (result.IsCorrect)
                {
                    progress.CorrectAnswers++;
                }
                progress.Points += result.PointsEarned;
                progress.LastAttemptDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    isCorrect = result.IsCorrect,
                    feedback = result.Feedback,
                    correctAnswer = question.SpanishSentence,
                    pointsEarned = result.PointsEarned,
                    totalPoints = progress.Points
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting answer");
                return Json(new { success = false, message = "Error processing answer" });
            }
        }

        // POST: Quiz/GetHint
        [HttpPost]
        public async Task<IActionResult> GetHint([FromBody] int questionId)
        {
            try
            {
                var question = await _context.QuizQuestions.FindAsync(questionId);
                if (question == null)
                {
                    return Json(new { success = false, message = "Question not found" });
                }

                var translation = await _aiService.GetTranslation(question.EnglishSentence);

                return Json(new
                {
                    success = true,
                    translation = translation
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting hint");
                return Json(new { success = false, message = "Error getting hint" });
            }
        }

        // POST: Quiz/Speak
        [HttpPost]
        public async Task<IActionResult> Speak([FromBody] int questionId)
        {
            try
            {
                var question = await _context.QuizQuestions.FindAsync(questionId);
                if (question == null)
                {
                    return Json(new { success = false });
                }

                return Json(new
                {
                    success = true,
                    text = question.SpanishSentence,
                    language = "es-ES"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in speak endpoint");
                return Json(new { success = false });
            }
        }

        // GET: Quiz/NextQuestion
        public async Task<IActionResult> NextQuestion()
        {
            var questionIdsStr = HttpContext.Session.GetString("CurrentQuizQuestions");
            var currentIndex = HttpContext.Session.GetInt32("CurrentQuestionIndex") ?? 0;

            if (string.IsNullOrEmpty(questionIdsStr))
            {
                return RedirectToAction("Progress");
            }

            var questionIds = questionIdsStr.Split(',').Select(int.Parse).ToList();
            var nextIndex = currentIndex + 1;

            if (nextIndex >= questionIds.Count)
            {
                // Quiz completed
                HttpContext.Session.Remove("CurrentQuizQuestions");
                HttpContext.Session.Remove("CurrentQuestionIndex");
                return RedirectToAction("Progress");
            }

            var nextQuestionId = questionIds[nextIndex];
            var nextQuestion = await _context.QuizQuestions.FindAsync(nextQuestionId);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var progress = await GetOrCreateUserProgress(userId);

            var viewModel = new QuizViewModel
            {
                CurrentQuestion = nextQuestion,
                CurrentQuestionNumber = nextIndex + 1,
                TotalQuestions = questionIds.Count,
                CurrentPoints = progress.Points
            };

            HttpContext.Session.SetInt32("CurrentQuestionIndex", nextIndex);

            return View("Index", viewModel);
        }

        // GET: Quiz/Progress
        public async Task<IActionResult> Progress()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var progress = await GetOrCreateUserProgress(userId);

            var viewModel = new ProgressViewModel
            {
                CorrectAnswers = progress.CorrectAnswers,
                TotalAttempts = progress.TotalAttempts,
                Points = progress.Points,
                CompletionPercentage = progress.CompletionPercentage,
                HasPassed = progress.HasPassed,
                RemainingForPass = progress.RemainingForPass
            };

            return View(viewModel);
        }

        private async Task<UserProgress> GetOrCreateUserProgress(string userId)
        {
            var progress = await _context.UserProgresses
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (progress == null)
            {
                progress = new UserProgress { UserId = userId };
                _context.UserProgresses.Add(progress);
                await _context.SaveChangesAsync();
            }

            return progress;
        }
    }
}