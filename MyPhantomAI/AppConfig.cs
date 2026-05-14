using System;
using System.Collections.Generic;

namespace MyPhantomAI
{
    /// <summary>
    /// Application configuration and constants
    /// </summary>
    public static class AppConfig
    {
        // ==================== App Information ====================
        public const string APP_NAME = "MyPhantom-AI";
        public const string APP_VERSION = "1.0.0";
        public const string COMPANY_NAME = "Phantom Studios";
        public const string SUPPORT_EMAIL = "contact.official.phantom.studios@gmail.com";

        // ==================== Owner & Admin Management ====================
        /// <summary>
        /// Main owner email - has full control, no subscription required
        /// </summary>
        public const string MAIN_OWNER_EMAIL = "eric.uriel.hendrickson@gmail.com";

        /// <summary>
        /// Other owner emails that don't require subscription
        /// </summary>
        public static readonly string[] OWNER_EMAILS = new[]
        {
            "eric.uriel.hendrickson@gmail.com",
            "contact.official.phantom.studios@gmail.com",
            "hyperdiamond676767@gmail.com",
        };

        /// <summary>
        /// Check if email is an owner (bypass all restrictions)
        /// </summary>
        public static bool IsOwnerEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            foreach (var ownerEmail in OWNER_EMAILS)
            {
                if (email.Equals(ownerEmail, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        // ==================== API Keys ====================
        /// <summary>
        /// Anthropic API key for Claude AI
        /// Get from: https://console.anthropic.com/
        /// </summary>
        public const string ANTHROPIC_API_KEY = "YOUR_ANTHROPIC_API_KEY";
        public const string ANTHROPIC_MODEL = "claude-3-5-sonnet-20241022"; // Latest model

        /// <summary>
        /// Rime.ai API key for voice synthesis and recognition
        /// Get from: https://www.rime.ai/
        /// </summary>
        public const string RIME_AI_API_KEY = "YOUR_RIME_AI_API_KEY";
        public const string RIME_AI_BASE_URL = "https://api.rime.ai/v1";

        /// <summary>
        /// Stripe API keys for payment processing
        /// Get from: https://dashboard.stripe.com/
        /// </summary>
        public const string STRIPE_PUBLIC_KEY = "pk_live_YOUR_KEY";
        public const string STRIPE_SECRET_KEY = "sk_live_YOUR_KEY";

        // ==================== Chat Configuration ====================
        public const string DEFAULT_SESSION_ID = "default";
        public const int MAX_HISTORY_LENGTH = 100;
        public const int MESSAGE_DEBOUNCE_TIME = 300;
        public const int AUTO_SAVE_INTERVAL = 10000; // 10 seconds
        public const string DEFAULT_SYSTEM_PROMPT = "You are Phantom, a self-learning AI assistant. Be helpful, creative, and adaptive.";
        public const int DEFAULT_MAX_TOKENS = 2048;
        public const decimal DEFAULT_TEMPERATURE = 0.7m;
        public const int FREE_CHATS_LIMIT = 50;

        // ==================== Subscription Plans ====================
        public static readonly List<SubscriptionPlan> SUBSCRIPTION_PLANS = new List<SubscriptionPlan>
        {
            new SubscriptionPlan
            {
                Id = "monthly",
                Name = "Monthly",
                Price = 35m,
                Period = "/month",
                StripeLink = "https://buy.stripe.com/8x214n4SY9SggpsdOfabK03",
                Badge = ""
            },
            new SubscriptionPlan
            {
                Id = "yearly",
                Name = "Yearly",
                Price = 299m,
                Period = "/year",
                StripeLink = "https://buy.stripe.com/eVqaEX1GMe8wa1425xabK04",
                Badge = "Save 29%"
            }
        };

        // ==================== Voice Configuration ====================
        public const string DEFAULT_VOICE = "default";
        public const decimal DEFAULT_VOICE_SPEED = 1.0m;
        public const decimal DEFAULT_VOICE_VOLUME = 1.0m;
        public const string VOICE_SAMPLE_TEXT = "Hello, I am Phantom AI.";

        /// <summary>
        /// Available voice options from Rime.ai
        /// </summary>
        public static readonly List<VoiceOption> VOICE_OPTIONS = new List<VoiceOption>
        {
            new VoiceOption { Id = "nova", Name = "Nova", Language = "en", Gender = "female" },
            new VoiceOption { Id = "echo", Name = "Echo", Language = "en", Gender = "male" },
            new VoiceOption { Id = "fable", Name = "Fable", Language = "en", Gender = "neutral" },
            new VoiceOption { Id = "onyx", Name = "Onyx", Language = "en", Gender = "male" },
            new VoiceOption { Id = "shimmer", Name = "Shimmer", Language = "en", Gender = "female" },
        };

        // ==================== UI Configuration ====================
        public const int WINDOW_WIDTH = 1200;
        public const int WINDOW_HEIGHT = 800;
        public const bool DARK_MODE_DEFAULT = true;

        // ==================== Feature Flags ====================
        public const bool ENABLE_VOICE_CHAT = true;
        public const bool ENABLE_FILE_UPLOAD = true;
        public const bool ENABLE_MEMORY_LEARNING = true;
        public const bool ENABLE_WEB_ACCESS = true;
        public const bool ENABLE_SUBSCRIPTION_PAYWALL = true;

        // ==================== Premium Features ====================
        /// <summary>
        /// Features that require subscription (not available in free tier)
        /// </summary>
        public static readonly string[] PREMIUM_FEATURES = new[]
        {
            "Unlimited conversations",
            "Persistent self-learning memory",
            "Live web access",
            "End-to-end encrypted",
            "Priority support",
            "Advanced voice options",
            "Custom system prompts",
        };

        // ==================== Database Configuration ====================
        public const string DB_FILENAME = "phantom_ai.db";
        public const string DB_CONNECTION_STRING = "Data Source=phantom_ai.db;Version=3;";

        // ==================== Logging ====================
        public const bool ENABLE_LOGGING = true;
        public const string LOG_LEVEL = "Info"; // Trace, Debug, Info, Warning, Error, Critical
        public const string LOG_FILENAME = "phantom_ai.log";
    }
}
