using System;
using System.Drawing;
using System.Windows.Forms;
using Mouchat.Data;
using Mouchat.Models;
using Mouchat.Services;

namespace Mouchat.Forms
{
    public partial class RegisterForm : Form
    {
        private readonly UserRepository _userRepository;
        private readonly LoggingService _loggingService;

        private TextBox txtUsername;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private TextBox txtConfirmPassword;
        private TextBox txtFullName;
        private Button btnRegister;
        private Button btnBack;
        private Label lblTitle;
        private Label lblUsername;
        private Label lblEmail;
        private Label lblPassword;
        private Label lblConfirmPassword;
        private Label lblFullName;
        private Panel panelMain;
        private CheckBox chkShowPassword;

        public RegisterForm()
        {
            _userRepository = new UserRepository();
            _loggingService = new LoggingService();
            InitializeComponent();
            CustomizeUI();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form settings
            this.Text = "Mouchat - Inscription";
            this.Size = new Size(450, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 242, 245);

            // Main panel
            panelMain = new Panel
            {
                Location = new Point(50, 30),
                Size = new Size(350, 620),
                BackColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            // Title
            lblTitle = new Label
            {
                Text = "Créer un compte",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 132, 255),
                Location = new Point(30, 30),
                Size = new Size(290, 40),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Full Name
            lblFullName = new Label
            {
                Text = "Nom complet",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(50, 50, 50),
                Location = new Point(30, 90),
                Size = new Size(290, 25)
            };

            txtFullName = new TextBox
            {
                Font = new Font("Segoe UI", 11F),
                Location = new Point(30, 115),
                Size = new Size(290, 35),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Username
            lblUsername = new Label
            {
                Text = "Nom d'utilisateur",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(50, 50, 50),
                Location = new Point(30, 160),
                Size = new Size(290, 25)
            };

            txtUsername = new TextBox
            {
                Font = new Font("Segoe UI", 11F),
                Location = new Point(30, 185),
                Size = new Size(290, 35),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Email
            lblEmail = new Label
            {
                Text = "Adresse e-mail",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(50, 50, 50),
                Location = new Point(30, 230),
                Size = new Size(290, 25)
            };

            txtEmail = new TextBox
            {
                Font = new Font("Segoe UI", 11F),
                Location = new Point(30, 255),
                Size = new Size(290, 35),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Password
            lblPassword = new Label
            {
                Text = "Mot de passe",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(50, 50, 50),
                Location = new Point(30, 300),
                Size = new Size(290, 25)
            };

            txtPassword = new TextBox
            {
                Font = new Font("Segoe UI", 11F),
                Location = new Point(30, 325),
                Size = new Size(290, 35),
                PasswordChar = '●',
                BorderStyle = BorderStyle.FixedSingle
            };

            // Confirm Password
            lblConfirmPassword = new Label
            {
                Text = "Confirmer le mot de passe",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(50, 50, 50),
                Location = new Point(30, 370),
                Size = new Size(290, 25)
            };

            txtConfirmPassword = new TextBox
            {
                Font = new Font("Segoe UI", 11F),
                Location = new Point(30, 395),
                Size = new Size(290, 35),
                PasswordChar = '●',
                BorderStyle = BorderStyle.FixedSingle
            };

            // Show password checkbox
            chkShowPassword = new CheckBox
            {
                Text = "Afficher les mots de passe",
                Font = new Font("Segoe UI", 9F),
                Location = new Point(30, 440),
                Size = new Size(220, 25),
                ForeColor = Color.FromArgb(100, 100, 100)
            };
            chkShowPassword.CheckedChanged += ChkShowPassword_CheckedChanged;

            // Register button
            btnRegister = new Button
            {
                Text = "S'inscrire",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Location = new Point(30, 485),
                Size = new Size(290, 45),
                BackColor = Color.FromArgb(0, 132, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += BtnRegister_Click;

            // Back button
            btnBack = new Button
            {
                Text = "Retour à la connexion",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(30, 545),
                Size = new Size(290, 40),
                BackColor = Color.FromArgb(240, 242, 245),
                ForeColor = Color.FromArgb(50, 50, 50),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 1;
            btnBack.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
            btnBack.Click += BtnBack_Click;

            // Add controls to panel
            panelMain.Controls.AddRange(new Control[] {
                lblTitle, lblFullName, txtFullName, lblUsername, txtUsername,
                lblEmail, txtEmail, lblPassword, txtPassword,
                lblConfirmPassword, txtConfirmPassword, chkShowPassword,
                btnRegister, btnBack
            });

            // Add panel to form
            this.Controls.Add(panelMain);

            this.ResumeLayout(false);
        }

        private void CustomizeUI()
        {
            panelMain.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(220, 220, 220), 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, panelMain.Width - 1, panelMain.Height - 1);
                }
            };
        }

        private void ChkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            char displayChar = chkShowPassword.Checked ? '\0' : '●';
            txtPassword.PasswordChar = displayChar;
            txtConfirmPassword.PasswordChar = displayChar;
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(username) ||
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Les mots de passe ne correspondent pas.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Le mot de passe doit contenir au moins 6 caractères.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!email.Contains("@"))
            {
                MessageBox.Show("Veuillez entrer une adresse e-mail valide.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_userRepository.UserExists(username, email))
            {
                MessageBox.Show("Ce nom d'utilisateur ou cette adresse e-mail existe déjà.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var user = new User
            {
                Username = username,
                Email = email,
                PasswordHash = PasswordHasher.HashPassword(password),
                FullName = fullName,
                Status = "offline",
                IsOnline = false,
                CreatedAt = DateTime.Now
            };

            int userId = _userRepository.CreateUser(user);

            if (userId > 0)
            {
                _loggingService.LogCustomAction(userId, "USER_REGISTERED",
                    $"Nouvel utilisateur enregistré: {fullName}");

                MessageBox.Show("Compte créé avec succès ! Vous pouvez maintenant vous connecter.", "Succès",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            else
            {
                MessageBox.Show("Erreur lors de la création du compte.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
