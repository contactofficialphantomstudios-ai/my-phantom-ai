using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyPhantomAI
{
    public partial class MainForm : Form
    {
        // UI Components
        private Panel _headerPanel = null!;
        private Panel _sidebarPanel = null!;
        private Panel _chatPanel = null!;
        private Panel _inputPanel = null!;
        private FlowLayoutPanel _feedPanel = null!;
        private TextBox _messageInput = null!;
        private Button _sendButton = null!;
        private Button _attachButton = null!;
        private Panel _filePreviewBar = null!;
        private Panel _memoriesList = null!;
        private Panel _insightsList = null!;
        private Label _statLevel = null!;
        private Label _statMessages = null!;
        private Label _statTopics = null!;
        private Label _memCountBadge = null!;
        private Panel _welcomePanel = null!;
        private Panel _notification = null!;
        private Panel _privacyModal = null!;

        // State
        private User _user;
        private List<ChatMessage> _conversationHistory = new();
        private Stats _stats = new();
        private List<AttachedFile> _selectedFiles = new();
        private bool _isProcessing;

        // Colors (exactly matching the HTML design)
        private static readonly Color BgColor = Color.FromArgb(5, 10, 20);           // --bg
        private static readonly Color Bg2Color = Color.FromArgb(10, 18, 32);        // --bg2
        private static readonly Color SurfaceColor = Color.FromArgb(17, 29, 48);    // --surface
        private static readonly Color Surface2Color = Color.FromArgb(22, 34, 56);   // --surface2
        private static readonly Color AccentColor = Color.FromArgb(0, 212, 255);    // --accent (cyan)
        private static readonly Color Accent2Color = Color.FromArgb(123, 94, 167);  // --accent2 (purple)
        private static readonly Color Accent3Color = Color.FromArgb(224, 64, 251);  // --accent3 (magenta)
        private static readonly Color TextColor = Color.FromArgb(232, 244, 255);    // --text
        private static readonly Color Text2Color = Color.FromArgb(138, 168, 200);   // --text2
        private static readonly Color Text3Color = Color.FromArgb(74, 106, 138);    // --text3
        private static readonly Color BorderColor = Color.FromArgb(25, 45, 80);     // --border
        private static readonly Color Border2Color = Color.FromArgb(40, 70, 110);   // --border2
        private static readonly Color UserBubbleColor = Color.FromArgb(22, 34, 56); // User bubble
        private static readonly Color AIBubbleColor = Color.FromArgb(13, 24, 34);   // AI bubble

        public MainForm(User user)
        {
            _user = user;
            InitializeComponent();
            LoadData();
            UpdateUserDisplay();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form - Windowed with polished styling
            this.Text = "PhantomAI — Self-Learning Assistant";
            this.WindowState = FormWindowState.Normal;
            this.Size = new Size(1400, 900);
            this.MinimumSize = new Size(1200, 800);
            this.BackColor = BgColor;
            this.ForeColor = TextColor;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.Icon = GetIconFromFile();
            this.DoubleBuffered = true; // Reduce flicker

            // Header - sleek and refined
            CreateHeader();

            // Main body with proper proportions
            var bodyPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = BgColor,
                Padding = new Padding(0, 60, 0, 0) // Space for header
            };

            // Sidebar - perfect width for text display
            CreateSidebar(bodyPanel);

            // Chat area - main content
            CreateChatArea(bodyPanel);

            // Input bar - clean and accessible
            CreateInputBar(bodyPanel);

            this.Controls.Add(bodyPanel);

            // Notification - top-right corner
            CreateNotification();

            // Privacy Modal
            CreatePrivacyModal();

            // Welcome panel
            CreateWelcomePanel();

            this.ResumeLayout(false);
        }

        private void UpdateUserDisplay()
        {
            // Update header to show user info and chat remaining
            if (_memCountBadge != null)
            {
                var chatInfo = _user.IsSubscribed || _user.IsOwner
                    ? "∞ chats"
                    : $"{_user.FreeChatsRemaining} chats left";
                _memCountBadge.Text = $"{AIHelper.Memories.Count} memories | {chatInfo}";
            }
        }

        private void CreateHeader()
        {
            _headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(8, 16, 28), // Slightly darker than bg
                Padding = new Padding(20, 12, 20, 12)
            };

            // Logo panel
            var logoPanel = new Panel
            {
                Location = new Point(20, 12),
                Size = new Size(200, 36),
                BackColor = Color.Transparent
            };

            var logoIcon = new PictureBox
            {
                Location = new Point(0, 0),
                Size = new Size(36, 36),
                BackColor = Color.Transparent,
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.None
            };

            try
            {
                var logoImage = LoadImage("Icon.jpg");
                if (logoImage != null)
                {
                    logoIcon.Image = logoImage;
                }
                else
                {
                    // Fallback gradient
                    logoIcon.Paint += (s, e) =>
                    {
                        using var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                            new Point(0, 0), new Point(36, 36),
                            AccentColor, Accent2Color);
                        e.Graphics.FillEllipse(brush, 0, 0, 36, 36);
                    };
                }
            }
            catch
            {
                logoIcon.Paint += (s, e) =>
                {
                    using var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                        new Point(0, 0), new Point(36, 36),
                        AccentColor, Accent2Color);
                    e.Graphics.FillEllipse(brush, 0, 0, 36, 36);
                };
            }

            var logoText = new Label
            {
                Location = new Point(42, 5),
                AutoSize = true,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = TextColor,
                BackColor = Color.Transparent,
                Text = "Phantom"
            };

            var logoAccent = new Label
            {
                Location = new Point(154, 5),
                AutoSize = true,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = AccentColor,
                BackColor = Color.Transparent,
                Text = "AI"
            };

            logoPanel.Controls.AddRange(new Control[] { logoIcon, logoText, logoAccent });

            // Right side - Learning badge and memory count
            var rightPanel = new Panel
            {
                Location = new Point(this.Width - 340, 10),
                Size = new Size(320, 40),
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            // Learning badge with refined styling
            var learningBadge = new Panel
            {
                Location = new Point(0, 4),
                Size = new Size(150, 32),
                BackColor = SurfaceColor,
                BorderStyle = BorderStyle.FixedSingle
            };

            learningBadge.Paint += (s, e) =>
            {
                e.Graphics.Clear(SurfaceColor);
                using var pen = new Pen(Border2Color, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, learningBadge.Width - 1, learningBadge.Height - 1);
            };

            var learningDot = new Panel
            {
                Location = new Point(10, 12),
                Size = new Size(8, 8),
                BackColor = AccentColor
            };
            learningDot.Paint += (s, e) =>
            {
                using var brush = new SolidBrush(AccentColor);
                e.Graphics.FillEllipse(brush, 0, 0, 8, 8);
            };

            var learningLabel = new Label
            {
                Location = new Point(24, 6),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                ForeColor = AccentColor,
                BackColor = Color.Transparent,
                Text = "Learning Active"
            };

            learningBadge.Controls.AddRange(new Control[] { learningDot, learningLabel });

            _memCountBadge = new Label
            {
                Location = new Point(160, 10),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Regular),
                ForeColor = Color.FromArgb(176, 136, 212),
                BackColor = Color.Transparent,
                Text = "0 memories"
            };

            rightPanel.Controls.AddRange(new Control[] { learningBadge, _memCountBadge });

            _headerPanel.Controls.AddRange(new Control[] { logoPanel, rightPanel });
        }

        private void CreateSidebar(Control parent)
        {
            _sidebarPanel = new Panel
            {
                Dock = DockStyle.Left,
                Width = 280,
                BackColor = Bg2Color, // Match HTML --bg2
                Padding = new Padding(12, 16, 12, 12)
            };

            // Main scrollable container for sidebar content
            var scrollPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                AutoScroll = true
            };

            // Stats section with refined styling
            var statsSection = CreateSidebarSection("Intelligence Stats");
            statsSection.AutoSize = true;
            statsSection.MaximumSize = new Size(256, 0);

            var statsContainer = new Panel
            {
                Dock = DockStyle.Top,
                BackColor = Color.Transparent,
                AutoSize = true,
                Padding = new Padding(0, 8, 0, 12)
            };

            _statLevel = CreateStatValue("1");
            _statMessages = CreateStatValue("0");
            _statTopics = CreateStatValue("0");

            var stat1 = CreateStatRow("Level", _statLevel);
            var stat2 = CreateStatRow("Messages", _statMessages);
            var stat3 = CreateStatRow("Topics", _statTopics);

            stat1.Margin = new Padding(0, 0, 0, 0);
            stat2.Margin = new Padding(0, 0, 0, 0);
            stat3.Margin = new Padding(0, 0, 0, 0);

            statsContainer.Controls.Add(stat1);
            stat1.Dock = DockStyle.Top;
            statsContainer.Controls.Add(stat2);
            stat2.Dock = DockStyle.Top;
            statsContainer.Controls.Add(stat3);
            stat3.Dock = DockStyle.Top;

            statsSection.Controls.Add(statsContainer);
            scrollPanel.Controls.Add(statsSection);

            // Memories section
            var memoriesSection = CreateSidebarSection("Memory Bank");
            memoriesSection.Dock = DockStyle.Top;
            memoriesSection.Height = 200;
            memoriesSection.AutoSize = false;

            _memoriesList = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                AutoScroll = true,
                Padding = new Padding(0, 8, 0, 0)
            };
            _memoriesList.Controls.Add(CreateEmptyState("Memories appear\nas AI learns about you."));
            memoriesSection.Controls.Add(_memoriesList);
            scrollPanel.Controls.Add(memoriesSection);

            // Insights section with bottom alignment
            var insightsSection = CreateSidebarSection("AI Insights");
            insightsSection.Dock = DockStyle.Bottom;
            insightsSection.Height = 150;
            insightsSection.AutoSize = false;

            _insightsList = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                AutoScroll = true,
                Padding = new Padding(0, 8, 0, 0)
            };
            _insightsList.Controls.Add(CreateEmptyState("Insights appear\nas AI learns your preferences."));
            insightsSection.Controls.Add(_insightsList);

            _sidebarPanel.Controls.Add(insightsSection);
            _sidebarPanel.Controls.Add(scrollPanel);

            parent.Controls.Add(_sidebarPanel);
        }

        private Panel CreateStatRow(string label, Label valueLabel)
        {
            var row = new Panel
            {
                Height = 28,
                BackColor = Color.Transparent,
                Padding = new Padding(4, 4, 4, 4)
            };

            var labelCtrl = new Label
            {
                Text = label,
                AutoSize = true,
                ForeColor = Text2Color,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 10),
                Location = new Point(4, 6)
            };

            valueLabel.Location = new Point(120, 6);
            valueLabel.ForeColor = AccentColor;
            valueLabel.Font = new Font("Consolas", 11, FontStyle.Bold);
            valueLabel.AutoSize = true;

            row.Controls.Add(labelCtrl);
            row.Controls.Add(valueLabel);

            return row;
        }

        private Panel CreateSidebarSection(string title)
        {
            var section = new Panel
            {
                Width = 256,
                BackColor = SurfaceColor,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 0, 12),
                Padding = new Padding(0)
            };

            section.Paint += (s, e) =>
            {
                e.Graphics.Clear(SurfaceColor);
                using var pen = new Pen(Border2Color, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, section.Width - 1, section.Height - 1);
            };

            var titleBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 32,
                BackColor = Color.Transparent,
                Padding = new Padding(8, 6, 8, 6)
            };

            var titleDot = new Panel
            {
                Location = new Point(8, 11),
                Size = new Size(4, 4),
                BackColor = AccentColor
            };
            titleDot.Paint += (s, e) =>
            {
                using var brush = new SolidBrush(AccentColor);
                e.Graphics.FillEllipse(brush, 0, 0, 4, 4);
            };

            var titleLabel = new Label
            {
                Location = new Point(16, 6),
                AutoSize = true,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = Text3Color,
                BackColor = Color.Transparent,
                Text = title.ToUpper()
            };

            titleBar.Controls.AddRange(new Control[] { titleDot, titleLabel });
            section.Controls.Add(titleBar);

            return section;
        }

        private void CreateChatArea(Control parent)
        {
            _chatPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = BgColor,
                Padding = new Padding(0)
            };

            _feedPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = BgColor,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(20, 20, 20, 20)
            };

            _chatPanel.Controls.Add(_feedPanel);
            parent.Controls.Add(_chatPanel);
        }

        private void CreateInputBar(Control parent)
        {
            _inputPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 110,
                BackColor = Color.FromArgb(8, 16, 28), // Darker background
                Padding = new Padding(20, 12, 20, 16)
            };

            // File preview bar
            _filePreviewBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.Transparent,
                Visible = false,
                Margin = new Padding(0, 0, 0, 8)
            };

            // Input row with proper layout
            var inputRow = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Height = 50
            };

            // Attach button - icon-only style
            _attachButton = new Button
            {
                Location = new Point(0, 0),
                Size = new Size(44, 44),
                BackColor = SurfaceColor,
                ForeColor = Text2Color,
                FlatStyle = FlatStyle.Flat,
                Text = "📎",
                Font = new Font("Segoe UI", 14),
                Cursor = Cursors.Hand
            };
            _attachButton.FlatAppearance.BorderColor = Border2Color;
            _attachButton.FlatAppearance.BorderSize = 1;
            _attachButton.Click += AttachButton_Click;
            _attachButton.MouseEnter += (s, e) => _attachButton.BackColor = Surface2Color;
            _attachButton.MouseLeave += (s, e) => _attachButton.BackColor = SurfaceColor;

            // Message input - multiline with proper sizing
            _messageInput = new TextBox
            {
                Location = new Point(52, 0),
                Size = new Size(inputRow.Width - 124, 44),
                BackColor = SurfaceColor,
                ForeColor = TextColor,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 11),
                Multiline = true,
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
                MaxLength = 4000,
                AcceptsTab = false,
                WordWrap = true
            };
            _messageInput.KeyDown += MessageInput_KeyDown;
            _messageInput.ForeColor = TextColor;

            // Send button - accent color
            _sendButton = new Button
            {
                Location = new Point(inputRow.Width - 60, 0),
                Size = new Size(60, 44),
                BackColor = AccentColor,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Text = "Send",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Anchor = AnchorStyles.Right | AnchorStyles.Top,
                Cursor = Cursors.Hand
            };
            _sendButton.FlatAppearance.BorderColor = AccentColor;
            _sendButton.FlatAppearance.BorderSize = 0;
            _sendButton.Click += SendButton_Click;
            _sendButton.MouseEnter += (s, e) => _sendButton.BackColor = Color.FromArgb(0, 200, 240);
            _sendButton.MouseLeave += (s, e) => _sendButton.BackColor = AccentColor;

            inputRow.Controls.Add(_attachButton);
            inputRow.Controls.Add(_messageInput);
            inputRow.Controls.Add(_sendButton);

            _inputPanel.Controls.Add(inputRow);
            _inputPanel.Controls.Add(_filePreviewBar);

            parent.Controls.Add(_inputPanel);
        }

        private void CreateWelcomePanel()
        {
            _welcomePanel = new Panel
            {
                BackColor = Color.Transparent,
                Padding = new Padding(40),
                Dock = DockStyle.Fill
            };

            var welcomeContent = new Panel
            {
                Location = new Point(150, 80),
                Size = new Size(500, 400),
                BackColor = Color.Transparent,
                Anchor = AnchorStyles.None
            };

            // Logo circle with gradient
            var logoCircle = new Panel
            {
                Location = new Point(200, 30),
                Size = new Size(100, 100),
                BackColor = Color.Transparent
            };
            logoCircle.Paint += (s, e) =>
            {
                using var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new Point(0, 0), new Point(100, 100),
                    AccentColor, Accent2Color);
                e.Graphics.FillEllipse(brush, 0, 0, 100, 100);
                using var pen = new Pen(Border2Color, 2);
                e.Graphics.DrawEllipse(pen, 0, 0, 99, 99);
                using var font = new Font("Segoe UI", 40, FontStyle.Bold);
                e.Graphics.DrawString("👻", font, new SolidBrush(TextColor), 18, 18);
            };

            var title = new Label
            {
                Location = new Point(0, 150),
                Size = new Size(500, 50),
                BackColor = Color.Transparent,
                ForeColor = TextColor,
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                Text = "Welcome to PhantomAI",
                TextAlign = ContentAlignment.MiddleCenter
            };

            var description = new Label
            {
                Location = new Point(20, 210),
                Size = new Size(460, 80),
                BackColor = Color.Transparent,
                ForeColor = Text2Color,
                Font = new Font("Segoe UI", 12),
                Text = "A self-learning AI assistant that remembers everything about you. The more you talk, the smarter it gets.",
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Suggestion chips with proper styling
            var chipsPanel = new FlowLayoutPanel
            {
                Location = new Point(20, 310),
                Size = new Size(460, 70),
                BackColor = Color.Transparent,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoScroll = false
            };

            var suggestions = new[] { "Tell me about yourself", "How does your learning work?", "Help me plan my day" };
            foreach (var suggestion in suggestions)
            {
                var chip = new Button
                {
                    AutoSize = false,
                    Width = 140,
                    Height = 32,
                    BackColor = SurfaceColor,
                    ForeColor = Text2Color,
                    FlatStyle = FlatStyle.Flat,
                    Text = suggestion,
                    Font = new Font("Segoe UI", 9),
                    Margin = new Padding(4),
                    Cursor = Cursors.Hand
                };
                chip.FlatAppearance.BorderColor = Border2Color;
                chip.FlatAppearance.BorderSize = 1;
                chip.Click += (s, e) => SendSuggestion(suggestion);
                chip.MouseEnter += (s, e) => chip.BackColor = Surface2Color;
                chip.MouseLeave += (s, e) => chip.BackColor = SurfaceColor;
                chipsPanel.Controls.Add(chip);
            }

            welcomeContent.Controls.AddRange(new Control[] { logoCircle, title, description, chipsPanel });
            _welcomePanel.Controls.Add(welcomeContent);
            _feedPanel.Controls.Add(_welcomePanel);
        }

        private void CreateNotification()
        {
            _notification = new Panel
            {
                Location = new Point(this.Width - 340, 90),
                Size = new Size(320, 50),
                BackColor = SurfaceColor,
                BorderStyle = BorderStyle.FixedSingle,
                Visible = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Padding = new Padding(12, 8, 12, 8)
            };

            _notification.Paint += (s, e) =>
            {
                e.Graphics.Clear(SurfaceColor);
                using var pen = new Pen(Border2Color, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, _notification.Width - 1, _notification.Height - 1);
            };

            var notifLabel = new Label
            {
                Location = new Point(12, 12),
                AutoSize = true,
                ForeColor = TextColor,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 11),
                MaximumSize = new Size(290, 30)
            };
            _notification.Tag = notifLabel;
            _notification.Controls.Add(notifLabel);

            this.Controls.Add(_notification);
        }

        private void CreatePrivacyModal()
        {
            _privacyModal = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(0, 0, 0, 220), // Darker overlay
                Visible = false,
                Padding = new Padding(80, 40, 80, 40)
            };

            var modalBox = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Bg2Color,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(24)
            };

            modalBox.Paint += (s, e) =>
            {
                e.Graphics.Clear(Bg2Color);
                using var pen = new Pen(Border2Color, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, modalBox.Width - 1, modalBox.Height - 1);
            };

            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 0, 0, 12)
            };

            var modalTitle = new Label
            {
                Location = new Point(0, 10),
                AutoSize = true,
                ForeColor = AccentColor,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Text = "Privacy Policy"
            };

            var closeBtn = new Button
            {
                Location = new Point(modalBox.Width - 48, 8),
                Size = new Size(32, 32),
                BackColor = SurfaceColor,
                ForeColor = Text2Color,
                FlatStyle = FlatStyle.Flat,
                Text = "✕",
                Font = new Font("Segoe UI", 14),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            closeBtn.FlatAppearance.BorderColor = Border2Color;
            closeBtn.FlatAppearance.BorderSize = 1;
            closeBtn.Click += (s, e) => _privacyModal.Visible = false;
            closeBtn.MouseEnter += (s, e) => closeBtn.BackColor = Surface2Color;
            closeBtn.MouseLeave += (s, e) => closeBtn.BackColor = SurfaceColor;

            header.Controls.AddRange(new Control[] { modalTitle, closeBtn });

            var body = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                AutoScroll = true,
                Padding = new Padding(0, 8, 0, 0)
            };

            var privacyText = new Label
            {
                Dock = DockStyle.Top,
                AutoSize = false,
                Height = 500,
                BackColor = Color.Transparent,
                ForeColor = Text2Color,
                Font = new Font("Segoe UI", 11),
                Text = @"PRIVACY POLICY

Last updated May 14, 2026 · Phantom Studios

This Privacy Notice for Phantom Studios describes how we collect, use, and protect your information.

1. INFORMATION WE COLLECT
We collect information you provide directly to us, such as when you create an account or use our services. This includes:
• Account information (email, username, preferences)
• Conversation history and memories
• File attachments and media uploads

2. HOW WE USE YOUR INFORMATION
We use the information we collect to:
• Provide, maintain, and improve our services
• Personalize your experience
• Enable our AI to learn and adapt to your preferences
• Send you service updates and support communications

3. DATA SECURITY
We implement appropriate technical and organizational measures to protect your personal information, including encryption and secure storage.

4. YOUR RIGHTS
You have the right to:
• Access your personal information
• Correct or update your data
• Delete your account and associated data
• Request a copy of your information

For complete privacy details, please visit our website.",
                TextAlign = ContentAlignment.TopLeft
            };

            body.Controls.Add(privacyText);
            modalBox.Controls.AddRange(new Control[] { header, body });
            _privacyModal.Controls.Add(modalBox);

            this.Controls.Add(_privacyModal);
        }

        private void LoadData()
        {
            _conversationHistory = DataManager.LoadHistory();
            _stats = DataManager.LoadStats();

            if (AIHelper.Memories.Count == 0)
            {
                AIHelper._memories = DataManager.LoadMemories();
            }

            UpdateStats();
            RenderMemories();
            UpdateInsights();
        }

        private void UpdateStats()
        {
            _stats.Level = Math.Max(1, 1 + _stats.Messages / 10);
            _statLevel.Text = _stats.Level.ToString();
            _statMessages.Text = _stats.Messages.ToString();
            _statTopics.Text = AIHelper.Memories.Select(m => m.Tag).Distinct().Count().ToString();
            _memCountBadge.Text = $"{AIHelper.Memories.Count} memories";
        }

        private void RenderMemories()
        {
            _memoriesList.Controls.Clear();

            if (AIHelper.Memories.Count == 0)
            {
                _memoriesList.Controls.Add(CreateEmptyState("Memories appear as AI learns about you."));
                return;
            }

            var memories = AIHelper.Memories.AsEnumerable().Reverse().ToList();
            for (int i = 0; i < memories.Count; i++)
            {
                var memory = memories[i];
                var realIndex = AIHelper.Memories.Count - 1 - i;
                var card = CreateMemoryCard(memory, realIndex);
                _memoriesList.Controls.Add(card);
            }
        }

        private Control CreateMemoryCard(Memory memory, int index)
        {
            var card = new Panel
            {
                Size = new Size(240, 68),
                BackColor = Bg2Color,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 0, 8),
                Padding = new Padding(8)
            };

            card.Paint += (s, e) =>
            {
                e.Graphics.Clear(Bg2Color);
                using var pen = new Pen(Border2Color, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };

            var tag = new Label
            {
                Location = new Point(8, 6),
                AutoSize = true,
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = AccentColor,
                BackColor = Color.Transparent,
                Text = memory.Tag.ToUpper()
            };

            var text = new Label
            {
                Location = new Point(8, 22),
                Size = new Size(200, 40),
                Font = new Font("Segoe UI", 9),
                ForeColor = TextColor,
                BackColor = Color.Transparent,
                Text = memory.Text.Length > 35 ? memory.Text.Substring(0, 35) + "..." : memory.Text,
                AutoSize = true
            };

            var deleteBtn = new Button
            {
                Location = new Point(216, 6),
                Size = new Size(20, 20),
                BackColor = Color.Transparent,
                ForeColor = Text3Color,
                FlatStyle = FlatStyle.Flat,
                Text = "✕",
                Font = new Font("Segoe UI", 9),
                Cursor = Cursors.Hand
            };
            deleteBtn.FlatAppearance.BorderColor = Color.Transparent;
            deleteBtn.FlatAppearance.BorderSize = 0;
            deleteBtn.MouseEnter += (s, e) => deleteBtn.ForeColor = Color.FromArgb(255, 107, 107);
            deleteBtn.MouseLeave += (s, e) => deleteBtn.ForeColor = Text3Color;
            deleteBtn.Click += (s, e) =>
            {
                AIHelper.DeleteMemory(index);
                RenderMemories();
                UpdateInsights();
                UpdateStats();
            };

            card.Controls.AddRange(new Control[] { tag, text, deleteBtn });
            return card;
        }

        private void UpdateInsights()
        {
            _insightsList.Controls.Clear();

            if (AIHelper.Memories.Count == 0)
            {
                _insightsList.Controls.Add(CreateEmptyState("Insights appear\nas AI learns your preferences."));
                return;
            }

            var insights = AIEngine.GenerateInsights(AIHelper.Memories, _stats);
            foreach (var insight in insights)
            {
                var insightCard = new Panel
                {
                    Size = new Size(240, 40),
                    BackColor = Color.FromArgb(20, 15, 30),
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(0, 0, 0, 8),
                    Padding = new Padding(8)
                };

                insightCard.Paint += (s, e) =>
                {
                    e.Graphics.Clear(Color.FromArgb(20, 15, 30));
                    using var pen = new Pen(Border2Color, 1);
                    e.Graphics.DrawRectangle(pen, 0, 0, insightCard.Width - 1, insightCard.Height - 1);
                };

                var label = new Label
                {
                    Location = new Point(8, 6),
                    Size = new Size(220, 28),
                    Font = new Font("Segoe UI", 9),
                    ForeColor = Color.FromArgb(196, 160, 232),
                    BackColor = Color.Transparent,
                    Text = insight,
                    AutoSize = true
                };

                insightCard.Controls.Add(label);
                _insightsList.Controls.Add(insightCard);
            }
        }

        private Label CreateStatValue(string value)
        {
            return new Label
            {
                AutoSize = true,
                Font = new Font("Consolas", 11, FontStyle.Bold),
                ForeColor = AccentColor,
                BackColor = Color.Transparent,
                Text = value
            };
        }

        private Control CreateEmptyState(string text)
        {
            return new Label
            {
                Dock = DockStyle.Top,
                AutoSize = false,
                Height = 50,
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Text3Color,
                BackColor = Color.Transparent,
                Text = text,
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(4)
            };
        }

        private void ShowNotification(string message)
        {
            if (_notification.Tag is Label label)
            {
                label.Text = message;
            }
            _notification.Visible = true;
            _notification.BringToFront();

            Task.Delay(3000).ContinueWith(_ =>
            {
                if (IsDisposed) return;
                Invoke(() => _notification.Visible = false);
            });
        }

        private async void SendMessage()
        {
            var message = _messageInput.Text.Trim();
            if (string.IsNullOrEmpty(message) || _isProcessing) return;

            // Check chat limit for free users
            if (!_user.IsSubscribed && !_user.IsOwner && _user.FreeChatsRemaining <= 0)
            {
                ShowPaywallMessage();
                return;
            }

            _isProcessing = true;
            _messageInput.Text = string.Empty;

            // Add user message
            AddMessage("user", message);
            _stats.Messages++;
            _user.ChatCount++;

            // Decrement free chats for non-premium users
            if (!_user.IsSubscribed && !_user.IsOwner && _user.FreeChatsRemaining > 0)
            {
                _user.FreeChatsRemaining--;
            }

            DataManager.SaveUser(_user);
            UpdateStats();
            UpdateUserDisplay();

            // Show typing indicator
            var typingPanel = ShowTypingIndicator();

            // Generate response
            var response = await AIEngine.GenerateResponseAsync(message, _conversationHistory);

            // Remove typing indicator
            _feedPanel.Controls.Remove(typingPanel);
            typingPanel.Dispose();

            // Add AI response
            AddMessage("ai", response);
            _isProcessing = false;

            // Check if user just hit the limit
            if (!_user.IsSubscribed && !_user.IsOwner && _user.FreeChatsRemaining == 0)
            {
                ShowPaywallMessage();
            }
        }

        private void ShowPaywallMessage()
        {
            ShowNotification("⚠️ Free chat limit reached! Subscribe for unlimited access.");

            // Show subscription form
            using var subForm = new SubscriptionForm(_user);
            if (subForm.ShowDialog() == DialogResult.OK && subForm.IsSubscribed)
            {
                ShowNotification("✓ Thank you for subscribing! Unlimited chats enabled.");
                UpdateUserDisplay();
            }
        }

        private void SendSuggestion(string suggestion)
        {
            _messageInput.Text = suggestion;
            SendMessage();
        }

        private void AddMessage(string type, string content)
        {
            // Hide welcome on first message
            if (_conversationHistory.Count == 0 && _welcomePanel != null && _feedPanel.Controls.Contains(_welcomePanel))
            {
                _welcomePanel.Visible = false;
            }

            var wrap = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = type == "user" ? FlowDirection.RightToLeft : FlowDirection.LeftToRight,
                Margin = new Padding(0, 0, 0, 12),
                MaximumSize = new Size(_feedPanel.Width - 80, 0),
                WrapContents = false
            };

            // Avatar - 32x32
            var avatar = new Panel
            {
                Size = new Size(36, 36),
                BackColor = Color.Transparent,
                Margin = new Padding(4),
                BorderStyle = BorderStyle.None
            };

            if (type == "ai")
            {
                // AI avatar from Icon.jpg
                try
                {
                    var aiImage = LoadImage("Icon.jpg");
                    if (aiImage != null)
                    {
                        var aiPictureBox = new PictureBox
                        {
                            Image = aiImage,
                            Dock = DockStyle.Fill,
                            SizeMode = PictureBoxSizeMode.Zoom,
                            BackColor = Color.Transparent,
                            BorderStyle = BorderStyle.None
                        };
                        avatar.Controls.Add(aiPictureBox);
                    }
                    else
                    {
                        throw new Exception("Image not found");
                    }
                }
                catch
                {
                    // Fallback gradient
                    avatar.Paint += (s, e) =>
                    {
                        using var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                            new Point(0, 0), new Point(36, 36),
                            Accent2Color, Accent3Color);
                        e.Graphics.FillEllipse(brush, 0, 0, 36, 36);
                        using var pen = new Pen(Border2Color, 1);
                        e.Graphics.DrawEllipse(pen, 0, 0, 35, 35);
                    };
                }
            }
            else
            {
                // User avatar
                avatar.Paint += (s, e) =>
                {
                    using var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                        new Point(0, 0), new Point(36, 36),
                        AccentColor, Color.FromArgb(0, 180, 220));
                    e.Graphics.FillEllipse(brush, 0, 0, 36, 36);
                    using var pen = new Pen(Border2Color, 1);
                    e.Graphics.DrawEllipse(pen, 0, 0, 35, 35);
                    using var font = new Font("Segoe UI", 9, FontStyle.Bold);
                    e.Graphics.DrawString("U", font, new SolidBrush(TextColor), 9, 7);
                };
            }

            // Message bubble with refined styling
            var bubble = new Panel
            {
                AutoSize = true,
                BackColor = type == "user" ? UserBubbleColor : AIBubbleColor,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(12, 10, 12, 10),
                MaximumSize = new Size(450, 0),
                Margin = new Padding(4)
            };

            bubble.Paint += (s, e) =>
            {
                var bgColor = type == "user" ? UserBubbleColor : AIBubbleColor;
                e.Graphics.Clear(bgColor);
                using var pen = new Pen(Border2Color, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, bubble.Width - 1, bubble.Height - 1);
            };

            var contentLabel = new Label
            {
                AutoSize = true,
                ForeColor = TextColor,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 11),
                Text = content,
                MaximumSize = new Size(420, 0)
            };
            bubble.Controls.Add(contentLabel);

            wrap.Controls.Add(bubble);
            wrap.Controls.Add(avatar);
            _feedPanel.Controls.Add(wrap);
            _feedPanel.ScrollControlIntoView(wrap);

            _conversationHistory.Add(new ChatMessage
            {
                Type = type,
                Content = content,
                Timestamp = DateTime.Now
            });
            DataManager.SaveHistory(_conversationHistory);
        }

        private Panel ShowTypingIndicator()
        {
            var wrap = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                Margin = new Padding(0, 0, 0, 12),
                Name = "typingIndicator",
                WrapContents = false
            };

            var avatar = new Panel
            {
                Size = new Size(36, 36),
                BackColor = Color.Transparent,
                Margin = new Padding(4),
                BorderStyle = BorderStyle.None
            };
            avatar.Paint += (s, e) =>
            {
                using var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new Point(0, 0), new Point(36, 36),
                    Accent2Color, Accent3Color);
                e.Graphics.FillEllipse(brush, 0, 0, 36, 36);
                using var pen = new Pen(Border2Color, 1);
                e.Graphics.DrawEllipse(pen, 0, 0, 35, 35);
            };

            var bubble = new Panel
            {
                Size = new Size(70, 38),
                BackColor = AIBubbleColor,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(4),
                Name = "typingBubble"
            };
            bubble.Paint += (s, e) =>
            {
                e.Graphics.Clear(AIBubbleColor);
                using var pen = new Pen(Border2Color, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, bubble.Width - 1, bubble.Height - 1);

                // Animated typing dots
                var colors = new[] { AccentColor, Color.FromArgb(150, AccentColor), Color.FromArgb(80, AccentColor) };
                for (int i = 0; i < 3; i++)
                {
                    using var brush = new SolidBrush(colors[i]);
                    e.Graphics.FillEllipse(brush, 14 + i * 16, 15, 6, 6);
                }
            };

            wrap.Controls.AddRange(new Control[] { avatar, bubble });
            _feedPanel.Controls.Add(wrap);
            _feedPanel.ScrollControlIntoView(wrap);

            return wrap;
        }

        private void AttachButton_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Filter = "All Files|*.*|Images|*.png;*.jpg;*.jpeg;*.gif|Documents|*.pdf;*.txt;*.md;*.csv;*.json",
                Multiselect = true,
                Title = "Attach Files"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                foreach (var file in dialog.FileNames)
                {
                    try
                    {
                        var content = System.IO.File.ReadAllBytes(file);
                        _selectedFiles.Add(new AttachedFile
                        {
                            Name = System.IO.Path.GetFileName(file),
                            MimeType = GetMimeType(file),
                            EncryptedContent = DataManager.EncryptData(Convert.ToBase64String(content))
                        });
                    }
                    catch (Exception ex)
                    {
                        ShowNotification($"⚠️ Error loading file: {ex.Message}");
                    }
                }
                UpdateFilePreview();
                ShowNotification($"📎 {dialog.FileNames.Length} file(s) attached");
            }
        }

        private string GetMimeType(string filePath)
        {
            var ext = System.IO.Path.GetExtension(filePath).ToLower();
            return ext switch
            {
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".gif" => "image/gif",
                ".pdf" => "application/pdf",
                ".txt" => "text/plain",
                ".md" => "text/markdown",
                ".csv" => "text/csv",
                ".json" => "application/json",
                _ => "application/octet-stream"
            };
        }

        private void UpdateFilePreview()
        {
            _filePreviewBar.Controls.Clear();

            if (_selectedFiles.Count == 0)
            {
                _filePreviewBar.Visible = false;
                return;
            }

            _filePreviewBar.Visible = true;
            _filePreviewBar.Height = 40;

            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true
            };

            for (int i = 0; i < _selectedFiles.Count; i++)
            {
                var file = _selectedFiles[i];
                var chip = new Panel
                {
                    AutoSize = true,
                    BackColor = SurfaceColor,
                    BorderStyle = BorderStyle.FixedSingle,
                    Padding = new Padding(8, 5, 4, 5),
                    Margin = new Padding(4, 2, 0, 0),
                    Height = 28
                };

                chip.Paint += (s, e) =>
                {
                    e.Graphics.Clear(SurfaceColor);
                    using var pen = new Pen(Border2Color, 1);
                    e.Graphics.DrawRectangle(pen, 0, 0, chip.Width - 1, chip.Height - 1);
                };

                var nameLabel = new Label
                {
                    AutoSize = true,
                    ForeColor = AccentColor,
                    BackColor = Color.Transparent,
                    Font = new Font("Segoe UI", 9),
                    Text = file.Name.Length > 20 ? file.Name.Substring(0, 17) + "..." : file.Name,
                    Location = new Point(4, 4)
                };

                var removeBtn = new Button
                {
                    Size = new Size(16, 16),
                    BackColor = Color.Transparent,
                    ForeColor = Text3Color,
                    FlatStyle = FlatStyle.Flat,
                    Text = "✕",
                    Font = new Font("Segoe UI", 8),
                    Location = new Point(nameLabel.Width + 10, 6),
                    Padding = new Padding(0),
                    Cursor = Cursors.Hand
                };
                removeBtn.FlatAppearance.BorderColor = Color.Transparent;
                removeBtn.FlatAppearance.BorderSize = 0;
                removeBtn.MouseEnter += (s, e) => removeBtn.ForeColor = Color.FromArgb(255, 107, 107);
                removeBtn.MouseLeave += (s, e) => removeBtn.ForeColor = Text3Color;

                var currentIndex = i;
                removeBtn.Click += (s, e) =>
                {
                    _selectedFiles.RemoveAt(currentIndex);
                    UpdateFilePreview();
                };

                chip.Controls.AddRange(new Control[] { nameLabel, removeBtn });
                chip.Width = nameLabel.Width + removeBtn.Width + 20;
                flow.Controls.Add(chip);
            }

            _filePreviewBar.Controls.Add(flow);
        }

        private void MessageInput_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.Handled = true;
                SendMessage();
            }
        }

        private async void SendButton_Click(object? sender, EventArgs e)
        {
            await Task.Run(() => SendMessage());
        }

        /// <summary>
        /// Get icon from Icon.jpg file
        /// </summary>
        private Icon? GetIconFromFile()
        {
            try
            {
                // Try Icon.png first
                var image = LoadImage("Icon.png") ?? LoadImage("Icon.jpg");
                if (image != null)
                {
                    var bitmap = new Bitmap(image, new Size(32, 32));
                    return Icon.FromHandle(bitmap.GetHicon());
                }
            }
            catch { }
            return null;
        }

        /// <summary>
        /// Load image from file with multiple fallback paths
        /// </summary>
        private Image? LoadImage(string filename)
        {
            var pathsToTry = new[]
            {
                System.IO.Path.Combine(Application.StartupPath, filename),
                System.IO.Path.Combine(Application.StartupPath, "..", filename),
                System.IO.Path.Combine(Application.StartupPath, "..", "..", filename),
                System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filename),
                System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PhantomStudios", "MyPhantomAI", filename)
            };

            foreach (var path in pathsToTry)
            {
                if (System.IO.File.Exists(path))
                {
                    try
                    {
                        return Image.FromFile(path);
                    }
                    catch { }
                }
            }
            return null;
        }
    }
}