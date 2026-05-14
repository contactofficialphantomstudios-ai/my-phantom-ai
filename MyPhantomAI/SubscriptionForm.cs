using System;
using System.Drawing;
using System.Windows.Forms;

namespace MyPhantomAI
{
    public class SubscriptionForm : Form
    {
        private User _user;
        private bool _subscribed = false;

        // Colors
        private static readonly Color BgColor = Color.FromArgb(5, 10, 20);
        private static readonly Color Bg2Color = Color.FromArgb(10, 18, 32);
        private static readonly Color SurfaceColor = Color.FromArgb(17, 29, 48);
        private static readonly Color Surface2Color = Color.FromArgb(22, 34, 56);
        private static readonly Color AccentColor = Color.FromArgb(0, 212, 255);
        private static readonly Color Accent2Color = Color.FromArgb(123, 94, 167);
        private static readonly Color Accent3Color = Color.FromArgb(224, 64, 251);
        private static readonly Color TextColor = Color.FromArgb(232, 244, 255);
        private static readonly Color Text2Color = Color.FromArgb(138, 168, 200);
        private static readonly Color Text3Color = Color.FromArgb(74, 106, 138);
        private static readonly Color BorderColor = Color.FromArgb(25, 45, 80);
        private static readonly Color Border2Color = Color.FromArgb(40, 70, 110);
        private static readonly Color SuccessColor = Color.FromArgb(0, 200, 100);

        public bool IsSubscribed => _subscribed;

        public SubscriptionForm(User user)
        {
            _user = user;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "PhantomAI - Subscribe";
            this.Size = new Size(700, 550);
            this.MinimumSize = new Size(700, 550);
            this.MaximumSize = new Size(700, 550);
            this.BackColor = BgColor;
            this.ForeColor = TextColor;
            this.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.DoubleBuffered = true;

            // Title
            var title = new Label
            {
                Location = new Point(0, 20),
                Size = new Size(700, 40),
                BackColor = Color.Transparent,
                ForeColor = TextColor,
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                Text = "Upgrade to Premium",
                TextAlign = ContentAlignment.MiddleCenter
            };

            var subtitle = new Label
            {
                Location = new Point(0, 55),
                Size = new Size(700, 25),
                BackColor = Color.Transparent,
                ForeColor = Text3Color,
                Font = new Font("Segoe UI", 11),
                Text = $"You have {_user.FreeChatsRemaining} free chats remaining",
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Usage bar
            var usagePanel = new Panel
            {
                Location = new Point(150, 90),
                Size = new Size(400, 30),
                BackColor = BgColor,
                BorderStyle = BorderStyle.FixedSingle
            };

            var usagePercent = Math.Max(0, Math.Min(100, (50 - _user.FreeChatsRemaining) * 100 / 50));
            var usageBar = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(usagePercent * 4, 28),
                BackColor = usagePercent > 80 ? Color.FromArgb(255, 100, 100) : usagePercent > 50 ? Color.FromArgb(255, 200, 0) : SuccessColor
            };

            var usageLabel = new Label
            {
                Location = new Point(0, 4),
                Size = new Size(400, 24),
                BackColor = Color.Transparent,
                ForeColor = TextColor,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Text = $"{50 - _user.FreeChatsRemaining}/50 free chats used",
                TextAlign = ContentAlignment.MiddleCenter
            };

            usagePanel.Controls.AddRange(new Control[] { usageBar, usageLabel });

            // Pricing cards
            var freeCard = CreatePricingCard("Free", "$0", "Forever",
                new[] { "50 free chats", "Basic AI responses", "Local data storage", "Community support" },
                SurfaceColor, false);

            var premiumCard = CreatePricingCard("Premium", "$9.99", "/month",
                new[] { "Unlimited chats", "Advanced AI (Claude)", "Voice synthesis", "Creative writing tools", "Priority support", "Cloud sync" },
                Color.FromArgb(15, 25, 50), true);

            var cardsPanel = new FlowLayoutPanel
            {
                Location = new Point(50, 140),
                Size = new Size(600, 250),
                BackColor = Color.Transparent,
                FlowDirection = FlowDirection.LeftToRight
            };
            cardsPanel.Controls.AddRange(new Control[] { freeCard, premiumCard });

            // Subscribe button
            var subscribeBtn = new Button
            {
                Location = new Point(200, 410),
                Size = new Size(300, 50),
                BackColor = Accent3Color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Text = "Subscribe Now - $9.99/month",
                Font = new Font("Segoe UI", 14, FontStyle.Bold)
            };
            subscribeBtn.FlatAppearance.BorderColor = Accent3Color;
            subscribeBtn.MouseEnter += (s, e) => subscribeBtn.BackColor = Color.FromArgb(200, 20, 230);
            subscribeBtn.MouseLeave += (s, e) => subscribeBtn.BackColor = Accent3Color;
            subscribeBtn.Click += SubscribeBtn_Click;

            // Already subscribed message
            if (_user.IsSubscribed || _user.IsOwner)
            {
                subscribeBtn.Visible = false;
                var alreadySubscribed = new Label
                {
                    Location = new Point(200, 410),
                    Size = new Size(300, 50),
                    BackColor = Color.Transparent,
                    ForeColor = SuccessColor,
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    Text = "✓ You have Premium access!",
                    TextAlign = ContentAlignment.MiddleCenter
                };
                this.Controls.Add(alreadySubscribed);
            }

            // Skip button
            var skipBtn = new Button
            {
                Location = new Point(250, 470),
                Size = new Size(200, 35),
                BackColor = Color.Transparent,
                ForeColor = Text3Color,
                FlatStyle = FlatStyle.Flat,
                Text = "Maybe Later",
                Font = new Font("Segoe UI", 10)
            };
            skipBtn.FlatAppearance.BorderColor = Color.Transparent;
            skipBtn.MouseEnter += (s, e) => skipBtn.ForeColor = Text2Color;
            skipBtn.MouseLeave += (s, e) => skipBtn.ForeColor = Text3Color;
            skipBtn.Click += (s, e) =>
            {
                _subscribed = false;
                this.DialogResult = DialogResult.OK;
                this.Close();
            };

            this.Controls.AddRange(new Control[] { title, subtitle, usagePanel, cardsPanel, subscribeBtn, skipBtn });
        }

