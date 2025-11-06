using System;
using System.Drawing;
using System.Windows.Forms;
using Mouchat.Data;
using Mouchat.Models;
using Mouchat.Services;

namespace Mouchat.Forms
{
    public partial class LoginForm : Form
    {
        private readonly UserRepository _userRepository;
        private readonly LoggingService _loggingService;

        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;
        private Label lblTitle;
        private Label lblUsername;
        private Label lblPassword;
        private Panel panelMain;
        private CheckBox chkShowPassword;

        public LoginForm()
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
            this.Text = "Mouchat - Connexion";
            this.Size = new Size(450, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 242, 245);

            // Main panel
            panelMain = new Panel
            {
                Location = new Point(50, 50),
                Size = new Size(350, 440),
                BackColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            // Title
            lblTitle = new Label
            {
                Text = "💬 Mouchat",
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 132, 255),
                Location = new Point(30, 40),
                Size = new Size(290, 50),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Username label
            lblUsername = new Label
            {
                Text = "Nom d'utilisateur",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(50, 50, 50),
                Location = new Point(30, 120),
                Size = new Size(290, 25)
            };

            // Username textbox
            txtUsername = new TextBox
            {
                Font = new Font("Segoe UI", 11F),
                Location = new Point(30, 150),
                Size = new Size(290, 35),
                BorderStyle = BorderStyle.FixedSingle
            };

            // Password label
            lblPassword = new Label
            {
                Text = "Mot de passe",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(50, 50, 50),
                Location = new Point(30, 200),
                Size = new Size(290, 25)
            };

            // Password textbox
            txtPassword = new TextBox
            {
                Font = new Font("Segoe UI", 11F),
                Location = new Point(30, 230),
                Size = new Size(290, 35),
                PasswordChar = '●',
                BorderStyle = BorderStyle.FixedSingle
            };

            // Show password checkbox
            chkShowPassword = new CheckBox
            {
                Text = "Afficher le mot de passe",
                Font = new Font("Segoe UI", 9F),
                Location = new Point(30, 275),
                Size = new Size(200, 25),
                ForeColor = Color.FromArgb(100, 100, 100)
            };
            chkShowPassword.CheckedChanged += ChkShowPassword_CheckedChanged;

            // Login button
            btnLogin = new Button
            {
                Text = "Se connecter",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Location = new Point(30, 320),
                Size = new Size(290, 45),
                BackColor = Color.FromArgb(0, 132, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;

            // Register button
            btnRegister = new Button
            {
                Text = "Créer un compte",
                Font = new Font("Segoe UI", 10F),
                Location = new Point(30, 380),
                Size = new Size(290, 40),
                BackColor = Color.FromArgb(240, 242, 245),
                ForeColor = Color.FromArgb(50, 50, 50),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 1;
            btnRegister.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
            btnRegister.Click += BtnRegister_Click;

            // Add controls to panel
            panelMain.Controls.AddRange(new Control[] {
                lblTitle, lblUsername, txtUsername, lblPassword, txtPassword,
                chkShowPassword, btnLogin, btnRegister
            });

            // Add panel to form
            this.Controls.Add(panelMain);

            // Enter key support
            txtPassword.KeyDown += TxtPassword_KeyDown;

            this.ResumeLayout(false);
        }

        private void CustomizeUI()
        {
            // Add shadow effect to panel (simulated with border)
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
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '●';
        }

        private void TxtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BtnLogin_Click(sender, e);
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Veuillez remplir tous les champs.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User user = _userRepository.GetUserByUsername(username);

            if (user == null)
            {
                MessageBox.Show("Nom d'utilisateur ou mot de passe incorrect.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!PasswordHasher.VerifyPassword(password, user.PasswordHash))
            {
                MessageBox.Show("Nom d'utilisateur ou mot de passe incorrect.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _loggingService.LogCustomAction(user.UserId, "USER_LOGIN",
                $"{user.FullName} s'est connecté");

            var mainForm = new MainChatForm(user);
            mainForm.FormClosed += (s, args) => this.Close();
            mainForm.Show();
            this.Hide();
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            var registerForm = new RegisterForm();
            registerForm.FormClosed += (s, args) => this.Show();
            registerForm.Show();
            this.Hide();
        }
    }
}
