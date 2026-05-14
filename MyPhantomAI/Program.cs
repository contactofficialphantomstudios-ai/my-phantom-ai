using System;
using System.Windows.Forms;

namespace MyPhantomAI
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            try
            {
                ApplicationConfiguration.Initialize();

                // Show login form first
                User? user = null;
                using (var loginForm = new LoginForm())
                {
                    loginForm.TopMost = true;
                    loginForm.Show();
                    loginForm.BringToFront();
                    loginForm.TopMost = false;
                    
                    if (loginForm.ShowDialog() != DialogResult.OK || loginForm.LoggedInUser == null)
                    {
                        // User cancelled login or closed the form
                        return;
                    }
                    user = loginForm.LoggedInUser;
                }

                if (user == null)
                    return;

                // Sync admin status from database
                user.IsAdmin = DataManager.IsAdmin(user.Email);

                // Check if user needs to see subscription offer
                // Owners and admins bypass subscription
                bool needsSubscription = !user.IsSubscribed && !user.IsOwner && !user.IsAdmin;

                if (needsSubscription && user.ChatCount == 0)
                {
                    // New user - show subscription offer
                    using var subForm = new SubscriptionForm(user);
                    subForm.ShowDialog();
                    // Refresh user from database
                    user = DataManager.GetUser(user.Email) ?? user;
                }

                // Check if user has reached free chat limit
                if (needsSubscription && user.FreeChatsRemaining <= 0)
                {
                    // Force subscription
                    using var subForm = new SubscriptionForm(user);
                    if (subForm.ShowDialog() != DialogResult.OK || !subForm.IsSubscribed)
                    {
                        // User didn't subscribe and has no chats left
                        MessageBox.Show(
                            "You have reached your free chat limit. Please subscribe to continue using PhantomAI.",
                            "Chat Limit Reached",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Open main application
                Application.Run(new MainForm(user));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Application Error: {ex.Message}\n\n{ex.StackTrace}", "PhantomAI - Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
            }
        }
    }
}