        private Panel CreatePricingCard(string name, string price, string period, string[] features, Color bgColor, bool highlighted)
        {
            var card = new Panel
            {
                Size = new Size(260, 230),
                BackColor = bgColor,
                BorderStyle = BorderStyle.None,
                Padding = new Padding(20),
                Margin = new Padding(10)
            };

            if (highlighted)
            {
                card.Paint += (s, e) =>
                {
                    using (var pen = new Pen(Border2Color, 2))
                    {
                        e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                    }
                };
            }

            if (highlighted)
            {
                var popularBadge = new Label
                {
                    Location = new Point(80, 0),
                    AutoSize = true,
                    ForeColor = Accent3Color,
                    BackColor = Color.Transparent,
                    Font = new Font("Segoe UI", 8, FontStyle.Bold),
                    Text = "MOST POPULAR"
                };
                card.Controls.Add(popularBadge);
            }

            var nameLabel = new Label
            {
                Location = new Point(0, highlighted ? 20 : 10),
                Size = new Size(220, 25),
                BackColor = Color.Transparent,
                ForeColor = highlighted ? AccentColor : Text2Color,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Text = name,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var priceLabel = new Label
            {
                Location = new Point(0, highlighted ? 48 : 38),
                Size = new Size(220, 40),
                BackColor = Color.Transparent,
                ForeColor = highlighted ? TextColor : Text2Color,
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                Text = price,
                TextAlign = ContentAlignment.MiddleCenter
            };

            var periodLabel = new Label
            {
                Location = new Point(110, highlighted ? 72 : 62),
                AutoSize = true,
                ForeColor = Text3Color,
                BackColor = Color.Transparent,
                Text = period
            };

            var featuresLabel = new Label
            {
                Location = new Point(0, highlighted ? 100 : 90),
                Size = new Size(220, 120),
                BackColor = Color.Transparent,
                ForeColor = Text2Color,
                Font = new Font("Segoe UI", 9),
                Text = string.Join("\n", Array.ConvertAll(features, f => "✓ " + f)),
                TextAlign = ContentAlignment.TopLeft
            };

            card.Controls.AddRange(new Control[] { nameLabel, priceLabel, periodLabel, featuresLabel });
            return card;
        }

        private void SubscribeBtn_Click(object? sender, EventArgs e)
        {
            // Simulate subscription (in production, integrate with Stripe/PayPal)
            _user.IsSubscribed = true;
            _user.Tier = "premium";
            _user.FreeChatsRemaining = int.MaxValue;
            DataManager.SaveUser(_user);

            _subscribed = true;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}