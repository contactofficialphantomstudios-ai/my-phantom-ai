using System;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace MyPhantomAI
{
    public class LoginForm : Form
    {
        private Label _statusLabel = null!;
        private Button _submitBtn = null!;
        private Button _loginTabBtn = null!;
        private Button _registerTabBtn = null!;
        private Panel _authPanel = null!;
        private bool _isLoginMode = true;

        // Login Controls
        private TextBox _emailInput = null!;
        private TextBox _passwordInput = null!;

        // Register Controls
        private TextBox _regUsernameInput = null!;
        private TextBox _regEmailInput = null!;
        private TextBox _regPhoneInput = null!;
        private TextBox _regRecoveryEmailInput = null!;
        private TextBox _regPasswordInput = null!;
        private TextBox _regConfirmPasswordInput = null!;

        // Colors (matching MainForm)
        private static readonly Color BgColor = Color.FromArgb(5, 10, 20);
        private static readonly Color Bg2Color = Color.FromArgb(10, 18, 32);
        private static readonly Color SurfaceColor = Color.FromArgb(17, 29, 48);
        private static readonly Color Surface2Color = Color.FromArgb(22, 34, 56);
        private static readonly Color AccentColor = Color.FromArgb(0, 212, 255);
        private static readonly Color TextColor = Color.FromArgb(232, 244, 255);
        private static readonly Color Text2Color = Color.FromArgb(138, 168, 200);
        private static readonly Color Text3Color = Color.FromArgb(74, 106, 138);
        private static readonly Color BorderColor = Color.FromArgb(25, 45, 80);
        private static readonly Color Border2Color = Color.FromArgb(40, 70, 110);

        // Backend Configuration
        private const string BackendUrl = "http://localhost:5000";

        public User? LoggedInUser { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "PhantomAI - Login / Register";
            this.Size = new Size(600, 850);
            this.MinimumSize = new Size(600, 850);
            this.BackColor = BgColor;
            this.ForeColor = TextColor;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.DoubleBuffered = true;

            var mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = BgColor,
                Padding = new Padding(30),
                AutoScroll = false
            };

            // Logo - Simple colored panel instead of image
            var logoPanel = new Panel
            {
                Location = new Point(250, 30),
                Size = new Size(100, 100),
                BackColor = AccentColor,
                BorderStyle = BorderStyle.FixedSingle
            };
            logoPanel.Paint += (s, e) =>
            {
                e.Graphics.Clear(Accent3Color);
                var pen = new Pen(AccentColor, 3);
                e.Graphics.DrawRectangle(pen, 5, 5, logoPanel.Width - 11, logoPanel.Height - 11);
                var font = new Font("Segoe UI", 48, FontStyle.Bold);
                e.Graphics.DrawString("Φ", font, new SolidBrush(AccentColor), new PointF(25, 20));
            };

            mainPanel.Controls.Add(logoPanel);

            // Title
            var titleLabel = new Label
            {
                AutoSize = false,
                Location = new Point(30, 150),
                Size = new Size(540, 40),
                BackColor = Color.Transparent,
                ForeColor = TextColor,
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                Text = "PhantomAI",
                TextAlign = ContentAlignment.MiddleCenter
            };
            mainPanel.Controls.Add(titleLabel);

            // Tab Buttons with improved styling
            _loginTabBtn = new Button
            {
                Location = new Point(30, 200),
                Size = new Size(265, 40),
                BackColor = AccentColor,
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Text = "Login",
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            _loginTabBtn.FlatAppearance.BorderSize = 0;
            _loginTabBtn.Click += (s, e) => SwitchToLoginMode();
            _loginTabBtn.MouseEnter += (s, e) => { if (_loginTabBtn.BackColor == AccentColor) _loginTabBtn.BackColor = Color.FromArgb(0, 200, 240); };
            _loginTabBtn.MouseLeave += (s, e) => { if (_loginTabBtn.BackColor == Color.FromArgb(0, 200, 240)) _loginTabBtn.BackColor = AccentColor; };
            mainPanel.Controls.Add(_loginTabBtn);

            _registerTabBtn = new Button
            {
                Location = new Point(305, 200),
                Size = new Size(265, 40),
                BackColor = SurfaceColor,
                ForeColor = Text2Color,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Text = "Register",
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            _registerTabBtn.FlatAppearance.BorderColor = Border2Color;
            _registerTabBtn.FlatAppearance.BorderSize = 1;
            _registerTabBtn.Click += (s, e) => SwitchToRegisterMode();
            _registerTabBtn.MouseEnter += (s, e) => { if (_registerTabBtn.BackColor == SurfaceColor) _registerTabBtn.BackColor = Surface2Color; };
            _registerTabBtn.MouseLeave += (s, e) => { if (_registerTabBtn.BackColor == Surface2Color) _registerTabBtn.BackColor = SurfaceColor; };
            mainPanel.Controls.Add(_registerTabBtn);

            // Auth Panel (scrollable for register mode)
            _authPanel = new Panel
            {
                Location = new Point(30, 245),
                Size = new Size(540, 500),
                BackColor = SurfaceColor,
                BorderStyle = BorderStyle.FixedSingle,
                AutoScroll = true,
                Padding = new Padding(0)
            };

            _authPanel.Paint += (s, e) =>
            {
                e.Graphics.Clear(SurfaceColor);
                using var pen = new Pen(Border2Color, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, _authPanel.Width - 1, _authPanel.Height - 1);
            };

            // Status Label
            _statusLabel = new Label
            {
                AutoSize = false,
                Location = new Point(20, 20),
                Size = new Size(500, 30),
                BackColor = Color.Transparent,
                ForeColor = Text2Color,
                Font = new Font("Segoe UI", 11),
                Text = "Enter your credentials below",
                TextAlign = ContentAlignment.MiddleCenter
            };
            _authPanel.Controls.Add(_statusLabel);

            mainPanel.Controls.Add(_authPanel);

            this.Controls.Add(mainPanel);

            // Initialize login form
            SwitchToLoginMode();
        }

        private void SwitchToLoginMode()
        {
            _isLoginMode = true;
            _loginTabBtn.BackColor = AccentColor;
            _loginTabBtn.ForeColor = Color.Black;
            _loginTabBtn.FlatAppearance.BorderSize = 0;
            _registerTabBtn.BackColor = SurfaceColor;
            _registerTabBtn.ForeColor = Text2Color;
            _registerTabBtn.FlatAppearance.BorderColor = Border2Color;
            _registerTabBtn.FlatAppearance.BorderSize = 1;

            _authPanel.Controls.Clear();
            _authPanel.Controls.Add(_statusLabel);

            int yPos = 60;

            // Email Label
            var emailLabel = new Label
            {
                AutoSize = false,
                Location = new Point(20, yPos),
                Size = new Size(500, 20),
                BackColor = Color.Transparent,
                ForeColor = Text2Color,
                Font = new Font("Segoe UI", 10),
                Text = "Email",
                TextAlign = ContentAlignment.MiddleLeft
            };
            _authPanel.Controls.Add(emailLabel);
            yPos += 25;

            // Email Input
            _emailInput = new TextBox
            {
                Location = new Point(20, yPos),
                Size = new Size(500, 35),
                BackColor = Bg2Color,
                ForeColor = TextColor,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle
            };
            _authPanel.Controls.Add(_emailInput);
            yPos += 45;

            // Password Label
            var passwordLabel = new Label
            {
                AutoSize = false,
                Location = new Point(20, yPos),
                Size = new Size(500, 20),
                BackColor = Color.Transparent,
                ForeColor = Text2Color,
                Font = new Font("Segoe UI", 10),
                Text = "Password",
                TextAlign = ContentAlignment.MiddleLeft
            };
            _authPanel.Controls.Add(passwordLabel);
            yPos += 25;

            // Password Input
            _passwordInput = new TextBox
            {
                Location = new Point(20, yPos),
                Size = new Size(500, 35),
                BackColor = Bg2Color,
                ForeColor = TextColor,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = true
            };
            _authPanel.Controls.Add(_passwordInput);
            yPos += 55;

            // Submit Button
            _submitBtn = new Button
            {
                Location = new Point(50, yPos),
                Size = new Size(440, 45),
                BackColor = AccentColor,
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Text = "Login",
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            _submitBtn.FlatAppearance.BorderSize = 0;
            _submitBtn.MouseEnter += (s, e) => _submitBtn.BackColor = Color.FromArgb(0, 200, 240);
            _submitBtn.MouseLeave += (s, e) => _submitBtn.BackColor = AccentColor;
            _submitBtn.Click += LoginBtn_Click;
            _authPanel.Controls.Add(_submitBtn);

            _statusLabel.Text = "Enter your credentials below";
        }

        private void SwitchToRegisterMode()
        {
            _isLoginMode = false;
            _registerTabBtn.BackColor = AccentColor;
            _registerTabBtn.ForeColor = Color.Black;
            _registerTabBtn.FlatAppearance.BorderSize = 0;
            _loginTabBtn.BackColor = SurfaceColor;
            _loginTabBtn.ForeColor = Text2Color;
            _loginTabBtn.FlatAppearance.BorderColor = Border2Color;
            _loginTabBtn.FlatAppearance.BorderSize = 1;

            _authPanel.Controls.Clear();
            _authPanel.Controls.Add(_statusLabel);

            int yPos = 60;

            // Username
            AddLabel(_authPanel, "Username", 20, yPos);
            yPos += 25;
            _regUsernameInput = AddTextBox(_authPanel, "Choose a username", 20, yPos);
            yPos += 45;

            // Email
            AddLabel(_authPanel, "Email", 20, yPos);
            yPos += 25;
            _regEmailInput = AddTextBox(_authPanel, "you@example.com", 20, yPos);
            yPos += 45;

            // Phone Number
            AddLabel(_authPanel, "Phone Number", 20, yPos);
            yPos += 25;
            _regPhoneInput = AddTextBox(_authPanel, "+1 (555) 123-4567", 20, yPos);
            yPos += 45;

            // Recovery Email
            AddLabel(_authPanel, "Recovery Email", 20, yPos);
            yPos += 25;
            _regRecoveryEmailInput = AddTextBox(_authPanel, "backup@example.com", 20, yPos);
            yPos += 45;

            // Password
            AddLabel(_authPanel, "Password", 20, yPos);
            yPos += 25;
            _regPasswordInput = AddTextBox(_authPanel, "••••••••", 20, yPos, true);
            yPos += 45;

            // Confirm Password
            AddLabel(_authPanel, "Confirm Password", 20, yPos);
            yPos += 25;
            _regConfirmPasswordInput = AddTextBox(_authPanel, "••••••••", 20, yPos, true);
            yPos += 55;

            // Submit Button
            _submitBtn = new Button
            {
                Location = new Point(50, yPos),
                Size = new Size(440, 45),
                BackColor = AccentColor,
                ForeColor = Color.Black,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Text = "Register",
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            _submitBtn.FlatAppearance.BorderSize = 0;
            _submitBtn.MouseEnter += (s, e) => _submitBtn.BackColor = Color.FromArgb(0, 200, 240);
            _submitBtn.MouseLeave += (s, e) => _submitBtn.BackColor = AccentColor;
            _submitBtn.Click += RegisterBtn_Click;
            _authPanel.Controls.Add(_submitBtn);

            _statusLabel.Text = "Create your account below";
        }

        private void AddLabel(Panel panel, string text, int x, int y)
        {
            var label = new Label
            {
                AutoSize = false,
                Location = new Point(x, y),
                Size = new Size(500, 20),
                BackColor = Color.Transparent,
                ForeColor = Text2Color,
                Font = new Font("Segoe UI", 10),
                Text = text,
                TextAlign = ContentAlignment.MiddleLeft
            };
            panel.Controls.Add(label);
        }

        private TextBox AddTextBox(Panel panel, string placeholder, int x, int y, bool isPassword = false)
        {
            var textBox = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(500, 35),
                BackColor = Bg2Color,
                ForeColor = TextColor,
                Font = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = isPassword
            };
            
            // Placeholder text
            textBox.Text = isPassword ? "" : placeholder;
            textBox.ForeColor = isPassword ? TextColor : Text3Color;
            
            textBox.GotFocus += (s, e) =>
            {
                if (!isPassword && textBox.Text == placeholder)
                {
                    textBox.Text = "";
                    textBox.ForeColor = TextColor;
                }
            };
            
            textBox.LostFocus += (s, e) =>
            {
                if (!isPassword && string.IsNullOrEmpty(textBox.Text))
                {
                    textBox.Text = placeholder;
                    textBox.ForeColor = Text3Color;
                }
            };

            panel.Controls.Add(textBox);
            return textBox;
        }

        private async void LoginBtn_Click(object? sender, EventArgs e)
        {
            try
            {
                var email = _emailInput.Text.Trim();
                var password = _passwordInput.Text;

                if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                {
                    UpdateStatus("Please enter email and password");
                    return;
                }

                _submitBtn.Enabled = false;
                _submitBtn.Text = "Logging in...";
                UpdateStatus("Authenticating...");

                // Check for demo credentials
                if (email == "demo@phantom.ai" && password == "demo")
                {
                    var demoUser = new User
                    {
                        Email = "demo@phantom.ai",
                        Name = "Demo User",
                        CreatedAt = DateTime.UtcNow,
                        LastLoginAt = DateTime.UtcNow,
                        IsOwner = false,
                        IsSubscribed = false,
                        Tier = "free",
                        FreeChatsRemaining = 50
                    };
                    LoggedInUser = demoUser;
                    UpdateStatus("Demo login successful!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    return;
                }

                // Try backend login
                var user = await PerformLogin(email, password);

                if (user != null)
                {
                    LoggedInUser = user;
                    UpdateStatus("Login successful!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    UpdateStatus("Login failed: Invalid credentials");
                    _submitBtn.Enabled = true;
                    _submitBtn.Text = "Login";
                }
            }
            catch (Exception ex)
            {
                UpdateStatus($"Connection Error: Backend unavailable. Try demo@phantom.ai / demo");
                _submitBtn.Enabled = true;
                _submitBtn.Text = "Login";
            }
        }

        private async void RegisterBtn_Click(object? sender, EventArgs e)
        {
            try
            {
                var username = _regUsernameInput.Text.Trim();
                var email = _regEmailInput.Text.Trim();
                var phone = _regPhoneInput.Text.Trim();
                var recoveryEmail = _regRecoveryEmailInput.Text.Trim();
                var password = _regPasswordInput.Text;
                var confirmPassword = _regConfirmPasswordInput.Text;

                // Validation
                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(phone) ||
                    string.IsNullOrEmpty(recoveryEmail) || string.IsNullOrEmpty(password))
                {
                    UpdateStatus("Please fill in all fields");
                    return;
                }

                if (password != confirmPassword)
                {
                    UpdateStatus("Passwords do not match");
                    return;
                }

                _submitBtn.Enabled = false;
                _submitBtn.Text = "Registering...";
                UpdateStatus("Creating your account...");

                // Support demo registration
                if (email.EndsWith("@test.local") || email.Contains("test"))
                {
                    var demoUser = new User
                    {
                        Email = email,
                        Name = username,
                        CreatedAt = DateTime.UtcNow,
                        LastLoginAt = DateTime.UtcNow,
                        IsOwner = false,
                        IsSubscribed = false,
                        Tier = "free",
                        FreeChatsRemaining = 50
                    };
                    LoggedInUser = demoUser;
                    UpdateStatus("Demo registration successful!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    return;
                }

                // Try backend registration
                var user = await PerformRegister(username, email, phone, recoveryEmail, password);

                if (user != null)
                {
                    LoggedInUser = user;
                    UpdateStatus("Registration successful!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    UpdateStatus("Registration failed");
                    _submitBtn.Enabled = true;
                    _submitBtn.Text = "Register";
                }
            }
            catch (Exception ex)
            {
                UpdateStatus($"Connection Error: Backend unavailable. Use test@test.local as email");
                _submitBtn.Enabled = true;
                _submitBtn.Text = "Register";
            }
        }

        private async Task<User?> PerformLogin(string email, string password)
        {
            using (var client = new HttpClient())
            {
                var requestBody = new { email, password };
                var content = new StringContent(
                    JsonConvert.SerializeObject(requestBody),
                    Encoding.UTF8,
                    "application/json"
                );

                try
                {
                    var response = await client.PostAsync($"{BackendUrl}/api/auth/login", content);

                    if (response.IsSuccessStatusCode)
                    {
                        var jsonResponse = await response.Content.ReadAsStringAsync();
                        var data = JsonConvert.DeserializeObject<dynamic>(jsonResponse);

                        if (data?.success == true && data?.user != null)
                        {
                            dynamic? userObj = data?.user;
                            if (userObj == null)
                            {
                                throw new Exception("User data is missing from response");
                            }

                            int freeChatsRemaining = 10;
                            string? freeChatsStr = userObj.freeChatsRemaining?.ToString();
                            if (!string.IsNullOrEmpty(freeChatsStr) && int.TryParse(freeChatsStr, out int count))
                            {
                                freeChatsRemaining = count;
                            }

                            string userEmail = userObj.email?.ToString() ?? "";
                            string username = userObj.username?.ToString() ?? userObj.name?.ToString() ?? "User";
                            string? profilePicture = userObj.profilePicture?.ToString();
                            string tier = userObj.tier?.ToString() ?? "free";

                            var user = new User
                            {
                                Email = userEmail,
                                Name = username,
                                ProfilePicture = profilePicture,
                                CreatedAt = DateTime.UtcNow,
                                LastLoginAt = DateTime.UtcNow,
                                IsOwner = (userObj.isOwner ?? false) == true,
                                IsSubscribed = (userObj.isSubscribed ?? false) == true,
                                Tier = tier,
                                FreeChatsRemaining = freeChatsRemaining
                            };
                            return user;
                        }
                        else
                        {
                            throw new Exception("Invalid response from backend");
                        }
                    }
                    else
                    {
                        var errorResponse = await response.Content.ReadAsStringAsync();
                        throw new Exception($"Authentication failed: {errorResponse}");
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error during login: {ex.Message}", ex);
                }
            }
        }

        private async Task<User?> PerformRegister(string username, string email, string phone, string recoveryEmail, string password)
        {
            using (var client = new HttpClient())
            {
                var requestBody = new
                {
                    username,
                    email,
                    phoneNumber = phone,
                    recoveryEmail,
                    password
                };
                var content = new StringContent(
                    JsonConvert.SerializeObject(requestBody),
                    Encoding.UTF8,
                    "application/json"
                );

                try
                {
                    var response = await client.PostAsync($"{BackendUrl}/api/auth/register", content);

                    if (response.IsSuccessStatusCode)
                    {
                        var jsonResponse = await response.Content.ReadAsStringAsync();
                        var data = JsonConvert.DeserializeObject<dynamic>(jsonResponse);

                        if (data?.success == true && data?.user != null)
                        {
                            dynamic? userObj = data?.user;
                            if (userObj == null)
                            {
                                throw new Exception("User data is missing from response");
                            }

                            int freeChatsRemaining = 10;
                            string? freeChatsStr = userObj.freeChatsRemaining?.ToString();
                            if (!string.IsNullOrEmpty(freeChatsStr) && int.TryParse(freeChatsStr, out int count))
                            {
                                freeChatsRemaining = count;
                            }

                            string userEmail = userObj.email?.ToString() ?? "";
                            string userUsername = userObj.username?.ToString() ?? username ?? "User";
                            string? profilePicture = userObj.profilePicture?.ToString();
                            string tier = userObj.tier?.ToString() ?? "free";

                            var user = new User
                            {
                                Email = userEmail,
                                Name = userUsername,
                                ProfilePicture = profilePicture,
                                CreatedAt = DateTime.UtcNow,
                                LastLoginAt = DateTime.UtcNow,
                                IsOwner = (userObj.isOwner ?? false) == true,
                                IsSubscribed = (userObj.isSubscribed ?? false) == true,
                                Tier = tier,
                                FreeChatsRemaining = freeChatsRemaining
                            };
                            return user;
                        }
                        else
                        {
                            throw new Exception("Invalid response from backend");
                        }
                    }
                    else
                    {
                        var errorResponse = await response.Content.ReadAsStringAsync();
                        throw new Exception($"Registration failed: {errorResponse}");
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error during registration: {ex.Message}", ex);
                }
            }
        }


        private void UpdateStatus(string message)
        {
            if (_statusLabel != null && _statusLabel.InvokeRequired)
            {
                _statusLabel.Invoke(new Action(() => _statusLabel.Text = message));
            }
            else if (_statusLabel != null)
            {
                _statusLabel.Text = message;
            }
        }

        private Image? LoadImage(string relativePath)
        {
            try
            {
                var fileName = Path.GetFileName(relativePath);
                var searchPath = AppDomain.CurrentDomain.BaseDirectory;

                // Try Icon.png first
                var pngPath = Path.Combine(searchPath, "Icon.png");
                if (File.Exists(pngPath))
                {
                    return Image.FromFile(pngPath);
                }

                // Fall back to searching
                var filePath = Directory.GetFiles(searchPath, fileName, SearchOption.AllDirectories).FirstOrDefault();
                if (filePath != null && File.Exists(filePath))
                {
                    return Image.FromFile(filePath);
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        private Icon? GetIconFromFile()
        {
            try
            {
                var searchPath = AppDomain.CurrentDomain.BaseDirectory;
                
                // Try Icon.png first (convert to Icon)
                var pngPath = Path.Combine(searchPath, "Icon.png");
                if (File.Exists(pngPath))
                {
                    using var img = Image.FromFile(pngPath);
                    var hicon = ((Bitmap)img).GetHicon();
                    return Icon.FromHandle(hicon);
                }
                
                var iconPath = Path.Combine(searchPath, "Icon.ico");
                if (File.Exists(iconPath))
                {
                    return new Icon(iconPath);
                }

                return SystemIcons.Application;
            }
            catch
            {
                return SystemIcons.Application;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
            }

            base.Dispose(disposing);
        }
    }

}
