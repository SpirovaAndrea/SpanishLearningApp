using Anthropic.SDK;
using Anthropic.SDK.Constants;
using Anthropic.SDK.Messaging;
using System.Text.Json;
using Anthropic.SDK.Messaging;

namespace SpanishLearningApp.Services
{
    public class ClaudeTranslationService : IAITranslationService
    {
        private readonly AnthropicClient _client;
        private readonly ILogger<ClaudeTranslationService> _logger;

        public ClaudeTranslationService(IConfiguration configuration, ILogger<ClaudeTranslationService> logger)
        {
            var apiKey = configuration["Claude:ApiKey"];
            _client = new AnthropicClient(apiKey);
            _logger = logger;
        }

        public async Task<TranslationCheckResult> CheckTranslation(string englishSentence, string userAnswer, string correctAnswer)
        {
            try
            {
                var prompt = $@"You are a Spanish language teacher evaluating a student's translation.

English sentence: ""{englishSentence}""
Correct Spanish translation: ""{correctAnswer}""
Student's answer: ""{userAnswer}""

Evaluate the student's translation and respond in JSON format:
{{
    ""isCorrect"": true/false,
    ""accuracyScore"": 0-100,
    ""feedback"": ""Brief encouraging feedback (2-3 sentences)""
}}

Criteria:
- If the meaning is correct even with minor grammar/spelling errors, mark as correct
- AccuracyScore: 100 = perfect, 80-99 = minor errors, 60-79 = noticeable errors, <60 = significant errors
- Feedback should be encouraging and highlight what they did well or what to improve
- Keep feedback brief and supportive";

                var messages = new List<Message>
                {
                    new Message(RoleType.User, prompt)
                };

                var parameters = new MessageParameters
                {
                    Messages = messages,
                    Model = AnthropicModels.Claude35Sonnet,
                    MaxTokens = 500,
                    Temperature = 0.3m
                };

                var response = await _client.Messages.GetClaudeMessageAsync(parameters);
                var content = response.Content.OfType<TextContent>().FirstOrDefault()?.Text ?? "";
                // Parse JSON response
                var result = JsonSerializer.Deserialize<ClaudeResponse>(content);

                return new TranslationCheckResult
                {
                    IsCorrect = result?.isCorrect ?? false,
                    Feedback = result?.feedback ?? "Unable to evaluate. Please try again.",
                    AccuracyScore = result?.accuracyScore ?? 0,
                    PointsEarned = CalculatePoints(result?.accuracyScore ?? 0)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking translation with Claude");
                return new TranslationCheckResult
                {
                    IsCorrect = false,
                    Feedback = "Error evaluating answer. Please try again.",
                    AccuracyScore = 0,
                    PointsEarned = 0
                };
            }
        }

        public async Task<string> GetTranslation(string englishSentence)
        {
            try
            {
                var prompt = $"Translate this English sentence to Spanish: \"{englishSentence}\"\n\nProvide ONLY the Spanish translation, nothing else.";

                var messages = new List<Message>
                {
                    new Message(RoleType.User, prompt)
                };

                var parameters = new MessageParameters
                {
                    Messages = messages,
                    Model = AnthropicModels.Claude35Sonnet,
                    MaxTokens = 200,
                    Temperature = 0.3m
                };

                var response = await _client.Messages.GetClaudeMessageAsync(parameters);
                return response.Content.OfType<TextContent>().FirstOrDefault()?.Text?.Trim() ?? "Translation unavailable";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting translation from Claude");
                return "Translation unavailable";
            }
        }

        public async Task<string> GetPronunciationHelp(string spanishSentence)
        {
            try
            {
                var prompt = $"Provide a simple phonetic pronunciation guide for this Spanish sentence: \"{spanishSentence}\"\n\nUse simple English-like phonetics that an English speaker can understand. Keep it brief.";

                var messages = new List<Message>
                {
                    new Message(RoleType.User, prompt)
                };

                var parameters = new MessageParameters
                {
                    Messages = messages,
                    Model = AnthropicModels.Claude35Sonnet,
                    MaxTokens = 300,
                    Temperature = 0.3m
                };

                var response = await _client.Messages.GetClaudeMessageAsync(parameters);
                return response.Content.OfType<TextContent>().FirstOrDefault()?.Text?.Trim() ?? "Pronunciation help unavailable";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting pronunciation from Claude");
                return "Pronunciation help unavailable";
            }
        }

        private int CalculatePoints(double accuracyScore)
        {
            if (accuracyScore >= 95) return 10;
            if (accuracyScore >= 80) return 8;
            if (accuracyScore >= 60) return 5;
            return 2; // Participation points
        }

        private class ClaudeResponse
        {
            public bool isCorrect { get; set; }
            public double accuracyScore { get; set; }
            public string feedback { get; set; }
        }
    }
}