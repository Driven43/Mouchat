using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Diagnostics;
using Mouchat.Data;
using Mouchat.Models;
using Mouchat.Services;
using MouchatMessage = Mouchat.Models.Message;
using WinFormsTimer = System.Windows.Forms.Timer;

namespace Mouchat.Forms
{
    public partial class MainChatForm : Form
    {
        private readonly User _currentUser;
        private readonly UserRepository _userRepository;
        private readonly MessageRepository _messageRepository;
        private readonly FileTransferRepository _fileTransferRepository;
        private readonly ActivityLogRepository _activityLogRepository;
        private readonly LoggingService _loggingService;
        private readonly FileTransferService _fileTransferService;

        private User _selectedUser;
        private WinFormsTimer _refreshTimer;

        // UI Controls
        private Panel panelSidebar;
        private Panel panelChat;
        private Panel panelChatHeader;
        private Panel panelMessageInput;
        private ListBox lstUsers;
        private RichTextBox rtbChatHistory;
        private TextBox txtMessage;
        private Button btnSend;
        private Button btnSendFile;
        private Label lblCurrentUser;
        private Label lblSelectedUser;
        private Label lblUserStatus;
        private ComboBox cboStatus;
        private PictureBox picUserAvatar;
        private Button btnLogout;
        
        // Logs Panel
        private Panel panelLogs;
        private DataGridView dgvLogs;
        private Button btnToggleLogs;
        private Button btnRefreshLogs;
        private bool _logsVisible = false;

        public MainChatForm(User currentUser)
        {
            _currentUser = currentUser;
            _userRepository = new UserRepository();
            _messageRepository = new MessageRepository();
            _fileTransferRepository = new FileTransferRepository();
            _activityLogRepository = new ActivityLogRepository();
            _loggingService = new LoggingService();
            _fileTransferService = new FileTransferService();

            InitializeComponent();
            InitializeUI();
            LoadUsers();
            
            _userRepository.UpdateUserStatus(_currentUser.UserId, "online", true);
            _loggingService.LogCustomAction(_currentUser.UserId, "USER_ONLINE",
                $"{_currentUser.FullName} est maintenant en ligne");

            // Auto-refresh timer
            _refreshTimer = new WinFormsTimer { Interval = 3000 };
            _refreshTimer.Tick += RefreshTimer_Tick;
            _refreshTimer.Start();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form settings
            this.Text = "Mouchat";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.MinimumSize = new Size(900, 600);

            // Sidebar Panel
            panelSidebar = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(300, this.ClientSize.Height),
                BackColor = Color.FromArgb(255, 255, 255),
                Dock = DockStyle.Left
            };

            // Current user header in sidebar
            Panel panelUserHeader = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(300, 80),
                BackColor = Color.FromArgb(0, 132, 255),
                Dock = DockStyle.Top
            };

