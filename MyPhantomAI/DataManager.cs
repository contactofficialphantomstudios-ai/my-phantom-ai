using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;

namespace MyPhantomAI
{
    public static class DataManager
    {
        private static readonly string DataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "PhantomStudios",
            "MyPhantomAI"
        );

        private static readonly string HistoryFile = Path.Combine(DataPath, "history.json");
        private static readonly string MemoriesFile = Path.Combine(DataPath, "memories.json");
        private static readonly string StatsFile = Path.Combine(DataPath, "stats.json");
        private static readonly string UsersFile = Path.Combine(DataPath, "users.json");
        private static readonly string AdminsFile = Path.Combine(DataPath, "admins.json");

        // Owner emails with full free access
        public static readonly HashSet<string> OwnerEmails = new HashSet<string>
        {
            "eric.uriel.hendrickson@gmail.com",
            "contact.official.phantom.studios@gmail.com",
            "hyperdiamond676767@gmail.com"
        };

        static DataManager()
        {
            EnsureDataDirectory();
        }

        private static void EnsureDataDirectory()
        {
            if (!Directory.Exists(DataPath))
            {
                Directory.CreateDirectory(DataPath);
            }
        }

        // Chat History
        public static List<ChatMessage> LoadHistory()
        {
            try
            {
                if (File.Exists(HistoryFile))
                {
                    var json = File.ReadAllText(HistoryFile);
                    return JsonConvert.DeserializeObject<List<ChatMessage>>(json) ?? new List<ChatMessage>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading history: {ex.Message}");
            }
            return new List<ChatMessage>();
        }

        public static void SaveHistory(List<ChatMessage> history)
        {
            try
            {
                var json = JsonConvert.SerializeObject(history, Formatting.Indented);
                File.WriteAllText(HistoryFile, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving history: {ex.Message}");
            }
        }

        // Memories
        public static List<Memory> LoadMemories()
        {
            try
            {
                if (File.Exists(MemoriesFile))
                {
                    var json = File.ReadAllText(MemoriesFile);
                    return JsonConvert.DeserializeObject<List<Memory>>(json) ?? new List<Memory>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading memories: {ex.Message}");
            }
            return new List<Memory>();
        }

        public static void SaveMemories(List<Memory> memories)
        {
            try
            {
                var json = JsonConvert.SerializeObject(memories, Formatting.Indented);
                File.WriteAllText(MemoriesFile, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving memories: {ex.Message}");
            }
        }

        // Stats
        public static Stats LoadStats()
        {
            try
            {
                if (File.Exists(StatsFile))
                {
                    var json = File.ReadAllText(StatsFile);
                    return JsonConvert.DeserializeObject<Stats>(json) ?? new Stats();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading stats: {ex.Message}");
            }
            return new Stats();
        }

        public static void SaveStats(Stats stats)
        {
            try
            {
                var json = JsonConvert.SerializeObject(stats, Formatting.Indented);
                File.WriteAllText(StatsFile, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving stats: {ex.Message}");
            }
        }

        // Users (simple file-based storage)
        private static Dictionary<string, User> LoadUsers()
        {
            try
            {
                if (File.Exists(UsersFile))
                {
                    var json = File.ReadAllText(UsersFile);
                    return JsonConvert.DeserializeObject<Dictionary<string, User>>(json) ?? new Dictionary<string, User>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading users: {ex.Message}");
            }
            return new Dictionary<string, User>();
        }

        public static void SaveUser(User user)
        {
            try
            {
                var users = LoadUsers();
                users[user.Email] = user;
                var json = JsonConvert.SerializeObject(users, Formatting.Indented);
                File.WriteAllText(UsersFile, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving user: {ex.Message}");
            }
        }

        public static User? GetUser(string email)
        {
            var users = LoadUsers();
            return users.TryGetValue(email, out var user) ? user : null;
        }

        public static bool RegisterUser(string email, string password, out User? user)
        {
            user = null;
            var users = LoadUsers();

            if (users.ContainsKey(email))
            {
                return false;
            }

            var isOwner = OwnerEmails.Contains(email);
            user = new User
            {
                Email = email,
                PasswordHash = ComputeSha256Hash(password),
                CreatedAt = DateTime.Now,
                IsOwner = isOwner,
                IsSubscribed = isOwner,
                ChatCount = 0,
                FreeChatsRemaining = 50,
                Tier = isOwner ? "premium" : "free"
            };

            users[email] = user;
            var json = JsonConvert.SerializeObject(users, Formatting.Indented);
            File.WriteAllText(UsersFile, json);
            return true;
        }

        public static bool ValidateUser(string email, string password, out User? user)
        {
            user = null;
            var users = LoadUsers();

            if (!users.TryGetValue(email, out user))
            {
                return false;
            }

            return user.PasswordHash == ComputeSha256Hash(password);
        }

        public static bool UserExists(string email)
        {
            var users = LoadUsers();
            return users.ContainsKey(email);
        }

        private static string ComputeSha256Hash(string input)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(input);
            var hash = sha256.ComputeHash(bytes);
            return BitConverter.ToString(hash).Replace("-", "").ToLower();
        }

        // Encryption utilities
        public static string EncryptData(string data)
        {
            try
            {
                using var aes = Aes.Create();
                aes.Key = Encoding.UTF8.GetBytes("phantom-default-key-change-in-production".PadRight(32).Substring(0, 32));
                aes.GenerateIV();

                using var encryptor = aes.CreateEncryptor();
                var plainBytes = Encoding.UTF8.GetBytes(data);
                var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

                // Prepend IV to cipher text
                var result = new byte[aes.IV.Length + cipherBytes.Length];
                Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
                Buffer.BlockCopy(cipherBytes, 0, result, aes.IV.Length, cipherBytes.Length);

                return Convert.ToBase64String(result);
            }
            catch
            {
                return data;
            }
        }

        // ==================== Admin Management ====================
        private static List<AdminUser> LoadAdmins()
        {
            try
            {
                if (File.Exists(AdminsFile))
                {
                    var json = File.ReadAllText(AdminsFile);
                    return JsonConvert.DeserializeObject<List<AdminUser>>(json) ?? new List<AdminUser>();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading admins: {ex.Message}");
            }
            return new List<AdminUser>();
        }

        public static void SaveAdmins(List<AdminUser> admins)
        {
            try
            {
                var json = JsonConvert.SerializeObject(admins, Formatting.Indented);
                File.WriteAllText(AdminsFile, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving admins: {ex.Message}");
            }
        }

        /// <summary>
        /// Check if email is an admin (has admin privileges)
        /// </summary>
        public static bool IsAdmin(string email)
        {
            // Owners are always admins
            if (OwnerEmails.Contains(email))
                return true;

            var admins = LoadAdmins();
            return admins.Any(a => a.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Add a new admin
        /// </summary>
        public static bool AddAdmin(string email, string addedByEmail)
        {
            if (string.IsNullOrWhiteSpace(email) || !OwnerEmails.Contains(addedByEmail))
                return false;

            var admins = LoadAdmins();
            if (admins.Any(a => a.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
                return false; // Already an admin

            admins.Add(new AdminUser
            {
                Email = email,
                AddedAt = DateTime.Now,
                AddedByEmail = addedByEmail
            });

            // Mark user as admin
            var user = GetUser(email);
            if (user != null)
            {
                user.IsAdmin = true;
                user.IsSubscribed = true; // Admins get free access
                SaveUser(user);
            }

            SaveAdmins(admins);
            return true;
        }

        /// <summary>
        /// Remove an admin
        /// </summary>
        public static bool RemoveAdmin(string email, string removedByEmail)
        {
            if (string.IsNullOrWhiteSpace(email) || !OwnerEmails.Contains(removedByEmail))
                return false;

            var admins = LoadAdmins();
            var adminToRemove = admins.FirstOrDefault(a => a.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            if (adminToRemove == null)
                return false; // Not an admin

            admins.Remove(adminToRemove);

            // Update user
            var user = GetUser(email);
            if (user != null)
            {
                user.IsAdmin = false;
                SaveUser(user);
            }

            SaveAdmins(admins);
            return true;
        }

        /// <summary>
        /// Get all admins
        /// </summary>
        public static List<AdminUser> GetAllAdmins()
        {
            return LoadAdmins();
        }

        // ==================== User Access Control ====================
        /// <summary>
        /// Check if user has free/unlimited access (owner or admin)
        /// </summary>
        public static bool HasUnlimitedAccess(User user)
        {
            return user.IsOwner || user.IsAdmin || user.IsSubscribed;
        }

        /// <summary>
        /// Check if user can access premium features
        /// </summary>
        public static bool CanAccessPremium(User user)
        {
            return user.IsOwner || user.IsAdmin || user.IsSubscribed;
        }

        public static string DecryptData(string encryptedData)
        {
            try
            {
                var fullCipher = Convert.FromBase64String(encryptedData);

                using var aes = Aes.Create();
                aes.Key = Encoding.UTF8.GetBytes("phantom-default-key-change-in-production".PadRight(32).Substring(0, 32));

                // Extract IV
                var iv = new byte[aes.IV.Length];
                Buffer.BlockCopy(fullCipher, 0, iv, 0, iv.Length);
                aes.IV = iv;

                // Extract cipher text
                var cipherBytes = new byte[fullCipher.Length - iv.Length];
                Buffer.BlockCopy(fullCipher, iv.Length, cipherBytes, 0, cipherBytes.Length);

                using var decryptor = aes.CreateDecryptor();
                var plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);

                return Encoding.UTF8.GetString(plainBytes);
            }
            catch
            {
                return encryptedData;
            }
        }
    }
}