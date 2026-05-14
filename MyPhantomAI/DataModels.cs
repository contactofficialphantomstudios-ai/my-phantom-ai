using System;
using System.Collections.Generic;

namespace MyPhantomAI
{
    // Memory entry stored when AI learns about user
    public class Memory
    {
        public string Tag { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public DateTime Added { get; set; }
    }

    // Application statistics
    public class Stats
    {
        public int Level { get; set; } = 1;
        public int Messages { get; set; } = 0;
        public int Topics { get; set; } = 0;
    }

    // Chat message in conversation history
    public class ChatMessage
    {
        public string Type { get; set; } = string.Empty; // "user" or "ai"
        public string Content { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }

    // User data for authentication
    public class User
    {
        // Authentication
        public string Email { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string RecoveryEmail { get; set; } = string.Empty;

        // OAuth
        public string GoogleId { get; set; } = string.Empty;
        public string ProfilePicture { get; set; } = string.Empty;

        // Subscription & Billing
        public string Tier { get; set; } = "free"; // free, monthly, yearly
        public bool IsSubscribed { get; set; }
        public DateTime? SubscribedAt { get; set; }
        public DateTime? SubscriptionRenewsAt { get; set; }
        public string SubscriptionId { get; set; } = string.Empty;
        
        // Payment Information (encrypted in storage)
        public string CardLast4 { get; set; } = string.Empty;
        public string CardBrand { get; set; } = string.Empty; // visa, mastercard, amex
        public string PaymentMethodId { get; set; } = string.Empty;
        public string EncryptedCardData { get; set; } = string.Empty;

        // Permissions & Status
        public bool IsOwner { get; set; }
        public bool IsAdmin { get; set; }
        public int ChatCount { get; set; }
        public int FreeChatsRemaining { get; set; } = 50;
        
        // Preferences
        public string PreferredVoice { get; set; } = "default";
        public bool AutoPlayVoice { get; set; } = false;
        public string SystemPrompt { get; set; } = "You are Phantom, a self-learning AI assistant. Be helpful, creative, and adaptive.";
        public int MaxTokens { get; set; } = 2048;
        public decimal Temperature { get; set; } = 0.7m;
        public bool DarkMode { get; set; } = true;

        // Privacy Settings
        public bool DuckDuckGoEnabled { get; set; } = true;
        public bool TrackerBlockingEnabled { get; set; } = true;
        public bool DataBrokerBlockingEnabled { get; set; } = true;
        public bool EncryptionEnabled { get; set; } = true;

        // Timestamps
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public DateTime? LastBilledAt { get; set; }
    }

    // Chat session
    public class ChatSession
    {
        public List<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public string Title { get; set; } = "New Chat";
    }

    // File attachment data
    public class AttachedFile
    {
        public string Name { get; set; } = string.Empty;
        public string MimeType { get; set; } = string.Empty;
        public string EncryptedContent { get; set; } = string.Empty;
    }

    // Voice configuration for Rime.ai
    public class VoiceOption
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Language { get; set; } = "en";
        public string Gender { get; set; } = "neutral"; // male, female, neutral
    }

    // Admin entry
    public class AdminUser
    {
        public string Email { get; set; } = string.Empty;
        public DateTime AddedAt { get; set; }
        public string AddedByEmail { get; set; } = string.Empty;
    }

    // Subscription plan
    public class SubscriptionPlan
    {
        public string Id { get; set; } = string.Empty; // "monthly" or "yearly"
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Period { get; set; } = string.Empty;
        public string StripeLink { get; set; } = string.Empty;
        public string Badge { get; set; } = string.Empty;
    }

    // Learning/Memory storage
    public class LearningInteraction
    {
        public string UserEmail { get; set; } = string.Empty;
        public string InteractionType { get; set; } = string.Empty; // "message", "file_upload", etc.
        public string Data { get; set; } = string.Empty; // JSON serialized data
        public DateTime CreatedAt { get; set; }
    }
}