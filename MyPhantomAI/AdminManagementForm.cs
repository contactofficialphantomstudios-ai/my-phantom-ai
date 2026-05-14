using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace MyPhantomAI
{
    /// <summary>
    /// Form for managing admin users (only accessible to main owner)
    /// </summary>
    public class AdminManagementForm : Form
    {
        private readonly User _ownerUser;
        private ListBox _adminListBox = null!;
        private TextBox _emailTextBox = null!;
        private Button _addAdminBtn = null!;
        private Button _removeAdminBtn = null!;
        private Label _statusLabel = null!;

        // Colors matching the app theme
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

        public AdminManagementForm(User ownerUser)
        {
            _ownerUser = ownerUser ?? throw new ArgumentNullException(nameof(ownerUser));
            InitializeComponent();
            LoadAdmins();
        }

        private void InitializeComponent()
        {
            this.Text = "Admin Management - PhantomAI";
            this.Size = new Size(500, 600);
            this.BackColor = BgColor;
            this.ForeColor = TextColor;
            this.Font = new Font("Segoe UI", 10F);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.DoubleBuffered = true;

            // Title
            var titleLabel = new Label
            {
                Location = new Point(20, 20),
                Size = new Size(460, 30),
                Text = "Manage Admin Users",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = AccentColor,
                BackColor = Color.Transparent
            };

            // Subtitle
            var subtitleLabel = new Label
            {
                Location = new Point(20, 55),
                Size = new Size(460, 40),
                Text = "Only the main owner account can add or remove admins. Admins don't pay subscription fees and get full feature access.",
                Font = new Font("Segoe UI", 9),
                ForeColor = Text2Color,
                BackColor = Color.Transparent,
                AutoSize = false
            };

            // Current Admins Section
            var currentAdminsLabel = new Label
            {
                Location = new Point(20, 100),
                AutoSize = true,
                Text = "Current Admins:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = TextColor,
                BackColor = Color.Transparent
            };

            // Admin List Box
            _adminListBox = new ListBox
            {
                Location = new Point(20, 130),
                Size = new Size(460, 150),
                BackColor = SurfaceColor,
                ForeColor = TextColor,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10)
            };

            // Add Admin Section
            var addAdminLabel = new Label
            {
                Location = new Point(20, 295),
                AutoSize = true,
                Text = "Add New Admin:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = TextColor,
                BackColor = Color.Transparent
            };

            var emailLabel = new Label
            {
                Location = new Point(20, 325),
                AutoSize = true,
                Text = "Email Address:",
                ForeColor = Text2Color,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9)
            };

            _emailTextBox = new TextBox
            {
                Location = new Point(20, 350),
                Size = new Size(340, 30),
                BackColor = SurfaceColor,
                ForeColor = TextColor,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10)
            };

            _addAdminBtn = new Button
            {
                Location = new Point(370, 350),
                Size = new Size(110, 30),
                BackColor = AccentColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Text = "Add Admin",
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            _addAdminBtn.MouseEnter += (s, e) => _addAdminBtn.BackColor = Color.FromArgb(0, 200, 240);
            _addAdminBtn.MouseLeave += (s, e) => _addAdminBtn.BackColor = AccentColor;
            _addAdminBtn.Click += AddAdminBtn_Click;

            _removeAdminBtn = new Button
            {
                Location = new Point(20, 390),
                Size = new Size(460, 35),
                BackColor = Color.FromArgb(220, 80, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Text = "Remove Selected Admin",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Enabled = false
            };
            _removeAdminBtn.MouseEnter += (s, e) => _removeAdminBtn.BackColor = Color.FromArgb(255, 100, 100);
            _removeAdminBtn.MouseLeave += (s, e) => _removeAdminBtn.BackColor = Color.FromArgb(220, 80, 80);
            _removeAdminBtn.Click += RemoveAdminBtn_Click;
            _adminListBox.SelectedIndexChanged += (s, e) => _removeAdminBtn.Enabled = _adminListBox.SelectedIndex >= 0;

            // Status Label
            _statusLabel = new Label
            {
                Location = new Point(20, 435),
                Size = new Size(460, 50),
                ForeColor = Color.FromArgb(100, 200, 255),
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 9),
                AutoSize = false
            };

            // Close Button
            var closeBtn = new Button
            {
                Location = new Point(370, 500),
                Size = new Size(110, 35),
                BackColor = Color.FromArgb(60, 80, 120),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Text = "Close",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                DialogResult = DialogResult.OK
            };
            closeBtn.MouseEnter += (s, e) => closeBtn.BackColor = Color.FromArgb(80, 100, 150);
            closeBtn.MouseLeave += (s, e) => closeBtn.BackColor = Color.FromArgb(60, 80, 120);

            this.Controls.AddRange(new Control[]
            {
                titleLabel, subtitleLabel, currentAdminsLabel, _adminListBox,
                addAdminLabel, emailLabel, _emailTextBox, _addAdminBtn,
                _removeAdminBtn, _statusLabel, closeBtn
            });
        }

        private void LoadAdmins()
        {
            _adminListBox.Items.Clear();
            
            // Add owner emails
            foreach (var ownerEmail in AppConfig.OWNER_EMAILS)
            {
                var user = DataManager.GetUser(ownerEmail);
                _adminListBox.Items.Add($"{ownerEmail} (Owner)");
            }

            // Add other admins
            var admins = DataManager.GetAllAdmins();
            foreach (var admin in admins)
            {
                _adminListBox.Items.Add($"{admin.Email} (Added: {admin.AddedAt:yyyy-MM-dd})");
            }
        }

        private void AddAdminBtn_Click(object? sender, EventArgs e)
        {
            var email = _emailTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(email))
            {
                _statusLabel.Text = "Please enter an email address.";
                _statusLabel.ForeColor = Color.FromArgb(255, 100, 100);
                return;
            }

            if (!email.Contains("@"))
            {
                _statusLabel.Text = "Please enter a valid email address.";
                _statusLabel.ForeColor = Color.FromArgb(255, 100, 100);
                return;
            }

            // Check if already an owner
            if (AppConfig.IsOwnerEmail(email))
            {
                _statusLabel.Text = "This email is already an owner.";
                _statusLabel.ForeColor = Color.FromArgb(255, 200, 100);
                return;
            }

            // Try to add as admin
            if (DataManager.AddAdmin(email, _ownerUser.Email))
            {
                _statusLabel.Text = $"✓ {email} added as admin successfully!";
                _statusLabel.ForeColor = Color.FromArgb(100, 200, 100);
                _emailTextBox.Text = "";
                LoadAdmins();
            }
            else
            {
                _statusLabel.Text = "Failed to add admin. Email may already be admin.";
                _statusLabel.ForeColor = Color.FromArgb(255, 100, 100);
            }
        }

        private void RemoveAdminBtn_Click(object? sender, EventArgs e)
        {
            if (_adminListBox.SelectedIndex < 0)
                return;

            var selectedItem = _adminListBox.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedItem))
                return;

            // Extract email from display text
            var email = selectedItem.Split(' ')[0];

            // Check if trying to remove owner
            if (AppConfig.IsOwnerEmail(email))
            {
                _statusLabel.Text = "Cannot remove owner accounts.";
                _statusLabel.ForeColor = Color.FromArgb(255, 100, 100);
                return;
            }

            var result = MessageBox.Show(
                $"Remove {email} from admin list?",
                "Confirm Removal",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            if (DataManager.RemoveAdmin(email, _ownerUser.Email))
            {
                _statusLabel.Text = $"✓ {email} removed from admin list.";
                _statusLabel.ForeColor = Color.FromArgb(100, 200, 100);
                LoadAdmins();
            }
            else
            {
                _statusLabel.Text = "Failed to remove admin.";
                _statusLabel.ForeColor = Color.FromArgb(255, 100, 100);
            }
        }
    }
}
