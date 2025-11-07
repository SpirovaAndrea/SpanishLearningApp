using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpanishLearningApp.Data;
using SpanishLearningApp.Models;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;

namespace SpanishLearningApp.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AdminController> _logger;

        public AdminController(ApplicationDbContext context, ILogger<AdminController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Admin
        public async Task<IActionResult> Index()
        {
            var questions = await _context.QuizQuestions
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            return View(questions);
        }

        // GET: Admin/Upload
        public IActionResult Upload()
        {
            return View();
        }

        // POST: Admin/Upload
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(IFormFile csvFile)
        {
            if (csvFile == null || csvFile.Length == 0)
            {
                TempData["Error"] = "Please select a CSV file";
                return RedirectToAction("Upload");
            }

            if (!csvFile.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Only CSV files are allowed";
                return RedirectToAction("Upload");
            }

            try
            {
                using (var reader = new StreamReader(csvFile.OpenReadStream()))
                using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HeaderValidated = null,
                    MissingFieldFound = null
                }))
                {
                    var records = csv.GetRecords<QuizQuestionCsv>().ToList();
                    var addedCount = 0;

                    foreach (var record in records)
                    {
                        if (string.IsNullOrWhiteSpace(record.EnglishSentence) ||
                            string.IsNullOrWhiteSpace(record.SpanishSentence))
                        {
                            continue;
                        }

                        var question = new QuizQuestion
                        {
                            EnglishSentence = record.EnglishSentence.Trim(),
                            SpanishSentence = record.SpanishSentence.Trim(),
                            DifficultyLevel = string.IsNullOrWhiteSpace(record.DifficultyLevel)
                                ? "Beginner"
                                : record.DifficultyLevel.Trim(),
                            IsActive = true,
                            CreatedAt = DateTime.UtcNow
                        };

                        _context.QuizQuestions.Add(question);
                        addedCount++;
                    }

                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Successfully added {addedCount} questions from CSV";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading CSV");
                TempData["Error"] = $"Error processing CSV: {ex.Message}";
            }

            return RedirectToAction("Index");
        }

        // POST: Admin/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var question = await _context.QuizQuestions.FindAsync(id);
            if (question != null)
            {
                _context.QuizQuestions.Remove(question);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Question deleted successfully";
            }

            return RedirectToAction("Index");
        }

        // POST: Admin/ToggleActive
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var question = await _context.QuizQuestions.FindAsync(id);
            if (question != null)
            {
                question.IsActive = !question.IsActive;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Question {(question.IsActive ? "activated" : "deactivated")}";
            }

            return RedirectToAction("Index");
        }

        // GET: Admin/ExportTemplate
        public IActionResult ExportTemplate()
        {
            var sampleData = new List<QuizQuestionCsv>
            {
                new QuizQuestionCsv
                {
                    EnglishSentence = "Good morning",
                    SpanishSentence = "Buenos días",
                    DifficultyLevel = "Beginner"
                },
                new QuizQuestionCsv
                {
                    EnglishSentence = "Thank you very much",
                    SpanishSentence = "Muchas gracias",
                    DifficultyLevel = "Beginner"
                }
            };

            using (var writer = new StringWriter())
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                csv.WriteRecords(sampleData);
                var csvContent = writer.ToString();
                var bytes = System.Text.Encoding.UTF8.GetBytes(csvContent);
                return File(bytes, "text/csv", "quiz_template.csv");
            }
        }
    }

    // CSV mapping class
    public class QuizQuestionCsv
    {
        public string EnglishSentence { get; set; }
        public string SpanishSentence { get; set; }
        public string DifficultyLevel { get; set; }
    }
}