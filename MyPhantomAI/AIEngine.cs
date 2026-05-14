using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace MyPhantomAI
{
    public static class AIEngine
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private const string ANTHROPIC_URL = "https://api.anthropic.com/v1/messages";

        /// <summary>
        /// Generate AI response using Anthropic Claude API
        /// Falls back to local simulation if API key is not configured
        /// </summary>
        public static async Task<string> GenerateResponseAsync(string userMessage, List<ChatMessage> conversationHistory, User? user = null)
        {
            // Check if API key is configured
            if (string.IsNullOrWhiteSpace(AppConfig.ANTHROPIC_API_KEY) || 
                AppConfig.ANTHROPIC_API_KEY.Contains("YOUR_"))
            {
                // Fallback to local simulation
                return await GenerateLocalResponseAsync(userMessage, conversationHistory);
            }

            try
            {
                // Build conversation history for API
                var messages = new List<object>();
                foreach (var msg in conversationHistory)
                {
                    messages.Add(new
                    {
                        role = msg.Type == "user" ? "user" : "assistant",
                        content = msg.Content
                    });
                }

                // Add current message
                messages.Add(new
                {
                    role = "user",
                    content = userMessage
                });

                var systemPrompt = user?.SystemPrompt ?? AppConfig.DEFAULT_SYSTEM_PROMPT;

                var requestBody = new
                {
                    model = AppConfig.ANTHROPIC_MODEL,
                    max_tokens = user?.MaxTokens ?? AppConfig.DEFAULT_MAX_TOKENS,
                    system = systemPrompt,
                    messages = messages,
                    temperature = (double)(user?.Temperature ?? AppConfig.DEFAULT_TEMPERATURE)
                };

                using var content = new StringContent(
                    JsonConvert.SerializeObject(requestBody),
                    Encoding.UTF8,
                    "application/json");

                var request = new HttpRequestMessage(HttpMethod.Post, ANTHROPIC_URL)
                {
                    Content = content
                };

                request.Headers.Add("x-api-key", AppConfig.ANTHROPIC_API_KEY);
                request.Headers.Add("anthropic-version", "2023-06-01");

                var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    // If API fails, fallback to local response
                    return await GenerateLocalResponseAsync(userMessage, conversationHistory);
                }

                var responseJson = await response.Content.ReadAsStringAsync();
                dynamic result = JsonConvert.DeserializeObject(responseJson)!;

                string responseText = result.content[0].text;
                
                // Store interaction for learning
                if (user != null)
                {
                    StoreInteraction(user.Email, "message", userMessage, responseText);
                }

                return responseText;
            }
            catch
            {
                // Fallback to local simulation
                return await GenerateLocalResponseAsync(userMessage, conversationHistory);
            }
        }

        /// <summary>
        /// Local fallback response generation (when API is not available)
        /// </summary>
        private static async Task<string> GenerateLocalResponseAsync(string userMessage, List<ChatMessage> conversationHistory)
        {
            // Simulate network delay
            await Task.Delay(500 + new Random().Next(1000));

            var lower = userMessage.ToLower();

            // Learning logic - extract memories and respond
            if (lower.Contains("my name is") || lower.Contains("i am") || lower.Contains("call me"))
            {
                var nameMatch = System.Text.RegularExpressions.Regex.Match(userMessage, @"(?:my name is|i am|call me)\s+([^\s.,!?]+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                if (nameMatch.Success)
                {
                    var name = nameMatch.Groups[1].Value;
                    AIHelper.AddMemory("identity", $"User's name is {name}");
                    return $"Nice to meet you, {name}! I'll remember that.";
                }
            }

            if (lower.Contains("i like") || lower.Contains("i love") || lower.Contains("my favorite"))
            {
                AIHelper.AddMemory("preferences", userMessage);
                return "Thanks for sharing! I'll keep that in mind for our conversations.";
            }

            if (lower.Contains("i work") || lower.Contains("my job") || lower.Contains("i do"))
            {
                AIHelper.AddMemory("work", userMessage);
                return "Interesting! I'll remember what you do.";
            }

            // Basic responses
            if (lower.Contains("hello") || lower.Contains("hi") || lower.Contains("hey"))
            {
                return "Hello! How can I help you today?";
            }

            if (lower.Contains("how are you"))
            {
                return "I'm doing well, thank you for asking! I'm here and ready to assist you.";
            }

            if (lower.Contains("what can you do") || lower.Contains("help"))
            {
                return "I can chat with you, remember things about you, and learn from our conversations. Try telling me about yourself!";
            }

            if (lower.Contains("tell me about yourself") || lower.Contains("who are you"))
            {
                return "I'm PhantomAI, a self-learning AI assistant. The more we talk, the smarter I get about you and your preferences!";
            }

            if (lower.Contains("learning") || lower.Contains("remember"))
            {
                return "Yes! I learn from every conversation. I remember your preferences, interests, and details you share. Check the sidebar to see what I've learned!";
            }

            // Contextual responses based on conversation history
            if (conversationHistory.Count > 0)
            {
                var lastUserMessage = conversationHistory.FindLast(m => m.Type == "user");
                if (lastUserMessage != null)
                {
                    var lastLower = lastUserMessage.Content.ToLower();
                    if (lastLower.Contains("plan") || lastLower.Contains("schedule"))
                    {
                        return "I'd be happy to help you plan! What would you like to organize - your day, a project, or something else?";
                    }
                }
            }

            // Fallback responses
            var responses = new[]
            {
                "That's interesting! Tell me more.",
                "I see. What else is on your mind?",
                "Thanks for sharing that with me.",
                "How do you feel about that?",
                "What made you think of that?",
                "I'm learning a lot from our conversation!",
                "Fascinating! Please continue.",
                "I understand. Is there anything specific you'd like to explore?"
            };

            return responses[new Random().Next(responses.Length)];
        }

        // Extract insights from memories
        public static List<string> GenerateInsights(List<Memory> memories, Stats stats)
        {
            var insights = new List<string>();

            if (memories.Count == 0)
            {
                return insights;
            }

            var tags = new HashSet<string>(memories.ConvertAll(m => m.Tag));
            if (tags.Count > 0)
            {
                var tagList = string.Join(", ", new List<string>(tags).GetRange(0, Math.Min(3, tags.Count)));
                insights.Add($"Learned about {tags.Count} topics: {tagList}{(tags.Count > 3 ? "..." : "")}");
            }

            if (memories.Count > 5)
            {
                insights.Add("Building comprehensive knowledge base");
            }

            if (stats.Messages > 20)
            {
                insights.Add("Deep conversation patterns detected");
            }

            if (stats.Level > 3)
            {
                insights.Add($"Advanced learning level {stats.Level} achieved");
            }

            return insights;
        }

        /// <summary>
        /// Store interaction for machine learning and analytics
        /// </summary>
        private static void StoreInteraction(string userEmail, string interactionType, string userInput, string aiResponse)
        {
            try
            {
                var interaction = new LearningInteraction
                {
                    UserEmail = userEmail,
                    InteractionType = interactionType,
                    Data = JsonConvert.SerializeObject(new { input = userInput, response = aiResponse }),
                    CreatedAt = DateTime.Now
                };

                // Store in local file system
                var interactionsFile = System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "PhantomStudios",
                    "MyPhantomAI",
                    "interactions.json");

                var interactions = new List<LearningInteraction>();
                if (System.IO.File.Exists(interactionsFile))
                {
                    var json = System.IO.File.ReadAllText(interactionsFile);
                    interactions = JsonConvert.DeserializeObject<List<LearningInteraction>>(json) ?? new List<LearningInteraction>();
                }

                interactions.Add(interaction);
                var newJson = JsonConvert.SerializeObject(interactions, Formatting.Indented);
                System.IO.File.WriteAllText(interactionsFile, newJson);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error storing interaction: {ex.Message}");
            }
        }
    }

    public static class AIHelper
    {
        public static List<Memory> _memories = new List<Memory>();

        public static List<Memory> Memories
        {
            get
            {
                if (_memories.Count == 0)
                {
                    _memories = DataManager.LoadMemories();
                }
                return _memories;
            }
        }

        public static void AddMemory(string tag, string text)
        {
            // Check for duplicates
            foreach (var m in _memories)
            {
                if (m.Text.ToLower() == text.ToLower())
                {
                    return;
                }
            }

            _memories.Add(new Memory
            {
                Tag = tag,
                Text = text,
                Added = DateTime.Now
            });

            DataManager.SaveMemories(_memories);
        }

        public static void DeleteMemory(int index)
        {
            if (index >= 0 && index < _memories.Count)
            {
                _memories.RemoveAt(index);
                DataManager.SaveMemories(_memories);
            }
        }

        public static void ClearMemories()
        {
            _memories.Clear();
            DataManager.SaveMemories(_memories);
        }
    }
}