            lblCurrentUser = new Label
            {
                Text = _currentUser.FullName,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 15),
                Size = new Size(200, 25),
                AutoSize = false
            };

            cboStatus = new ComboBox
            {
                Font = new Font("Segoe UI", 9F),
                Location = new Point(15, 45),
                Size = new Size(150, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                FlatStyle = FlatStyle.Flat
            };
            cboStatus.Items.AddRange(new object[] { "En ligne", "Absent", "Occupé", "Invisible" });
            cboStatus.SelectedIndex = 0;
            cboStatus.SelectedIndexChanged += CboStatus_SelectedIndexChanged;

            btnLogout = new Button
            {
                Text = "Déconnexion",
                Font = new Font("Segoe UI", 8F),
                Location = new Point(190, 45),
                Size = new Size(90, 25),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += BtnLogout_Click;

            panelUserHeader.Controls.AddRange(new Control[] { lblCurrentUser, cboStatus, btnLogout });

            // Users list
            lstUsers = new ListBox
            {
                Location = new Point(0, 80),
                Size = new Size(300, this.ClientSize.Height - 80),
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.None,
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                DrawMode = DrawMode.OwnerDrawFixed,
                ItemHeight = 60
            };
            lstUsers.DrawItem += LstUsers_DrawItem;
            lstUsers.SelectedIndexChanged += LstUsers_SelectedIndexChanged;

            Panel panelUsersList = new Panel
            {
                Location = new Point(0, 80),
                Size = new Size(300, this.ClientSize.Height - 80),
                Dock = DockStyle.Fill
            };
            panelUsersList.Controls.Add(lstUsers);

            panelSidebar.Controls.Add(panelUsersList);
            panelSidebar.Controls.Add(panelUserHeader);

            // Chat Panel
            panelChat = new Panel
            {
                Location = new Point(300, 0),
                Size = new Size(this.ClientSize.Width - 300, this.ClientSize.Height),
                BackColor = Color.FromArgb(230, 235, 240),
                Dock = DockStyle.Fill
            };

            // Chat Header
            panelChatHeader = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(panelChat.Width, 70),
                BackColor = Color.White,
                Dock = DockStyle.Top
            };

            lblSelectedUser = new Label
            {
                Text = "Sélectionnez une conversation",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Location = new Point(20, 15),
                Size = new Size(400, 25),
                AutoSize = false
            };

            lblUserStatus = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(100, 100, 100),
                Location = new Point(20, 40),
                Size = new Size(400, 20),
                AutoSize = false
            };

            panelChatHeader.Controls.AddRange(new Control[] { lblSelectedUser, lblUserStatus });

            // Chat History
            rtbChatHistory = new RichTextBox
            {
                Location = new Point(10, 75),
                Size = new Size(panelChat.Width - 20, panelChat.Height - 150),
                BackColor = Color.FromArgb(240, 242, 245),
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                Font = new Font("Segoe UI", 10F),
                Dock = DockStyle.Fill
            };
            rtbChatHistory.MouseDoubleClick += RtbChatHistory_MouseDoubleClick;

            // Message Input Panel
            panelMessageInput = new Panel
            {
                Location = new Point(0, panelChat.Height - 75),
                Size = new Size(panelChat.Width, 75),
                BackColor = Color.White,
                Dock = DockStyle.Bottom
            };

            txtMessage = new TextBox
            {
                Font = new Font("Segoe UI", 11F),
                Location = new Point(15, 20),
                Size = new Size(panelMessageInput.Width - 300, 35),
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top
            };
            txtMessage.KeyDown += TxtMessage_KeyDown;

            btnSendFile = new Button
            {
                Text = "📎",
                Font = new Font("Segoe UI", 14F),
                Location = new Point(panelMessageInput.Width - 280, 20),
                Size = new Size(60, 35),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Right | AnchorStyles.Top
            };
            btnSendFile.FlatAppearance.BorderSize = 0;
            btnSendFile.Click += BtnSendFile_Click;

            Button btnShowLogs = new Button
            {
                Text = "▲ Logs",
                Font = new Font("Segoe UI", 9F),
                Location = new Point(panelMessageInput.Width - 210, 20),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Right | AnchorStyles.Top
            };
            btnShowLogs.FlatAppearance.BorderSize = 0;
            btnShowLogs.Click += BtnToggleLogs_Click;

            btnSend = new Button
            {
                Text = "Envoyer",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(panelMessageInput.Width - 100, 20),
                Size = new Size(90, 35),
                BackColor = Color.FromArgb(0, 132, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Right | AnchorStyles.Top
            };
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.Click += BtnSend_Click;

            panelMessageInput.Controls.AddRange(new Control[] { txtMessage, btnSendFile, btnShowLogs, btnSend });

            // Logs Panel (initially hidden)
            panelLogs = new Panel
            {
                Location = new Point(0, this.ClientSize.Height - 200),
                Size = new Size(panelChat.Width, 200),
                BackColor = Color.FromArgb(250, 250, 250),
                Dock = DockStyle.Bottom,
                Visible = false
            };

            // Logs DataGridView
            dgvLogs = new DataGridView
            {
                Location = new Point(0, 40),
                Size = new Size(panelLogs.Width, 160),
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false
            };
            dgvLogs.Columns.Add("LogId", "ID");
            dgvLogs.Columns.Add("CreatedAt", "Date/Heure");
            dgvLogs.Columns.Add("Action", "Action");
            dgvLogs.Columns.Add("Description", "Description");
            dgvLogs.Columns["LogId"].Width = 50;
            dgvLogs.Columns["CreatedAt"].Width = 150;
            dgvLogs.Columns["Action"].Width = 150;

            // Logs header panel
            Panel panelLogsHeader = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(panelLogs.Width, 40),
                BackColor = Color.FromArgb(0, 132, 255),
                Dock = DockStyle.Top
            };

            Label lblLogsTitle = new Label
            {
                Text = "📋 Journal d'activité",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(15, 10),
                AutoSize = true
            };

            btnRefreshLogs = new Button
            {
                Text = "🔄 Actualiser",
                Font = new Font("Segoe UI", 9F),
                Location = new Point(panelLogsHeader.Width - 230, 8),
                Size = new Size(100, 25),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Right | AnchorStyles.Top
            };
            btnRefreshLogs.FlatAppearance.BorderSize = 0;
            btnRefreshLogs.Click += BtnRefreshLogs_Click;

            btnToggleLogs = new Button
            {
                Text = "▼ Masquer les logs",
                Font = new Font("Segoe UI", 9F),
                Location = new Point(panelLogsHeader.Width - 120, 8),
                Size = new Size(110, 25),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Right | AnchorStyles.Top
            };
            btnToggleLogs.FlatAppearance.BorderSize = 0;
            btnToggleLogs.Click += BtnToggleLogs_Click;

            panelLogsHeader.Controls.AddRange(new Control[] { lblLogsTitle, btnRefreshLogs, btnToggleLogs });

            panelLogs.Controls.Add(dgvLogs);
            panelLogs.Controls.Add(panelLogsHeader);

            // Assemble chat panel
            Panel chatContentPanel = new Panel
            {
                Location = new Point(0, 70),
                Size = new Size(panelChat.Width, panelChat.Height - 145),
                Dock = DockStyle.Fill
            };
            chatContentPanel.Controls.Add(rtbChatHistory);

            panelChat.Controls.Add(chatContentPanel);
            panelChat.Controls.Add(panelChatHeader);
            panelChat.Controls.Add(panelMessageInput);
            panelChat.Controls.Add(panelLogs);

            // Add main panels to form
            this.Controls.Add(panelChat);
            this.Controls.Add(panelSidebar);

            this.FormClosing += MainChatForm_FormClosing;
            this.ResumeLayout(false);
        }

        private void InitializeUI()
        {
            rtbChatHistory.BackColor = Color.FromArgb(230, 235, 240);
        }

        private void LoadUsers()
        {
            List<User> users = _userRepository.GetAllUsersExcept(_currentUser.UserId);
            lstUsers.Items.Clear();

            foreach (var user in users)
            {
                int unreadCount = _messageRepository.GetUnreadMessageCount(_currentUser.UserId, user.UserId);
                lstUsers.Items.Add(new UserListItem
                {
                    User = user,
                    UnreadCount = unreadCount
                });
            }
        }

        private void LstUsers_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();

            UserListItem item = (UserListItem)lstUsers.Items[e.Index];
            User user = item.User;

            // Background
            Color bgColor = (e.State & DrawItemState.Selected) == DrawItemState.Selected
                ? Color.FromArgb(240, 245, 255)
                : Color.White;
            using (var brush = new SolidBrush(bgColor))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }

            // Status indicator
            Color statusColor = user.IsOnline ? Color.FromArgb(76, 175, 80) : Color.Gray;
            using (var brush = new SolidBrush(statusColor))
            {
                e.Graphics.FillEllipse(brush, e.Bounds.X + 15, e.Bounds.Y + 20, 12, 12);
            }

            // User name
            using (var nameFont = new Font("Segoe UI", 11F, FontStyle.Bold))
            using (var textBrush = new SolidBrush(Color.FromArgb(30, 30, 30)))
            {
                e.Graphics.DrawString(user.FullName, nameFont, textBrush,
                    e.Bounds.X + 40, e.Bounds.Y + 12);
            }

            // Status text
            string statusText = user.Status switch
            {
                "online" => "En ligne",
                "away" => "Absent",
                "busy" => "Occupé",
                "invisible" => "Invisible",
                _ => "Hors ligne"
            };
            using (var statusFont = new Font("Segoe UI", 9F))
            using (var statusBrush = new SolidBrush(Color.Gray))
            {
                e.Graphics.DrawString(statusText, statusFont, statusBrush,
                    e.Bounds.X + 40, e.Bounds.Y + 35);
            }

            // Unread badge
            if (item.UnreadCount > 0)
            {
                int badgeSize = 24;
                int badgeX = e.Bounds.Right - badgeSize - 15;
                int badgeY = e.Bounds.Y + (e.Bounds.Height - badgeSize) / 2;

                using (var badgeBrush = new SolidBrush(Color.FromArgb(0, 132, 255)))
                {
                    e.Graphics.FillEllipse(badgeBrush, badgeX, badgeY, badgeSize, badgeSize);
                }

                string countText = item.UnreadCount > 9 ? "9+" : item.UnreadCount.ToString();
                using (var badgeFont = new Font("Segoe UI", 9F, FontStyle.Bold))
                using (var whiteBrush = new SolidBrush(Color.White))
                {
                    SizeF textSize = e.Graphics.MeasureString(countText, badgeFont);
                    e.Graphics.DrawString(countText, badgeFont, whiteBrush,
                        badgeX + (badgeSize - textSize.Width) / 2,
                        badgeY + (badgeSize - textSize.Height) / 2);
                }
            }

            e.DrawFocusRectangle();
        }

        private void LstUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstUsers.SelectedItem is UserListItem selectedItem)
            {
                LoadConversation(selectedItem.User);
            }
        }

        private void LoadConversation(User otherUser)
        {
            _selectedUser = otherUser;
            lblSelectedUser.Text = otherUser.FullName;
            
            string statusText = otherUser.IsOnline ? "En ligne" : 
                (otherUser.LastSeen.HasValue ? $"Vu pour la dernière fois {otherUser.LastSeen.Value:dd/MM/yyyy HH:mm}" : "Hors ligne");
            lblUserStatus.Text = statusText;

            _messageRepository.MarkConversationAsRead(_currentUser.UserId, _selectedUser.UserId);

            List<MouchatMessage> messages = _messageRepository.GetConversationHistory(_currentUser.UserId, _selectedUser.UserId);
            List<FileTransfer> fileTransfers = _fileTransferRepository.GetFileTransferHistory(_currentUser.UserId, _selectedUser.UserId);

            rtbChatHistory.Clear();

            var allItems = new List<(DateTime Time, string Type, object Item)>();

            foreach (var message in messages)
            {
                allItems.Add((message.SentAt, "Message", message));
            }

            foreach (var transfer in fileTransfers)
            {
                allItems.Add((transfer.TransferredAt, "File", transfer));
            }

            allItems = allItems.OrderBy(x => x.Time).ToList();

            foreach (var item in allItems)
            {
                if (item.Type == "Message")
                {
                    AppendMessageToChat((MouchatMessage)item.Item);
                }
                else if (item.Type == "File")
                {
                    AppendFileTransferToChat((FileTransfer)item.Item);
                }
            }

            rtbChatHistory.SelectionStart = rtbChatHistory.Text.Length;
            rtbChatHistory.ScrollToCaret();

            LoadUsers();
        }

        private void AppendMessageToChat(MouchatMessage message)
        {
            bool isSentByMe = message.SenderId == _currentUser.UserId;
            string timeStamp = message.SentAt.ToString("HH:mm");

            if (rtbChatHistory.Text.Length > 0)
            {
                rtbChatHistory.AppendText("\n\n");
            }

            int paraStart = rtbChatHistory.Text.Length;

            string msgText = message.MessageContent;
            rtbChatHistory.AppendText(msgText);
            int msgStart = paraStart;
            int msgLength = msgText.Length;

            rtbChatHistory.AppendText("\n");
            int timeStart = rtbChatHistory.Text.Length;
            rtbChatHistory.AppendText(timeStamp);
            int timeLength = timeStamp.Length;
            rtbChatHistory.AppendText("\n");

            int paraEnd = rtbChatHistory.Text.Length;

            if (isSentByMe)
            {
                rtbChatHistory.Select(msgStart, msgLength);
                rtbChatHistory.SelectionBackColor = Color.FromArgb(0, 132, 255);
                rtbChatHistory.SelectionColor = Color.White;
                rtbChatHistory.SelectionFont = new Font("Segoe UI", 10F);

                rtbChatHistory.Select(timeStart, timeLength);
                rtbChatHistory.SelectionColor = Color.Gray;
                rtbChatHistory.SelectionFont = new Font("Segoe UI", 8F);

                rtbChatHistory.Select(paraStart, paraEnd - paraStart);
                rtbChatHistory.SelectionRightIndent = 60;
                rtbChatHistory.SelectionIndent = 6;
                rtbChatHistory.SelectionAlignment = HorizontalAlignment.Right;
            }
            else
            {
                rtbChatHistory.Select(msgStart, msgLength);
                rtbChatHistory.SelectionBackColor = Color.FromArgb(240, 240, 240);
                rtbChatHistory.SelectionColor = Color.FromArgb(30, 30, 30);
                rtbChatHistory.SelectionFont = new Font("Segoe UI", 10F);

                rtbChatHistory.Select(timeStart, timeLength);
                rtbChatHistory.SelectionColor = Color.Gray;
                rtbChatHistory.SelectionFont = new Font("Segoe UI", 8F);

                rtbChatHistory.Select(paraStart, paraEnd - paraStart);
                rtbChatHistory.SelectionIndent = 60;
                rtbChatHistory.SelectionRightIndent = 6;
                rtbChatHistory.SelectionAlignment = HorizontalAlignment.Left;
            }

            rtbChatHistory.SelectionStart = rtbChatHistory.Text.Length;
            rtbChatHistory.SelectionLength = 0;
            rtbChatHistory.SelectionBackColor = rtbChatHistory.BackColor;
            rtbChatHistory.SelectionColor = rtbChatHistory.ForeColor;
            rtbChatHistory.SelectionAlignment = HorizontalAlignment.Left;
        }

        private void AppendFileTransferToChat(FileTransfer transfer)
        {
            bool isSentByMe = transfer.SenderId == _currentUser.UserId;
            string timeStamp = transfer.TransferredAt.ToString("HH:mm");

            if (rtbChatHistory.Text.Length > 0)
            {
                rtbChatHistory.AppendText("\n\n");
            }

            string fileInfo = $"📎 {transfer.FileName} ({FormatFileSize(transfer.FileSize)})";

            int paraStart = rtbChatHistory.Text.Length;

            rtbChatHistory.AppendText(fileInfo);
            int infoStart = paraStart;
            int infoLength = fileInfo.Length;

            rtbChatHistory.AppendText("\n");
            int timeStart = rtbChatHistory.Text.Length;
            rtbChatHistory.AppendText($"{timeStamp} - Double-clic pour ouvrir");
            int timeLength = (rtbChatHistory.Text.Length - timeStart);
            rtbChatHistory.AppendText("\n");

            int paraEnd = rtbChatHistory.Text.Length;

            if (isSentByMe)
            {
                rtbChatHistory.Select(infoStart, infoLength);
                rtbChatHistory.SelectionBackColor = Color.FromArgb(0, 132, 255);
                rtbChatHistory.SelectionColor = Color.White;
                rtbChatHistory.SelectionFont = new Font("Segoe UI", 10F, FontStyle.Bold);

                rtbChatHistory.Select(timeStart, timeLength);
                rtbChatHistory.SelectionColor = Color.Gray;
                rtbChatHistory.SelectionFont = new Font("Segoe UI", 8F, FontStyle.Italic);

                rtbChatHistory.Select(paraStart, paraEnd - paraStart);
                rtbChatHistory.SelectionRightIndent = 60;
                rtbChatHistory.SelectionIndent = 6;
                rtbChatHistory.SelectionAlignment = HorizontalAlignment.Right;
            }
            else
            {
                rtbChatHistory.Select(infoStart, infoLength);
                rtbChatHistory.SelectionBackColor = Color.FromArgb(255, 152, 0);
                rtbChatHistory.SelectionColor = Color.White;
                rtbChatHistory.SelectionFont = new Font("Segoe UI", 10F, FontStyle.Bold);

                rtbChatHistory.Select(timeStart, timeLength);
                rtbChatHistory.SelectionColor = Color.Gray;
                rtbChatHistory.SelectionFont = new Font("Segoe UI", 8F, FontStyle.Italic);

                rtbChatHistory.Select(paraStart, paraEnd - paraStart);
                rtbChatHistory.SelectionIndent = 60;
                rtbChatHistory.SelectionRightIndent = 6;
                rtbChatHistory.SelectionAlignment = HorizontalAlignment.Left;
            }

            rtbChatHistory.SelectionStart = rtbChatHistory.Text.Length;
            rtbChatHistory.SelectionLength = 0;
            rtbChatHistory.SelectionBackColor = rtbChatHistory.BackColor;
            rtbChatHistory.SelectionColor = rtbChatHistory.ForeColor;
            rtbChatHistory.SelectionAlignment = HorizontalAlignment.Left;
            rtbChatHistory.ScrollToCaret();
        }

        private string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            double len = bytes;
            int order = 0;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }

        private void BtnSend_Click(object sender, EventArgs e)
        {
            if (_selectedUser == null)
            {
                MessageBox.Show("Veuillez sélectionner un utilisateur.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string messageText = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(messageText))
            {
                return;
            }

            MouchatMessage message = new MouchatMessage
            {
                SenderId = _currentUser.UserId,
                ReceiverId = _selectedUser.UserId,
                MessageContent = messageText,
                SentAt = DateTime.Now
            };

            if (_messageRepository.CreateMessage(message) > 0)
            {
                AppendMessageToChat(message);
                txtMessage.Clear();
                txtMessage.Focus();

                _loggingService.LogCustomAction(_currentUser.UserId, "MESSAGE_SENT",
                    $"Message envoyé à {_selectedUser.FullName}");

                rtbChatHistory.ScrollToCaret();
            }
        }

        private void BtnSendFile_Click(object sender, EventArgs e)
        {
            if (_selectedUser == null)
            {
                MessageBox.Show("Veuillez sélectionner un utilisateur.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Sélectionner un fichier à envoyer";
                openFileDialog.Filter = "Tous les fichiers (*.*)|*.*";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string sourceFilePath = openFileDialog.FileName;
                    string fileName = Path.GetFileName(sourceFilePath);

                    FileTransfer transfer = _fileTransferService.SendFile(_currentUser.UserId, _selectedUser.UserId, sourceFilePath, out string errorMessage);

                    if (transfer != null)
                    {
                        AppendFileTransferToChat(transfer);

                        _loggingService.LogCustomAction(_currentUser.UserId, "FILE_SENT",
                            $"Fichier {fileName} envoyé à {_selectedUser.FullName}");

                        MessageBox.Show($"Fichier {fileName} envoyé avec succès !", "Succès",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show($"Erreur lors du transfert du fichier: {errorMessage}", "Erreur",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void RtbChatHistory_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            int charIndex = rtbChatHistory.GetCharIndexFromPosition(e.Location);
            int lineIndex = rtbChatHistory.GetLineFromCharIndex(charIndex);
            int lineStart = rtbChatHistory.GetFirstCharIndexFromLine(lineIndex);
            int lineEnd = lineIndex < rtbChatHistory.Lines.Length - 1
                ? rtbChatHistory.GetFirstCharIndexFromLine(lineIndex + 1)
                : rtbChatHistory.Text.Length;

            string lineText = rtbChatHistory.Text.Substring(lineStart, lineEnd - lineStart);

            if (lineText.Contains("📎"))
            {
                int fileNameStart = lineText.IndexOf("📎") + 2;
                int fileNameEnd = lineText.IndexOf("(");
                if (fileNameStart > 1 && fileNameEnd > fileNameStart)
                {
                    string fileName = lineText.Substring(fileNameStart, fileNameEnd - fileNameStart).Trim();

                    string baseDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TransferredFiles");
                    string[] possiblePaths = Array.Empty<string>();
                    try
                    {
                        possiblePaths = Directory.GetFiles(baseDir, "*" + fileName, SearchOption.AllDirectories);
                    }
                    catch { }

                    if (possiblePaths.Length > 0)
                    {
                        try
                        {
                            string chosenPath = possiblePaths.OrderByDescending(p => File.GetLastWriteTime(p)).First();
                            Process.Start(new ProcessStartInfo
                            {
                                FileName = chosenPath,
                                UseShellExecute = true
                            });

                            _loggingService.LogCustomAction(_currentUser.UserId, "FILE_OPENED",
                                $"Fichier ouvert: {fileName}");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Impossible d'ouvrir le fichier: {ex.Message}",
                                "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Fichier introuvable.", "Erreur",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void TxtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                BtnSend_Click(sender, e);
            }
        }

        private void CboStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            string status = cboStatus.SelectedIndex switch
            {
                0 => "online",
                1 => "away",
                2 => "busy",
                3 => "invisible",
                _ => "offline"
            };

            _userRepository.UpdateUserStatus(_currentUser.UserId, status, true);
            _loggingService.LogCustomAction(_currentUser.UserId, "STATUS_CHANGE",
                $"Statut changé en {cboStatus.Text}");
        }

        private void RefreshTimer_Tick(object sender, EventArgs e)
        {
            LoadUsers();

            // Rafraîchir automatiquement la conversation active pour voir les nouveaux messages
            if (_selectedUser != null)
            {
                _selectedUser = _userRepository.GetUserById(_selectedUser.UserId);
                string statusText = _selectedUser.IsOnline ? "En ligne" :
                    (_selectedUser.LastSeen.HasValue ? $"Vu pour la dernière fois {_selectedUser.LastSeen.Value:dd/MM/yyyy HH:mm}" : "Hors ligne");
                lblUserStatus.Text = statusText;

                // Sauvegarder la position de défilement actuelle
                int currentScrollPosition = rtbChatHistory.SelectionStart;
                
                // Recharger la conversation pour voir les nouveaux messages
                LoadConversation(_selectedUser);
                
                // Restaurer la position de défilement seulement si l'utilisateur n'est pas en bas
                if (currentScrollPosition < rtbChatHistory.Text.Length - 100)
                {
                    rtbChatHistory.SelectionStart = currentScrollPosition;
                    rtbChatHistory.ScrollToCaret();
                }
            }
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Voulez-vous vraiment vous déconnecter ?", "Déconnexion",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void BtnToggleLogs_Click(object sender, EventArgs e)
        {
            _logsVisible = !_logsVisible;
            panelLogs.Visible = _logsVisible;

            if (_logsVisible)
            {
                btnToggleLogs.Text = "▼ Masquer les logs";
                LoadActivityLogs();
            }
            else
            {
                btnToggleLogs.Text = "▲ Afficher les logs";
            }
        }

        private void BtnRefreshLogs_Click(object sender, EventArgs e)
        {
            LoadActivityLogs();
        }

        private void LoadActivityLogs()
        {
            dgvLogs.Rows.Clear();
            
            var logs = _activityLogRepository.GetUserLogs(_currentUser.UserId, 50);
            
            foreach (var log in logs)
            {
                dgvLogs.Rows.Add(
                    log.LogId,
                    log.CreatedAt.ToString("dd/MM/yyyy HH:mm:ss"),
                    log.Action,
                    log.Description
                );
            }

            // Alternance des couleurs de lignes
            for (int i = 0; i < dgvLogs.Rows.Count; i++)
            {
                if (i % 2 == 0)
                {
                    dgvLogs.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
                }
            }
        }

        private void MainChatForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _refreshTimer?.Stop();
            _userRepository.UpdateUserStatus(_currentUser.UserId, "offline", false);
            _loggingService.LogCustomAction(_currentUser.UserId, "USER_OFFLINE",
                $"{_currentUser.FullName} s'est déconnecté");
        }

        private class UserListItem
        {
            public User User { get; set; }
            public int UnreadCount { get; set; }

            public override string ToString()
            {
                return User.FullName;
            }
        }
    }
}
