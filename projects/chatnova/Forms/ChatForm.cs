using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ChatNova.Helpers;
using ChatNova.Models;
using ChatNova.Services;
using NAudio.Wave; // ✅ NEW: Voice Messages

namespace ChatNova.Forms
{
    public partial class ChatForm : Form
    {
        // ── Services ──────────────────────────────────────────────
        private readonly MessageService     _messageService;
        private readonly ChatService        _chatService;
        private readonly ContactService     _contactService;
        private readonly NotificationService _notificationService;
        private readonly AuthService        _authService;      // NEW: features 1,2,5
        private readonly NotesService       _notesService;     // NEW: feature 6

        // ── State ─────────────────────────────────────────────────
        private readonly int _currentUserId;
        private System.Drawing.Point _dragStartPoint;
        private int _currentChatId = 0;
        private List<Chat> _userChats = new List<Chat>();

        // ── Polling ───────────────────────────────────────────────
        private readonly Timer _pollTimer;
        private int _lastMessageId = 0;

        // --- NEW: Feature 3 – Message Search ---
        private Timer _searchDebounceTimer;       // NEW
        private bool  _searchPanelVisible = false; // NEW

        // --- NEW: Feature 4 – Pinned Messages ---
        private List<PinnedMessage> _pinnedMessages = new List<PinnedMessage>(); // NEW

        // --- NEW: Feature 5 – Theme ---
        private string _currentTheme = "Dark";     // NEW

        // --- NEW: Feature 7 – Message Reply ---
        private int?   _replyToMessageId = null;   // NEW
        private string _replyPreview     = null;    // NEW

        // ── UI Controls added in code-behind ──────────────────────
        // Feature 1
        // (PictureBox is created inline in BuildProfilePicturePanel)
        // Feature 2
        private Label   _lblBioCounter;    // NEW
        // Feature 3
        private Panel   _pnlSearch;        // NEW
        private TextBox _txtMsgSearch;     // NEW
        private ListBox _lstSearchResults; // NEW
        private Button  _btnClearSearch;   // NEW
        // Feature 4
        private Panel   _pnlPinned;        // NEW
        private Label   _lblPinnedCount;   // NEW
        private Panel   _pnlPinnedList;    // NEW
        // Feature 5
        private Button  _btnThemeToggle;   // NEW
        // Feature 6
        private Dictionary<int, UserNote> _contactNotes = new Dictionary<int, UserNote>(); // NEW
        // Feature 7
        private Panel   _pnlReplyBar;      // NEW
        private Label   _lblReplyPreview;  // NEW

        // ✅ NEW: Feature 9 — Image Messages
        // (no extra fields needed; image path captured per-send)

        // ✅ NEW: Feature 10 — Voice Messages
        private WaveInEvent              _waveIn;          // ✅ NEW
        private WaveFileWriter           _waveWriter;      // ✅ NEW
        private static IWavePlayer       _currentPlayer;   // ✅ NEW — static: only one playback at a time
        private System.Windows.Forms.Timer _recordTimer;   // ✅ NEW
        private int                      _recordSeconds;   // ✅ NEW
        private string                   _pendingVoicePath;// ✅ NEW
        private bool                     _isRecording;     // ✅ NEW
        private Label                    _lblRecordingIndicator; // ✅ NEW
        private Button                   _btnRecord;       // ✅ NEW — record toggle button

        // ── Constructor ───────────────────────────────────────────
        public ChatForm(int currentUserId)
        {
            InitializeComponent();

            _currentUserId       = currentUserId;
            _messageService      = new MessageService();
            _chatService         = new ChatService();
            _contactService      = new ContactService();
            _notificationService = new NotificationService();
            _authService         = new AuthService();  // NEW
            _notesService        = new NotesService(); // NEW

            _pollTimer = new Timer { Interval = 3000 };
            _pollTimer.Tick += PollTimer_Tick;

            // Feature 3: search debounce
            _searchDebounceTimer = new Timer { Interval = 300 };
            _searchDebounceTimer.Tick += SearchDebounce_Tick;
        }

        // =========================================================
        // FORM LOAD
        // =========================================================
        private void ChatForm_Load(object sender, EventArgs e)
        {
            lblCurrentUser.Text = "@" + SessionManager.CurrentUsername;
            txtMessage.Enabled  = false;
            btnSend.Enabled     = false;

            // ✅ NEW: Create media storage directories before any message loading
            try
            {
                Directory.CreateDirectory(Path.Combine(Application.StartupPath, "ChatMedia", "Images"));
                Directory.CreateDirectory(Path.Combine(Application.StartupPath, "ChatMedia", "Voice"));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[ChatForm_Load] Could not create media dirs: " + ex.Message);
            }

            SetupCurrentUserAvatar();
            BuildFeaturePanels();       // Build UI before applying theme

            // Feature 5: load and apply saved theme
            try
            {
                if (ThemeManager.ThemeChangedLocally)
                {
                    _currentTheme = ThemeManager.CurrentTheme;
                    _authService.UpdateThemePreference(_currentUserId, _currentTheme);
                }
                else
                {
                    _currentTheme = _authService.GetThemePreference(_currentUserId);
                }
                ThemeManager.Apply(this, _currentTheme);
                UpdateGunaControlsTheme(_currentTheme);
            }
            catch { _currentTheme = ThemeManager.CurrentTheme; }

            // ✅ NEW: Build media toolbar buttons (after theme is known)
            BuildMediaButtons();

            LoadChatList();
            LoadNotificationCount();

            // Feature 6: clean up expired notes on startup
            try { _notesService.DeleteExpiredNotes(); } catch { }
        }

        // =========================================================
        // BUILD ALL FEATURE PANELS (called once in Load)
        // =========================================================
        private void BuildFeaturePanels()
        {
            BuildThemeToggleButton();   // Feature 5
            BuildProfilePicturePanel(); // Feature 1
            BuildBioPanel();            // Feature 2
            BuildNotePanel();           // Feature 6
            BuildSearchPanel();         // Feature 3
            BuildPinnedPanel();         // Feature 4
            BuildReplyBar();            // Feature 7
            BuildAnalyticsButton();     // Analytics Dashboard
        }

        // =========================================================
        // ANALYTICS DASHBOARD BUTTON
        // =========================================================
        private void BuildAnalyticsButton()
        {
            // Expand footer to fit three buttons (116 → 164 px)
            pnlSidebarFooter.Height = 164;

            var btnAnalytics = new Guna.UI2.WinForms.Guna2Button
            {
                Text             = "📊  Analytics",
                Font             = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor        = System.Drawing.Color.White,
                FillColor        = System.Drawing.Color.FromArgb(79, 142, 247),
                BorderRadius     = 8,
                BorderThickness  = 0,
                Animated         = true,
                Location         = new System.Drawing.Point(10, 108),
                Size             = new System.Drawing.Size(245, 38),
                Name             = "btnAnalytics",
                TabIndex         = 4,
                Cursor           = Cursors.Hand
            };
            btnAnalytics.HoverState.FillColor = System.Drawing.Color.FromArgb(100, 160, 255);
            btnAnalytics.PressedColor         = System.Drawing.Color.FromArgb(55, 110, 220);

            btnAnalytics.Click += (s, e) =>
            {
                try
                {
                    var form = new AnalyticsForm(_currentTheme);
                    form.Show();
                }
                catch (Exception ex)
                {
                    DarkMessageBox.ShowError(this, "Could not open Analytics Dashboard: " + ex.Message);
                }
            };

            pnlSidebarFooter.Controls.Add(btnAnalytics);
        }

        // =========================================================
        // FEATURE 5 — THEME TOGGLE BUTTON
        // =========================================================
        private void BuildThemeToggleButton()
        {
            // Expand header height to make room for two stacked buttons
            pnlSidebarHeader.Height = 104;

            // Shrink the username label so it doesn't collide with the right-side buttons
            if (lblCurrentUser != null)
                lblCurrentUser.Size = new Size(130, 22);

            _btnThemeToggle = new Button
            {
                Text      = _currentTheme == "Dark" ? "☀ Light" : "🌙 Dark",
                Size      = new Size(86, 26),
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                Cursor    = Cursors.Hand,
                BackColor = Color.FromArgb(30, 40, 65),
                ForeColor = Color.FromArgb(180, 200, 240),
                Name      = "btnThemeToggle"
            };
            _btnThemeToggle.FlatAppearance.BorderColor = Color.FromArgb(50, 70, 110);
            _btnThemeToggle.FlatAppearance.BorderSize  = 1;
            _btnThemeToggle.Click += BtnThemeToggle_Click;

            // Row 1: top-right of header
            _btnThemeToggle.Location = new Point(pnlSidebarHeader.Width - 98, 10);
            _btnThemeToggle.Anchor   = AnchorStyles.Top | AnchorStyles.Right;
            pnlSidebarHeader.Controls.Add(_btnThemeToggle);
            _btnThemeToggle.BringToFront();
        }

        private void BtnThemeToggle_Click(object sender, EventArgs e)
        {
            try
            {
                _currentTheme = (_currentTheme == "Dark") ? "Light" : "Dark";
                _btnThemeToggle.Text = _currentTheme == "Dark" ? "☀ Light" : "🌙 Dark";
                ThemeManager.Apply(this, _currentTheme);
                UpdateGunaControlsTheme(_currentTheme);
                _authService.UpdateThemePreference(_currentUserId, _currentTheme);
                
                RefreshChatTiles();
                if (_currentChatId > 0) LoadAllMessages();
            }
            catch (Exception ex)
            {
                DarkMessageBox.ShowError(this, "Could not switch theme: " + ex.Message);
            }
        }

        private void UpdateGunaControlsTheme(string theme)
        {
            var palette = ChatNova.Helpers.ThemeManager.GetColors(theme);
            
            Color inputBack = palette["InputBack"];
            Color inputFore = palette["ForeColor"];
            Color placeholder = palette["MutedText"];

            if (txtSearch != null)
            {
                txtSearch.FillColor = inputBack;
                txtSearch.ForeColor = inputFore;
                txtSearch.PlaceholderForeColor = placeholder;
            }

            if (txtMessage != null)
            {
                txtMessage.FillColor = inputBack;
                txtMessage.ForeColor = inputFore;
                txtMessage.PlaceholderForeColor = placeholder;
            }

            Color accent = palette["AccentColor"];
            
            if (btnSearch != null)
            {
                btnSearch.FillColor = accent;
                btnSearch.ForeColor = palette["ButtonFore"];
            }

            if (btnSend != null)
            {
                btnSend.FillColor = accent;
                btnSend.ForeColor = palette["ButtonFore"];
            }

            if (btnNewGroup != null)
            {
                btnNewGroup.FillColor = Color.FromArgb(0, 150, 100); 
                btnNewGroup.ForeColor = Color.White;
            }

            if (_btnRecord != null)
            {
                _btnRecord.BackColor = palette["SurfaceColor"];
                _btnRecord.ForeColor = theme == "Light" ? Color.FromArgb(40, 40, 40) : accent;
                _btnRecord.FlatAppearance.BorderColor = palette["BorderColor"];
            }
            
            var btnSendImage = pnlInputBar?.Controls["btnSendImage"] as Button;
            if (btnSendImage != null)
            {
                btnSendImage.BackColor = palette["SurfaceColor"];
                btnSendImage.ForeColor = theme == "Light" ? Color.FromArgb(40, 40, 40) : accent;
                btnSendImage.FlatAppearance.BorderColor = palette["BorderColor"];
            }

            if (btnLogout != null)
            {
                if (theme == "Light")
                {
                    btnLogout.FillColor = Color.FromArgb(220, 230, 245);
                    btnLogout.ForeColor = Color.FromArgb(30, 40, 60);
                    btnLogout.HoverState.FillColor = Color.FromArgb(200, 210, 230);
                }
                else
                {
                    btnLogout.FillColor = Color.FromArgb(28, 35, 52);
                    btnLogout.ForeColor = Color.FromArgb(180, 190, 210);
                    btnLogout.HoverState.FillColor = Color.FromArgb(40, 50, 75);
                }
            }

            if (btnBlock != null)
            {
                btnBlock.FillColor = theme == "Light" ? Color.FromArgb(240, 80, 80) : Color.FromArgb(180, 40, 40);
                btnBlock.HoverState.FillColor = theme == "Light" ? Color.FromArgb(255, 100, 100) : Color.FromArgb(220, 60, 60);
                btnBlock.ForeColor = Color.White;
            }

            if (_pnlPinned != null)
            {
                _pnlPinned.BackColor = theme == "Light" ? Color.FromArgb(235, 240, 250) : Color.FromArgb(18, 22, 38);
            }
        }

        // =========================================================
        // FEATURE 1 — PROFILE PICTURE PANEL
        // =========================================================
        private void BuildProfilePicturePanel()
        {
            // Profile picture PictureBox (48x48), overlaid on the avatar area
            var picBox = new PictureBox
            {
                Size      = new Size(48, 48),
                Location  = new Point(10, 14),
                SizeMode  = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent,
                Cursor    = Cursors.Hand,
                Name      = "picProfilePhoto"
            };

            // Load existing profile picture
            LoadProfilePictureIntoBox(picBox, _currentUserId);

            picBox.Click += (s, ev) => OpenProfilePictureDialog(picBox);
            pnlSidebarHeader.Controls.Add(picBox);
            picBox.BringToFront();
        }

        private void LoadProfilePictureIntoBox(PictureBox picBox, int userId)
        {
            try
            {
                byte[] imgBytes = _authService.GetProfilePicture(userId);
                if (imgBytes != null && imgBytes.Length > 0)
                {
                    using (var ms = new MemoryStream(imgBytes))
                        picBox.Image = Image.FromStream(ms);
                }
                // else: no image set — leave transparent (initials avatar shows beneath)
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[ChatForm.LoadProfilePictureIntoBox] " + ex.Message);
            }
        }

        private void OpenProfilePictureDialog(PictureBox picBox)
        {
            try
            {
                using (var dlg = new OpenFileDialog())
                {
                    dlg.Title  = "Select Profile Picture";
                    dlg.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                    if (dlg.ShowDialog(this) != DialogResult.OK) return;

                    // Validate extension
                    string ext = Path.GetExtension(dlg.FileName).ToLowerInvariant();
                    if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".bmp")
                    {
                        DarkMessageBox.ShowError(this,
                            "Unsupported file type. Please select a JPG, PNG, or BMP image.",
                            "Invalid File");
                        return;
                    }

                    // Validate size (max 2 MB)
                    var fileInfo = new FileInfo(dlg.FileName);
                    if (fileInfo.Length > 2 * 1024 * 1024)
                    {
                        DarkMessageBox.ShowError(this,
                            "Image must be smaller than 2 MB.",
                            "File Too Large");
                        return;
                    }

                    byte[] imgBytes = File.ReadAllBytes(dlg.FileName);
                    bool saved = _authService.UpdateProfilePicture(_currentUserId, imgBytes);

                    if (saved)
                    {
                        using (var ms = new MemoryStream(imgBytes))
                            picBox.Image = Image.FromStream(ms);

                        DarkMessageBox.ShowInfo(this, "Profile picture updated!", "Success");
                    }
                    else
                    {
                        DarkMessageBox.ShowError(this, "Failed to save profile picture.");
                    }
                }
            }
            catch (Exception ex)
            {
                DarkMessageBox.ShowError(this, "Error: " + ex.Message);
            }
        }

        // =========================================================
        // FEATURE 2 — USER BIO PANEL
        // =========================================================
        private void BuildBioPanel()
        {
            pnlSidebarHeader.Height = 142; 

            var btnEditBio = new Button
            {
                Text      = "✏️ Bio",
                Location  = new Point(pnlSidebarHeader.Width - 92, 106),
                Anchor    = AnchorStyles.Top | AnchorStyles.Right,
                Size      = new Size(80, 26),
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 7.5f),
                BackColor = Color.FromArgb(22, 27, 36),
                ForeColor = Color.FromArgb(150, 180, 240),
                Cursor    = Cursors.Hand,
                Name      = "btnEditBio"
            };
            btnEditBio.FlatAppearance.BorderSize = 1;
            btnEditBio.FlatAppearance.BorderColor = Color.FromArgb(40, 60, 100);
            btnEditBio.Click += BtnEditBio_Click;
            pnlSidebarHeader.Controls.Add(btnEditBio);
            btnEditBio.BringToFront();

            _lblBioCounter = new Label // repurpose this as lblMyBio
            {
                AutoSize     = false,
                Size         = new Size(pnlSidebarHeader.Width - 110, 18),
                Location     = new Point(10, 110),
                Anchor       = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ForeColor    = Color.FromArgb(107, 122, 153),
                Font         = new Font("Segoe UI", 7.5f),
                BackColor    = Color.Transparent,
                AutoEllipsis = true,
                Name         = "lblMyBio"
            };
            pnlSidebarHeader.Controls.Add(_lblBioCounter);

            RefreshOwnBio();
        }

        private void RefreshOwnBio()
        {
            try
            {
                var profile = _authService.GetUserProfile(_currentUserId);
                if (profile != null && _lblBioCounter != null)
                {
                    _lblBioCounter.Text = string.IsNullOrWhiteSpace(profile.Bio) 
                        ? "No bio set." 
                        : $"Bio: {profile.Bio}";
                }
            }
            catch { }
        }

        private void BtnEditBio_Click(object sender, EventArgs e)
        {
            try
            {
                var profile = _authService.GetUserProfile(_currentUserId);
                string defaultText = profile?.Bio ?? "";

                using (var dlg = new DarkInputDialog("Edit Bio", "Enter your bio (max 150 chars):", defaultText))
                {
                    if (dlg.ShowDialog(this) != DialogResult.OK) return;

                    string newBio = dlg.InputText;
                    if (newBio.Length > 150)
                    {
                        DarkMessageBox.ShowError(this, "Bio must be 150 characters or fewer.", "Too Long");
                        return;
                    }

                    bool saved = _authService.UpdateBio(_currentUserId, newBio);
                    if (saved)
                    {
                        RefreshOwnBio();
                    }
                    else
                    {
                        DarkMessageBox.ShowError(this, "Failed to save bio.");
                    }
                }
            }
            catch (Exception ex)
            {
                DarkMessageBox.ShowError(this, "Error: " + ex.Message);
            }
        }
        // =========================================================
        // FEATURE 6 — NOTES PANEL (your note in profile area)
        // =========================================================
        private void BuildNotePanel()
        {
            var btnNote = new Button
            {
                Text      = "📝 My Note",
                Size      = new Size(80, 26),
                Location  = new Point(pnlSidebarHeader.Width - 92, 76),
                Anchor    = AnchorStyles.Top | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 7.5f),
                BackColor = Color.FromArgb(22, 27, 36),
                ForeColor = Color.FromArgb(150, 180, 240),
                Cursor    = Cursors.Hand,
                Name      = "btnMyNote"
            };
            btnNote.FlatAppearance.BorderSize  = 1;
            btnNote.FlatAppearance.BorderColor = Color.FromArgb(40, 60, 100);
            btnNote.Click += BtnMyNote_Click;
            pnlSidebarHeader.Controls.Add(btnNote);
            btnNote.BringToFront();

            var lblMyNote = new Label
            {
                AutoSize     = false,
                Size         = new Size(pnlSidebarHeader.Width - 110, 18),
                Location     = new Point(10, 80),
                Anchor       = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                ForeColor    = Color.FromArgb(140, 170, 230),
                Font         = new Font("Segoe UI", 7.5f, FontStyle.Italic),
                BackColor    = Color.Transparent,
                AutoEllipsis = true,
                Name         = "lblMyNote"
            };
            pnlSidebarHeader.Controls.Add(lblMyNote);

            RefreshOwnNote(lblMyNote);
        }

        private void RefreshOwnNote(Label lblMyNote)
        {
            try
            {
                var note = _notesService.GetActiveNote(_currentUserId);
                if (note != null && lblMyNote != null)
                    lblMyNote.Text = $"📝 \"{note.NoteText}\" · {note.GetTimeRemaining()}";
                else if (lblMyNote != null)
                    lblMyNote.Text = "";
            }
            catch { }
        }

        private void BtnMyNote_Click(object sender, EventArgs e)
        {
            try
            {
                // If user already has a note, show it in the NoteViewDialog (with delete/likers)
                UserNote existing = null;
                try   { existing = _notesService.GetActiveNoteWithLikes(_currentUserId, _currentUserId); }
                catch { existing = _notesService.GetActiveNote(_currentUserId); }

                if (existing != null)
                {
                    byte[] myPfp = _authService.GetProfilePicture(_currentUserId);
                    using (var dlg = new NoteViewDialog(existing, _currentUserId, _notesService, myPfp))
                    {
                        dlg.ShowDialog(this);
                        var lblMyNote = pnlSidebarHeader.Controls["lblMyNote"] as Label;
                        if (dlg.NoteDeleted)
                        {
                            RefreshOwnNote(lblMyNote);
                            RefreshChatTiles();
                            return;
                        }
                    }
                    // Also let user update the note by clicking again — show input for edit
                    var confirm = DarkMessageBox.ShowConfirm(this, "Want to update your note?", "Update Note");
                    if (confirm != DialogResult.Yes) return;
                }

                // No note (or wants to update) — show input dialog
                string defaultText = existing?.NoteText ?? "";
                using (var dlg = new DarkInputDialog("My Note", "Enter your note (max 60 chars):", defaultText))
                {
                    if (dlg.ShowDialog(this) != DialogResult.OK) return;

                    string noteText = dlg.InputText;
                    if (noteText.Length > 60)
                    {
                        DarkMessageBox.ShowError(this, "Note must be 60 characters or fewer.", "Too Long");
                        return;
                    }

                    bool saved = _notesService.CreateNote(_currentUserId, noteText);
                    if (saved)
                    {
                        DarkMessageBox.ShowInfo(this, "Note saved! It will expire in 24 hours.", "Note Saved");
                        var lblMyNote = pnlSidebarHeader.Controls["lblMyNote"] as Label;
                        RefreshOwnNote(lblMyNote);
                        RefreshChatTiles();
                    }
                    else
                    {
                        DarkMessageBox.ShowError(this, "Failed to save note.");
                    }
                }
            }
            catch (Exception ex)
            {
                DarkMessageBox.ShowError(this, "Error: " + ex.Message);
            }
        }


        // =========================================================
        // FEATURE 3 — MESSAGE SEARCH PANEL
        // =========================================================
        private void BuildSearchPanel()
        {
            _pnlSearch = new Panel
            {
                Height    = 0,   // hidden by default
                Dock      = DockStyle.Top,
                BackColor = Color.FromArgb(18, 22, 35),
                Name      = "pnlMsgSearch",
                Visible   = false
            };

            _txtMsgSearch = new TextBox
            {
                Location    = new Point(10, 10),
                Size        = new Size(260, 28),
                BackColor   = Color.FromArgb(22, 27, 36),
                ForeColor   = Color.FromArgb(107, 122, 153),
                BorderStyle = BorderStyle.FixedSingle,
                Font        = new Font("Segoe UI", 9.5f),
                Text        = "Search messages…",
                Name        = "txtMsgSearch"
            };
            // Placeholder behaviour (PlaceholderText not available in .NET 4.7.2 WinForms)
            _txtMsgSearch.Enter += (s, ev) =>
            {
                if (_txtMsgSearch.ForeColor == Color.FromArgb(107, 122, 153))
                {
                    _txtMsgSearch.Text = "";
                    _txtMsgSearch.ForeColor = Color.FromArgb(215, 222, 240);
                }
            };
            _txtMsgSearch.Leave += (s, ev) =>
            {
                if (string.IsNullOrEmpty(_txtMsgSearch.Text))
                {
                    _txtMsgSearch.Text = "Search messages…";
                    _txtMsgSearch.ForeColor = Color.FromArgb(107, 122, 153);
                }
            };
            _txtMsgSearch.TextChanged += TxtMsgSearch_TextChanged;

            _btnClearSearch = new Button
            {
                Text      = "✕ Clear",
                Location  = new Point(278, 10),
                Size      = new Size(64, 28),
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 8f),
                BackColor = Color.FromArgb(30, 38, 58),
                ForeColor = Color.FromArgb(107, 122, 153),
                Cursor    = Cursors.Hand,
                Name      = "btnClearSearch"
            };
            _btnClearSearch.FlatAppearance.BorderSize = 0;
            _btnClearSearch.Click += BtnClearSearch_Click;

            _lstSearchResults = new ListBox
            {
                Location     = new Point(10, 44),
                Size         = new Size(332, 110),
                BackColor    = Color.FromArgb(15, 18, 28),
                ForeColor    = Color.FromArgb(215, 222, 240),
                BorderStyle  = BorderStyle.None,
                Font         = new Font("Segoe UI", 8.5f),
                DrawMode     = DrawMode.OwnerDrawFixed,
                ItemHeight   = 34,
                Name         = "lstSearchResults",
                Visible      = false
            };
            _lstSearchResults.DrawItem    += LstSearchResults_DrawItem;
            _lstSearchResults.DoubleClick += LstSearchResults_DoubleClick;

            _pnlSearch.Controls.Add(_txtMsgSearch);
            _pnlSearch.Controls.Add(_btnClearSearch);
            _pnlSearch.Controls.Add(_lstSearchResults);

            // Insert search panel below conversation header inside chat area
            if (pnlMessages != null && pnlMessages.Parent != null)
            {
                pnlMessages.Parent.Controls.Add(_pnlSearch);
                _pnlSearch.BringToFront();
            }
        }

        private List<IMessage> _searchResults = new List<IMessage>();

        private void TxtMsgSearch_TextChanged(object sender, EventArgs e)
        {
            _searchDebounceTimer.Stop();
            _searchDebounceTimer.Start();
        }

        private void SearchDebounce_Tick(object sender, EventArgs e)
        {
            _searchDebounceTimer.Stop();
            PerformMessageSearch();
        }

        private void PerformMessageSearch()
        {
            if (_currentChatId <= 0) return;

            // Ignore placeholder text
            string keyword = (_txtMsgSearch?.ForeColor == Color.FromArgb(107, 122, 153))
                ? ""
                : (_txtMsgSearch?.Text?.Trim() ?? "");

            if (string.IsNullOrEmpty(keyword))
            {
                _lstSearchResults.Visible = false;
                _pnlSearch.Height = 50;
                return;
            }

            try
            {
                _searchResults = _messageService.SearchMessages(_currentChatId, keyword);
                _lstSearchResults.Items.Clear();

                if (_searchResults.Count == 0)
                {
                    _lstSearchResults.Items.Add("No results for: " + keyword);
                }
                else
                {
                    foreach (var msg in _searchResults)
                    {
                        string preview = msg.MessageText ?? "";
                        if (preview.Length > 60) preview = preview.Substring(0, 60) + "…";
                        _lstSearchResults.Items.Add($"@{msg.SenderName}: {preview}");
                    }
                }

                _lstSearchResults.Visible = true;
                _pnlSearch.Height = 160;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[ChatForm.PerformMessageSearch] " + ex.Message);
            }
        }

        private void LstSearchResults_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            e.DrawBackground();

            Color bg   = (e.State & DrawItemState.Selected) != 0
                ? Color.FromArgb(30, 50, 90)
                : Color.FromArgb(15, 18, 28);
            e.Graphics.FillRectangle(new SolidBrush(bg), e.Bounds);

            string text = _lstSearchResults.Items[e.Index].ToString();
            TextRenderer.DrawText(e.Graphics, text,
                new Font("Segoe UI", 8.5f),
                new Rectangle(e.Bounds.X + 8, e.Bounds.Y + 2, e.Bounds.Width - 16, e.Bounds.Height),
                Color.FromArgb(215, 222, 240),
                TextFormatFlags.WordEllipsis | TextFormatFlags.VerticalCenter);
        }

        private void LstSearchResults_DoubleClick(object sender, EventArgs e)
        {
            int idx = _lstSearchResults.SelectedIndex;
            if (idx < 0 || idx >= _searchResults.Count) return;

            var msg = _searchResults[idx];
            ScrollToMessage(msg.MessageId);
        }

        private void BtnClearSearch_Click(object sender, EventArgs e)
        {
            _txtMsgSearch.Clear();
            _lstSearchResults.Items.Clear();
            _lstSearchResults.Visible = false;
            _pnlSearch.Height = 50;
        }

        /// <summary>
        /// Toggles the search panel visibility.
        /// Called by a search keyboard shortcut or button press.
        /// </summary>
        private void ToggleSearchPanel()
        {
            _searchPanelVisible = !_searchPanelVisible;
            _pnlSearch.Visible  = _searchPanelVisible;
            _pnlSearch.Height   = _searchPanelVisible ? 50 : 0;
            if (_searchPanelVisible) _txtMsgSearch?.Focus();
            else BtnClearSearch_Click(null, EventArgs.Empty);
        }

        private void ScrollToMessage(int messageId)
        {
            foreach (Control wrapper in pnlMessages.Controls)
            {
                foreach (Control bubble in wrapper.Controls)
                {
                    if (bubble.Tag is int tagId && tagId == messageId)
                    {
                        // Highlight the bubble briefly
                        Color orig = bubble.BackColor;
                        bubble.BackColor = Color.FromArgb(60, 100, 180);
                        var hl = new Timer { Interval = 1200 };
                        hl.Tick += (s, ev) => { bubble.BackColor = orig; hl.Stop(); hl.Dispose(); };
                        hl.Start();

                        pnlMessages.AutoScrollPosition =
                            new Point(0, wrapper.Top - pnlMessages.Height / 2);
                        return;
                    }
                }
            }
        }

        // =========================================================
        // FEATURE 4 — PINNED MESSAGES PANEL
        // =========================================================
        private void BuildPinnedPanel()
        {
            _pnlPinned = new Panel
            {
                Height    = 0,
                Dock      = DockStyle.Top,
                BackColor = Color.FromArgb(18, 22, 38),
                Name      = "pnlPinned",
                Visible   = false
            };

            _lblPinnedCount = new Label
            {
                Text      = "📌 0 pinned",
                Location  = new Point(10, 8),
                Size      = new Size(200, 20),
                ForeColor = Color.FromArgb(130, 170, 240),
                Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                BackColor = Color.Transparent,
                Name      = "lblPinnedCount",
                Cursor    = Cursors.Hand
            };
            _lblPinnedCount.Click += (s, ev) => TogglePinnedPanel();

            _pnlPinnedList = new Panel
            {
                Location  = new Point(0, 32),
                Size      = new Size(600, 0),
                BackColor = Color.Transparent,
                AutoScroll = false,
                Name      = "pnlPinnedList"
            };

            _pnlPinned.Controls.Add(_lblPinnedCount);
            _pnlPinned.Controls.Add(_pnlPinnedList);

            if (pnlMessages != null && pnlMessages.Parent != null)
            {
                pnlMessages.Parent.Controls.Add(_pnlPinned);
                _pnlPinned.BringToFront();
            }
        }

        private void LoadPinnedMessages()
        {
            if (_currentChatId <= 0 || _pnlPinned == null) return;

            try
            {
                _pinnedMessages = _messageService.GetPinnedMessages(_currentChatId);
                int count = _pinnedMessages?.Count ?? 0;

                if (_lblPinnedCount != null)
                    _lblPinnedCount.Text = $"📌 {count} pinned";

                if (count > 0)
                {
                    _pnlPinned.Visible = true;
                    _pnlPinned.Height  = 32; // collapsed — show just the count
                }
                else
                {
                    _pnlPinned.Visible = false;
                    _pnlPinnedVisible  = false;
                }

                RefreshPinnedList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[ChatForm.LoadPinnedMessages] " + ex.Message);
            }
        }

        private bool _pnlPinnedVisible = false;

        private void TogglePinnedPanel()
        {
            _pnlPinnedVisible = !_pnlPinnedVisible;

            if (_pnlPinnedVisible)
            {
                RefreshPinnedList();
                int itemH = Math.Min(_pinnedMessages.Count, 3) * 36;
                _pnlPinnedList.Height = itemH;
                _pnlPinned.Height    = 32 + itemH;
            }
            else
            {
                _pnlPinned.Height = 32;
            }
        }

        private void RefreshPinnedList()
        {
            if (_pnlPinnedList == null) return;
            _pnlPinnedList.Controls.Clear();

            if (_pinnedMessages == null) return;

            var palette = ChatNova.Helpers.ThemeManager.GetColors(_currentTheme);
            int y = 0;
            foreach (var pm in _pinnedMessages)
            {
                var lbl = new Label
                {
                    Text         = $"📌 {pm.MessagePreview}",
                    Location     = new Point(10, y),
                    Size         = new Size(_pnlPinnedList.Width - 60, 30),
                    ForeColor    = palette["ForeColor"],
                    Font         = new Font("Segoe UI", 8.5f),
                    BackColor    = Color.Transparent,
                    AutoEllipsis = true,
                    Cursor       = Cursors.Hand,
                    Tag          = pm.MessageId
                };
                lbl.Click += (s, ev) => ScrollToMessage((int)((Label)s).Tag);

                // Unpin button
                var btnUnpin = new Button
                {
                    Text      = "✕",
                    Location  = new Point(_pnlPinnedList.Width - 44, y + 6),
                    Size      = new Size(20, 18),
                    FlatStyle = FlatStyle.Flat,
                    Font      = new Font("Segoe UI", 7f),
                    ForeColor = palette["MutedText"],
                    BackColor = Color.Transparent,
                    Cursor    = Cursors.Hand,
                    Tag       = pm.PinnedId
                };
                btnUnpin.FlatAppearance.BorderSize = 0;
                int capturedPinnedId = pm.PinnedId;
                btnUnpin.Click += (s, ev) =>
                {
                    try
                    {
                        _messageService.UnpinMessage(capturedPinnedId);
                        LoadPinnedMessages();
                    }
                    catch (Exception ex)
                    {
                        DarkMessageBox.ShowError(this, "Error unpinning: " + ex.Message);
                    }
                };

                _pnlPinnedList.Controls.Add(lbl);
                _pnlPinnedList.Controls.Add(btnUnpin);
                y += 36;
            }
        }

        // =========================================================
        // FEATURE 7 — REPLY BAR
        // =========================================================
        private void BuildReplyBar()
        {
            _pnlReplyBar = new Panel
            {
                Height    = 0,
                BackColor = Color.FromArgb(18, 25, 42),
                Visible   = false,
                Name      = "pnlReplyBar"
            };

            _lblReplyPreview = new Label
            {
                AutoSize  = false,
                Size      = new Size(400, 36),
                Location  = new Point(10, 6),
                ForeColor = Color.FromArgb(140, 170, 220),
                Font      = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                BackColor = Color.Transparent,
                AutoEllipsis = true,
                Name      = "lblReplyPreview"
            };

            var btnCancelReply = new Button
            {
                Text      = "✕",
                Size      = new Size(24, 24),
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(107, 122, 153),
                BackColor = Color.Transparent,
                Cursor    = Cursors.Hand,
                Name      = "btnCancelReply"
            };
            btnCancelReply.FlatAppearance.BorderSize = 0;
            btnCancelReply.Click += (s, ev) => CancelReply();

            // Anchor the cancel button to the right
            btnCancelReply.Location = new Point(420, 10);
            btnCancelReply.Anchor   = AnchorStyles.Right | AnchorStyles.Top;

            _pnlReplyBar.Controls.Add(_lblReplyPreview);
            _pnlReplyBar.Controls.Add(btnCancelReply);

            // Insert above txtMessage — requires finding the right parent
            if (txtMessage?.Parent != null)
            {
                var msgParent = txtMessage.Parent;
                msgParent.Controls.Add(_pnlReplyBar);
                _pnlReplyBar.Dock   = DockStyle.None;
                _pnlReplyBar.Width  = msgParent.Width;
                _pnlReplyBar.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
                _pnlReplyBar.Top    = txtMessage.Top - 48;
                _pnlReplyBar.BringToFront();
            }
        }

        private void ShowReplyBar(int messageId, string senderName, string previewText)
        {
            _replyToMessageId = messageId;
            _replyPreview     = previewText;

            string preview = previewText ?? "";
            if (preview.Length > 80) preview = preview.Substring(0, 80) + "…";

            if (_lblReplyPreview != null)
                _lblReplyPreview.Text = $"↩ Replying to @{senderName}: {preview}";

            if (_pnlReplyBar != null)
            {
                _pnlReplyBar.Height  = 48;
                _pnlReplyBar.Visible = true;
            }

            txtMessage?.Focus();
        }

        private void CancelReply()
        {
            _replyToMessageId = null;
            _replyPreview     = null;

            if (_lblReplyPreview != null) _lblReplyPreview.Text = "";
            if (_pnlReplyBar != null)
            {
                _pnlReplyBar.Visible = false;
                _pnlReplyBar.Height  = 0;
            }
        }

        // =========================================================
        // LOAD CHAT LIST INTO lstConversations
        // =========================================================
        private void LoadChatList()
        {
            try
            {
                _userChats = _chatService.GetUserChats(_currentUserId);
                lstConversations.Items.Clear();

                foreach (var chat in _userChats)
                {
                    string preview = chat.GetMessagePreview();
                    string badge = chat.UnreadCount > 0
                                        ? $" ({chat.UnreadCount})"
                                        : "";
                    string display = $"{chat.GetDisplayName()}{badge}\n{preview}";
                    lstConversations.Items.Add(display);
                }
                RefreshChatTiles();
            }
            catch (Exception ex)
            {
                DarkMessageBox.ShowError(this, "Error loading chats: " + ex.Message);
            }
        }

        // =========================================================
        // CHAT SELECTED
        // =========================================================
        private void lstConversations_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstConversations.SelectedIndex < 0) return;

            _pollTimer.Stop();

            var selectedChat = _userChats[lstConversations.SelectedIndex];
            _currentChatId = selectedChat.ChatId;
            lblContactName.Text   = selectedChat.GetDisplayName();
            if (selectedChat.IsGroup())
            {
                lblContactStatus.Text = $"Group · {selectedChat.GetDisplayName()}";
            }
            else
            {
                lblContactStatus.Text = string.IsNullOrWhiteSpace(selectedChat.OtherPersonBio) 
                    ? "Private Chat" 
                    : $"Bio: {selectedChat.OtherPersonBio}";
            }

            if (selectedChat.IsGroup())
            {
                btnBlock.Visible = false;
                btnLeaveGroup.Visible = true;
                btnAddMembers.Visible = selectedChat.CreatedBy == _currentUserId;
                txtMessage.Enabled = true;
                btnSend.Enabled    = true;
            }
            else
            {
                btnBlock.Visible = true;
                btnLeaveGroup.Visible = false;
                btnAddMembers.Visible = false;

                int otherUserId = GetOtherUserId();
                bool isBlocked = otherUserId > 0 && _contactService.IsBlocked(_currentUserId, otherUserId);
                btnBlock.Text = isBlocked ? "Unblock" : "Block";
                txtMessage.Enabled = !isBlocked;
                btnSend.Enabled    = !isBlocked;
            }

            // Cancel any pending reply when switching chats
            CancelReply();

            // Clear search
            if (_txtMsgSearch != null)
            {
                if (_txtMsgSearch.ForeColor != Color.FromArgb(107, 122, 153))
                    _txtMsgSearch.Clear();
            }
            if (_lstSearchResults != null) _lstSearchResults.Items.Clear();

            LoadAllMessages();
            LoadPinnedMessages();   // Feature 4
            _pollTimer.Start();
        }

        // =========================================================
        // LOAD ALL MESSAGES FOR SELECTED CHAT
        // =========================================================
        private void LoadAllMessages()
        {
            try
            {
                pnlMessages.Controls.Clear();
                _pollTimer.Stop();
                _lastMessageId = 0;

                var messages = _messageService.GetMessages(_currentChatId);

                foreach (var msg in messages)
                    AddMessageBubble(msg);
                if (messages.Count > 0)
                _lastMessageId = messages[messages.Count - 1].MessageId;

                // Mark all as Seen
                foreach (var msg in messages)
                {
                    if (!msg.IsMyMessage)
                        _messageService.UpdateMessageStatus(
                            msg.MessageId, _currentUserId,
                            IMessageStatus.STATUS_SEEN);
                }

                ScrollToBottom();
                LoadChatList(); // refresh unread counts
            }
            catch (Exception ex)
            {
                DarkMessageBox.ShowError(this, "Error loading messages: " + ex.Message);
            }
        }

        // =========================================================
        // SEND MESSAGE (updated to use SendMessageWithReply)
        // =========================================================
        private void btnSend_Click(object sender, EventArgs e)
        {
            string plainText = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(plainText)) return;

            if (_currentChatId <= 0)
            {
                DarkMessageBox.ShowInfo(this, "Please select a chat first.");
                return;
            }

            try
            {
                // Check if blocked before sending
                if (_contactService.IsBlocked(_currentUserId, GetOtherUserId()))
                {
                    DarkMessageBox.ShowInfo(this,
                        "You have blocked this user. Unblock to send messages.",
                        "Blocked");
                    return;
                }

                // Feature 7: use SendMessageWithReply (handles both plain and reply)
                bool sent = _messageService.SendMessageWithReply(
                                _currentChatId, _currentUserId, plainText, _replyToMessageId);

                if (sent)
                {
                    CancelReply(); // clear reply bar
                    _lastMessageId = 0;
                    LoadAllMessages();
                    txtMessage.Clear();
                    txtMessage.Focus();

                    // Notify other participants
                    var participantIds = _chatService.GetChatParticipantIds(_currentChatId);
                    foreach (var pid in participantIds)
                    {
                        if (pid != _currentUserId)
                        {
                            _notificationService.CreateNotification(
                                pid,
                                "New Message",
                                $"@{SessionManager.CurrentUsername}: {plainText.Substring(0, Math.Min(50, plainText.Length))}..."
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                DarkMessageBox.ShowError(this, "Failed to send: " + ex.Message);
            }
        }

        // =========================================================
        // ENTER KEY SENDS
        // =========================================================
        private void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                btnSend_Click(sender, e);
            }
            // Feature 3: Ctrl+F to open search
            if (e.Control && e.KeyCode == Keys.F)
            {
                e.SuppressKeyPress = true;
                ToggleSearchPanel();
            }
        }

        // =========================================================
        // POLL FOR NEW MESSAGES EVERY 3s
        // =========================================================
        private void PollTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                var messages = _messageService.GetMessages(_currentChatId);
                bool hasNew = false;

                foreach (var msg in messages)
                {
                    if (msg.MessageId > _lastMessageId)
                    {
                            AddMessageBubble(msg);
                            hasNew = true;
                        
                        _lastMessageId = msg.MessageId;
                        // Mark as Seen immediately
                        if (!msg.IsMyMessage)
                            _messageService.UpdateMessageStatus(
                                msg.MessageId, _currentUserId,
                                IMessageStatus.STATUS_SEEN);
                    }
                }

                if (hasNew)
                {
                    ScrollToBottom();
                    LoadChatList();
                    LoadNotificationCount();
                }
            }
            catch { /* silent — polling should never crash app */ }
        }

        // =========================================================
        // SEARCH USERS / CHATS
        // =========================================================
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string term = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(term)||term =="Search users...")
            {
                LoadChatList();
                return;
            }

            try
            {
                // Search contacts by username/email/phone
                var results = _contactService.SearchUsers(term);

                if (results.Count == 0)
                {
                    DarkMessageBox.ShowInfo(this, "No users found for: " + term);
                    return;
                }

                var menu = new ContextMenuStrip();
                menu.Renderer = new DarkMenuRenderer();
                menu.ShowImageMargin = false;
                foreach (var user in results)
                {
                    var u = user; // capture for lambda
                    menu.Items.Add(
                        $"@{u.Username} ({u.Email ?? u.PhoneNumber})",
                        null,
                        (s, ev) => StartOrOpenChat(u)
                    );
                }
                menu.Show(btnSearch, new Point(0, btnSearch.Height));
            }
            catch (Exception ex)
            {
                DarkMessageBox.ShowError(this, "Search error: " + ex.Message);
            }
        }

        // =========================================================
        // START OR OPEN PRIVATE CHAT WITH USER
        // =========================================================
        private void StartOrOpenChat(IUser user)
        {
            try
            {
                int chatId = _chatService.CreatePrivateChat(_currentUserId, user.UserId);
                LoadChatList();

                // Select that chat in the list
                for (int i = 0; i < _userChats.Count; i++)
                {
                    if (_userChats[i].ChatId == chatId)
                    {
                        lstConversations.SelectedIndex = i;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                DarkMessageBox.ShowError(this, "Could not open chat: " + ex.Message);
            }
        }

        // =========================================================
        // NEW GROUP CHAT BUTTON
        // =========================================================
        private void btnNewGroup_Click(object sender, EventArgs e)
        {
            try
            {
                var contacts = _contactService.GetContacts(_currentUserId);
                
                var memberIds = new List<int>();
                
                using (var dlg = new SelectContactsDialog("Select Group Members", contacts, null, _currentTheme))
                {
                    if (dlg.ShowDialog(this) == DialogResult.OK)
                    {
                        memberIds = dlg.SelectedUserIds;
                    }
                    else
                    {
                        return; // User cancelled
                    }
                }

                string groupName = string.Empty;
                using (var dlg = new DarkInputDialog("New Group", "Enter group name:"))
                {
                    if (dlg.ShowDialog(this) != DialogResult.OK) return;
                    groupName = dlg.InputText;
                }

                if (string.IsNullOrWhiteSpace(groupName)) return;

                int chatId = _chatService.CreateGroupChat(
                    groupName, null, _currentUserId, memberIds);

                DarkMessageBox.ShowInfo(this, $"Group '{groupName}' created!", "Success");
                LoadChatList();
            }
            catch (Exception ex)
            {
                DarkMessageBox.ShowError(this, "Error creating group: " + ex.Message);
            }
        }

        // =========================================================
        // BLOCK / UNBLOCK CURRENT CHAT USER
        // =========================================================
        private void btnBlock_Click(object sender, EventArgs e)
        {
            if (_currentChatId <= 0) return;

            int otherUserId = GetOtherUserId();
            if (otherUserId <= 0) return;

            try
            {
                bool isBlocked = _contactService.IsBlocked(_currentUserId, otherUserId);

                if (isBlocked)
                {
                    _contactService.UnblockUser(_currentUserId, otherUserId);
                    DarkMessageBox.ShowInfo(this, "User unblocked.", "Unblocked");
                    btnBlock.Text = "Block";
                    txtMessage.Enabled = true;
                    btnSend.Enabled    = true;
                }
                else
                {
                    var confirm = DarkMessageBox.ShowConfirm(this, "Block this user?", "Block");

                    if (confirm == DialogResult.Yes)
                    {
                        _contactService.BlockUser(_currentUserId, otherUserId);
                        DarkMessageBox.ShowInfo(this, "User blocked.", "Blocked");
                        btnBlock.Text = "Unblock";
                        txtMessage.Enabled = false;
                        btnSend.Enabled    = false;
                    }
                }
            }
            catch (Exception ex)
            {
                DarkMessageBox.ShowError(this, "Error: " + ex.Message);
            }
        }

        // =========================================================
        // LEAVE GROUP
        // =========================================================
        private void btnLeaveGroup_Click(object sender, EventArgs e)
        {
            if (_currentChatId <= 0) return;

            var confirm = DarkMessageBox.ShowConfirm(this, "Are you sure you want to leave this group?", "Leave Group");
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _chatService.RemoveParticipant(_currentChatId, _currentUserId);
                    _currentChatId = 0;
                    pnlMessages.Controls.Clear();
                    lblContactName.Text = "";
                    lblContactStatus.Text = "";
                    txtMessage.Enabled = false;
                    btnSend.Enabled = false;
                    btnBlock.Visible = false;
                    btnLeaveGroup.Visible = false;
                    btnAddMembers.Visible = false;
                    LoadChatList();
                }
                catch (Exception ex)
                {
                    DarkMessageBox.ShowError(this, "Error leaving group: " + ex.Message);
                }
            }
        }

        // =========================================================
        // ADD MEMBERS TO GROUP
        // =========================================================
        private void btnAddMembers_Click(object sender, EventArgs e)
        {
            if (_currentChatId <= 0) return;

            try
            {
                var contacts = _contactService.GetContacts(_currentUserId);
                var existingMembers = _chatService.GetChatParticipantIds(_currentChatId);
                
                using (var dlg = new SelectContactsDialog("Add Members", contacts, existingMembers, _currentTheme))
                {
                    if (dlg.ShowDialog(this) == DialogResult.OK)
                    {
                        if (dlg.SelectedUserIds.Count > 0)
                        {
                            foreach (int memberId in dlg.SelectedUserIds)
                            {
                                _chatService.AddParticipant(_currentChatId, memberId);
                            }
                            DarkMessageBox.ShowInfo(this, "Members added successfully!", "Success");
                        }
                        else
                        {
                            DarkMessageBox.ShowInfo(this, "No new members were added. The selected users are already in the group.", "Info");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                DarkMessageBox.ShowError(this, "Error adding members: " + ex.Message);
            }
        }

        // =========================================================
        // DELETE MESSAGE (right-click context menu)
        // =========================================================
        private void DeleteMessage_Click(object sender, EventArgs e, int messageId)
        {
            var confirm = DarkMessageBox.ShowConfirm(this, "Delete this message?", "Delete");

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _messageService.DeleteMessage(messageId, _currentUserId);
                    LoadAllMessages();
                }
                catch (Exception ex)
                {
                    DarkMessageBox.ShowError(this, "Error deleting: " + ex.Message);
                }
            }
        }

        // =========================================================
        // TOGGLE REACTION (right-click context menu)
        // =========================================================
        private void HandleReaction(int messageId, string reactionType)
        {
            try
            {
                _messageService.ToggleReaction(messageId, _currentUserId, reactionType);
                LoadAllMessages();
            }
            catch (Exception ex)
            {
                DarkMessageBox.ShowError(this, "Error adding reaction: " + ex.Message);
            }
        }

        // =========================================================
        // NOTIFICATIONS COUNT
        // =========================================================
        private void LoadNotificationCount()
        {
            try
            {
                int count = _notificationService.GetUnreadCount(_currentUserId);
                lblCurrentUser.Text = $"@{SessionManager.CurrentUsername}" +
                    (count > 0 ? $"  🔔 {count}" : "");
            }
            catch { }
        }

        // =========================================================
        // LOGOUT
        // =========================================================
        private void btnLogout_Click(object sender, EventArgs e)
        {
            _pollTimer.Stop();

            var confirm = DarkMessageBox.ShowConfirm(this,
                "Are you sure you want to logout?", "Logout");

            if (confirm == DialogResult.Yes)
            {
                SessionManager.Logout();
                new LoginForm().Show();
                this.Close();
            }
        }

        // =========================================================
        // BUILD MESSAGE BUBBLE — dark-theme rounded style
        // Updated for Feature 7 (reply blocks)
        // =========================================================
        private void AddMessageBubble(IMessage msg)
        {
            // ✅ NEW: Deleted messages show the standard soft-delete bubble first,
            //        regardless of type. Then dispatch media types before text render.
            var palette0 = ChatNova.Helpers.ThemeManager.GetColors(_currentTheme);

            if (!msg.IsDeleted)
            {
                if (msg.IsImageMessage)
                {
                    BuildImageBubble(msg, palette0);
                    return;
                }
                if (msg.IsVoiceMessage)
                {
                    BuildVoiceBubble(msg, palette0);
                    return;
                }
            }

            const int MAX_WIDTH  = 420;
            const int PAD_HORZ   = 24;
            const int PAD_VERT   = 18;
            const int TIME_H     = 20;

            bool isMe      = msg.IsMyMessage;
            bool isDeleted = msg.IsDeleted;

            var palette = ChatNova.Helpers.ThemeManager.GetColors(_currentTheme);
            bool isLight = _currentTheme == "Light";

            Color bubbleColor = isMe
                ? palette["AccentColor"]
                : (isLight ? Color.FromArgb(235, 240, 250) : Color.FromArgb(24,  32,  52));
            Color textColor   = isMe ? Color.White : palette["ForeColor"];
            Color timeColor   = isMe ? Color.FromArgb(160, 195, 255)
                                     : palette["MutedText"];

            string msgText  = isDeleted ? "🚫  This message was deleted" : msg.MessageText;
            string timeText = msg.GetFormattedTime()
                            + (msg.IsEdited() ? "  ✏" : "")
                            + "  " + GetStatusIcon(msg.MessageId);

            var msgFont  = new Font("Segoe UI", 10f);
            var timeFont = new Font("Segoe UI", 7.5f);

            // --- Feature 7: Reply block dimensions ---
            bool hasReply = msg.ReplyToMessageId.HasValue;
            int replyBlockH = 0;
            string replyText = "";
            string replySender = "";

            if (hasReply)
            {
                replySender = msg.ReplyPreviewSender ?? "Unknown";
                replyText   = msg.ReplyPreviewText   ?? "[Message deleted]";
                if (replyText.Length > 60) replyText = replyText.Substring(0, 60) + "…";
                replyBlockH = 42;
            }

            var msgSize  = TextRenderer.MeasureText(msgText, msgFont,
                               new Size(MAX_WIDTH, 10000), TextFormatFlags.WordBreak);
            var timeSize = TextRenderer.MeasureText(timeText, timeFont);

            int innerW = Math.Max(
                Math.Min(msgSize.Width + 4, MAX_WIDTH),
                Math.Max(timeSize.Width + 20, 80));
            int totalW = innerW + PAD_HORZ;

            bool hasSender = !isMe && !string.IsNullOrEmpty(msg.SenderName);
            int  senderH   = hasSender ? 18 : 0;
            
            // Reactions height
            int rxH = 0;
            string rxDisplay = "";
            if (msg.Reactions != null && msg.Reactions.Count > 0)
            {
                var grouped = msg.Reactions.GroupBy(r => r.ReactionType)
                                           .Select(g => $"{g.Key} {g.Count()}");
                rxDisplay = string.Join("  ", grouped);
                rxH = 22;
            }

            int totalH = PAD_VERT + replyBlockH + senderH + msgSize.Height + 4 + TIME_H + rxH;

            // ── Bubble panel (rounded Region) ────────────────────────────────
            var bubble = new Panel
            {
                Size      = new Size(totalW, totalH),
                BackColor = bubbleColor,
                Tag       = msg.MessageId
            };
            using (var path = CreateRoundedPath(
                       new Rectangle(0, 0, totalW, totalH), 12))
                bubble.Region = new Region(path);

            int y = 9;

            // --- Feature 7: Reply quoted block ---
            if (hasReply)
            {
                var pnlReplyBlock = new Panel
                {
                    Location  = new Point(8, y),
                    Size      = new Size(innerW + 8, replyBlockH - 4),
                    BackColor = isLight 
                                ? (isMe ? Color.FromArgb(80, 130, 230) : Color.FromArgb(220, 230, 245)) 
                                : Color.FromArgb(isMe ? 30 : 15, isMe ? 70 : 22, isMe ? 170 : 45),
                    Name      = "pnlReplyBlock"
                };
                using (var rPath = CreateRoundedPath(
                    new Rectangle(0, 0, pnlReplyBlock.Width, pnlReplyBlock.Height), 6))
                    pnlReplyBlock.Region = new Region(rPath);

                var lblReplySender = new Label
                {
                    Text      = "↩ @" + replySender,
                    Location  = new Point(6, 2),
                    Size      = new Size(innerW, 16),
                    ForeColor = isLight ? (isMe ? Color.FromArgb(220, 240, 255) : Color.FromArgb(80, 120, 200))
                                        : Color.FromArgb(130, 180, 255),
                    Font      = new Font("Segoe UI", 7.5f, FontStyle.Bold),
                    BackColor = Color.Transparent
                };

                var lblReplyText = new Label
                {
                    Text         = replyText,
                    Location     = new Point(6, 18),
                    Size         = new Size(innerW, 18),
                    ForeColor    = isLight ? (isMe ? Color.FromArgb(240, 250, 255) : Color.FromArgb(100, 120, 150))
                                        : Color.FromArgb(170, 190, 220),
                    Font         = new Font("Segoe UI", 8f),
                    BackColor    = Color.Transparent,
                    AutoEllipsis = true
                };

                pnlReplyBlock.Controls.Add(lblReplySender);
                pnlReplyBlock.Controls.Add(lblReplyText);
                bubble.Controls.Add(pnlReplyBlock);
                y += replyBlockH;
            }

            if (hasSender)
            {
                var lblSender = new Label
                {
                    Text      = "@" + msg.SenderName,
                    Location  = new Point(12, y),
                    Size      = new Size(innerW, senderH),
                    ForeColor = GetAvatarColor(msg.SenderName),
                    Font      = new Font("Segoe UI", 8f, FontStyle.Bold),
                    BackColor = bubbleColor
                };
                bubble.Controls.Add(lblSender);
                y += senderH + 2;
            }

            var lblText = new Label
            {
                Text      = msgText,
                Location  = new Point(12, y),
                Size      = new Size(innerW, msgSize.Height),
                ForeColor = textColor,
                BackColor = bubbleColor,
                Font      = msgFont,
                Cursor    = isMe && !isDeleted ? Cursors.Hand : Cursors.Default
            };
            bubble.Controls.Add(lblText);
            y += msgSize.Height + 4;

            var lblTime = new Label
            {
                Text      = timeText,
                Location  = new Point(12, y),
                Size      = new Size(innerW, TIME_H),
                ForeColor = timeColor,
                BackColor = bubbleColor,
                Font      = timeFont
            };
            bubble.Controls.Add(lblTime);
            y += TIME_H;

            if (rxH > 0)
            {
                var lblRx = new Label
                {
                    Text      = rxDisplay,
                    Location  = new Point(12, y),
                    Size      = new Size(innerW, rxH),
                    ForeColor = timeColor,
                    BackColor = bubbleColor,
                    Font      = new Font("Segoe UI", 9f),
                    TextAlign = ContentAlignment.BottomLeft
                };
                bubble.Controls.Add(lblRx);
                y += rxH;
            }

            // Context Menu for Reactions & Actions (including Pin and Reply)
            var ctx = new ContextMenuStrip();
            ctx.Renderer = new DarkMenuRenderer();
            ctx.ShowImageMargin = false;
            
            int msgIdContext = msg.MessageId;
            
            if (!isDeleted)
            {
                var pnlEmojis = new FlowLayoutPanel
                {
                    FlowDirection = FlowDirection.LeftToRight,
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    WrapContents = false,
                    BackColor = Color.Transparent,
                    Margin = new Padding(0)
                };

                string[] emojis = { "👍", "❤️", "😂" };
                foreach (var emoji in emojis)
                {
                    var emojiPalette = ChatNova.Helpers.ThemeManager.GetColors(_currentTheme);
                    var btnEmoji = new Label
                    {
                        Text = emoji,
                        Font = new Font("Segoe UI Emoji", 14f),
                        AutoSize = true,
                        Cursor = Cursors.Hand,
                        Margin = new Padding(4, 2, 4, 2),
                        ForeColor = emojiPalette["ForeColor"]
                    };
                    string capturedEmoji = emoji;
                    btnEmoji.Click += (s, ev) => {
                        ctx.Close();
                        HandleReaction(msgIdContext, capturedEmoji);
                    };
                    pnlEmojis.Controls.Add(btnEmoji);
                }

                var host = new ToolStripControlHost(pnlEmojis);
                host.Margin = new Padding(0);
                host.Padding = new Padding(0);
                
                ctx.Items.Add(host);
                ctx.Items.Add(new ToolStripSeparator());

                // --- Feature 7: Reply context menu item ---
                string capturedSender  = msg.SenderName;
                string capturedPreview = msg.MessageText ?? "";
                int    capturedMsgId   = msg.MessageId;

                ctx.Items.Add("↩  Reply", null, (s, ev) =>
                    ShowReplyBar(capturedMsgId, capturedSender, capturedPreview));

                // --- Feature 4: Pin/Unpin context menu item ---
                bool isPinned = _pinnedMessages != null &&
                                _pinnedMessages.Any(p => p.MessageId == msgIdContext);
                if (!isPinned)
                {
                    ctx.Items.Add("📌  Pin Message", null, (s, ev) =>
                    {
                        try
                        {
                            _messageService.PinMessage(_currentChatId, msgIdContext, _currentUserId);
                            LoadPinnedMessages();
                        }
                        catch (Exception ex)
                        {
                            DarkMessageBox.ShowError(this, "Error pinning: " + ex.Message);
                        }
                    });
                }
                else
                {
                    var pm = _pinnedMessages?.FirstOrDefault(p => p.MessageId == msgIdContext);
                    if (pm != null)
                    {
                        int capturedPinnedId = pm.PinnedId;
                        ctx.Items.Add("📌  Unpin", null, (s, ev) =>
                        {
                            try
                            {
                                _messageService.UnpinMessage(capturedPinnedId);
                                LoadPinnedMessages();
                            }
                            catch (Exception ex)
                            {
                                DarkMessageBox.ShowError(this, "Error unpinning: " + ex.Message);
                            }
                        });
                    }
                }

                ctx.Items.Add(new ToolStripSeparator());
            }

            if (isMe && !isDeleted)
            {
                ctx.Items.Add("✏  Edit", null, (s, ev) =>
                {
                    string newText;
                    using (var dlg = new DarkInputDialog("Edit Message", "Edit message:", msg.MessageText))
                    {
                        if (dlg.ShowDialog() != DialogResult.OK) return;
                        newText = dlg.InputText;
                    }
                    if (!string.IsNullOrWhiteSpace(newText))
                    {
                        _messageService.EditMessage(msgIdContext, _currentUserId, newText);
                        LoadAllMessages();
                    }
                });
                ctx.Items.Add("🗑  Delete", null, (s, ev) =>
                    DeleteMessage_Click(s, ev, msgIdContext));
            }
            
            bubble.ContextMenuStrip  = ctx;
            lblText.ContextMenuStrip = ctx;
            if (hasSender) bubble.Controls[0].ContextMenuStrip = ctx; // lblSender
            lblTime.ContextMenuStrip = ctx;

            // ── Wrapper (left-docked, positions bubble left/right) ────────────
            int msgAreaW = pnlMessages.ClientSize.Width > 0
                         ? pnlMessages.ClientSize.Width : 700;
            int bubbleX  = isMe ? msgAreaW - totalW - 16 : 16;

            var wrapper = new Panel
            {
                Height    = totalH + 10,
                Width     = msgAreaW,
                Dock      = DockStyle.Top,
                BackColor = Color.Transparent
            };
            bubble.Location = new Point(bubbleX, 5);
            bubble.Anchor   = isMe
                ? AnchorStyles.Top | AnchorStyles.Right
                : AnchorStyles.Top | AnchorStyles.Left;

            wrapper.Controls.Add(bubble);
            pnlMessages.Controls.Add(wrapper);
            wrapper.BringToFront();
        }

        // =========================================================
        // HELPERS
        // =========================================================

        /// <summary>Get other user ID in a private chat</summary>
        private int GetOtherUserId()
        {
            if (_currentChatId <= 0) return 0;

            var chat = _userChats.Find(c => c.ChatId == _currentChatId);
            if (chat == null || chat.IsGroup()) return 0;

            // Load from DB via participants
            string query = $@"
                SELECT UserId FROM ChatParticipants
                WHERE ChatId = {_currentChatId}
                  AND UserId != {_currentUserId}";

            var table = ChatNova.Data.DatabaseConnection.ExecuteDataTable(query);
            if (table.Rows.Count > 0)
                return Convert.ToInt32(table.Rows[0]["UserId"]);

            return 0;
        }

        /// <summary>Get tick icon for message status</summary>
        private string GetStatusIcon(int messageId)
        {
            try
            {
                string query = @"
                    SELECT Status FROM IMessageStatus
                    WHERE MessageId = @MessageId AND UserId != @SenderId";

                var param = new System.Data.SqlClient.SqlParameter[]
                {
                    new System.Data.SqlClient.SqlParameter("@MessageId", messageId),
                    new System.Data.SqlClient.SqlParameter("@SenderId",  _currentUserId)
                };

                var table = ChatNova.Data.DatabaseConnection.ExecuteDataTable(query, param);

                if (table.Rows.Count == 0) return "✓";

                bool allSeen = true;
                bool allDelivered = true;

                foreach (System.Data.DataRow row in table.Rows)
                {
                    string s = row["Status"].ToString();
                    if (s != IMessageStatus.STATUS_SEEN) allSeen = false;
                    if (s != IMessageStatus.STATUS_DELIVERED
                     && s != IMessageStatus.STATUS_SEEN) allDelivered = false;
                }

                if (allSeen) return "✓✓"; // show blue in UI
                if (allDelivered) return "✓✓";
                return "✓";
            }
            catch { return "✓"; }
        }

        private void ScrollToBottom()
        {
            pnlMessages.AutoScrollPosition =
                new Point(0, pnlMessages.DisplayRectangle.Height);
        }

        private void ChatForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _pollTimer.Stop();
            _pollTimer.Dispose();
            _searchDebounceTimer?.Stop();
            _searchDebounceTimer?.Dispose();
            // ✅ NEW: cleanup audio resources on close
            StopRecordingCleanup();
            try { _currentPlayer?.Stop(); _currentPlayer?.Dispose(); } catch { }
        }

        // =========================================================
        // ✅ NEW: FEATURE 9 — IMAGE MESSAGES
        // =========================================================

        /// <summary>Builds the two new media buttons and inserts them into pnlInputBar.</summary>
        private void BuildMediaButtons()
        {
            try
            {
                var palette = ChatNova.Helpers.ThemeManager.GetColors(_currentTheme);

                txtMessage.Width -= 84;

                // --- Image send button ---
                var btnSendImage = new Button
                {
                    Text      = "📎",
                    Size      = new Size(38, 42),
                    Location  = new Point(txtMessage.Right + 4, txtMessage.Top),
                    FlatStyle = FlatStyle.Flat,
                    Font      = new Font("Segoe UI Emoji", 14f),
                    BackColor = palette["SurfaceColor"],
                    ForeColor = _currentTheme == "Light" ? Color.FromArgb(40, 40, 40) : palette["AccentColor"],
                    Cursor    = Cursors.Hand,
                    Name      = "btnSendImage",
                    TabIndex  = 2,
                    Anchor    = AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom
                };
                btnSendImage.FlatAppearance.BorderColor = palette["BorderColor"];
                btnSendImage.FlatAppearance.BorderSize  = 1;
                btnSendImage.Click += BtnSendImage_Click;
                new ToolTip().SetToolTip(btnSendImage, "Send image (max 5 MB)");

                // --- Voice record button ---
                _btnRecord = new Button
                {
                    Text      = "🎤",
                    Size      = new Size(38, 42),
                    Location  = new Point(btnSendImage.Right + 4, txtMessage.Top),
                    FlatStyle = FlatStyle.Flat,
                    Font      = new Font("Segoe UI Emoji", 14f),
                    BackColor = palette["SurfaceColor"],
                    ForeColor = _currentTheme == "Light" ? Color.FromArgb(40, 40, 40) : palette["AccentColor"],
                    Cursor    = Cursors.Hand,
                    Name      = "btnRecord",
                    TabIndex  = 3,
                    Anchor    = AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom
                };
                _btnRecord.FlatAppearance.BorderColor = palette["BorderColor"];
                _btnRecord.FlatAppearance.BorderSize  = 1;
                _btnRecord.Click += BtnRecord_Click;
                new ToolTip().SetToolTip(_btnRecord, "Hold: record voice message");

                // --- Recording indicator label (hidden by default) ---
                _lblRecordingIndicator = new Label
                {
                    Text      = "⏺ 0:00",
                    Size      = new Size(80, 20),
                    Location  = new Point(_btnRecord.Right + 4, txtMessage.Top + 11),
                    ForeColor = Color.FromArgb(220, 60, 80),
                    BackColor = Color.Transparent,
                    Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    Visible   = false,
                    Name      = "lblRecordingIndicator",
                    Anchor    = AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom
                };

                pnlInputBar.Controls.Add(btnSendImage);
                pnlInputBar.Controls.Add(_btnRecord);
                pnlInputBar.Controls.Add(_lblRecordingIndicator);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[ChatForm.BuildMediaButtons] " + ex.Message);
            }
        }

        /// <summary>Opens file picker, copies image to ChatMedia/Images, sends message.</summary>
        private void BtnSendImage_Click(object sender, EventArgs e)
        {
            if (_currentChatId <= 0)
            {
                DarkMessageBox.ShowInfo(this, "Please select a chat first.", "No Chat Selected");
                return;
            }

            try
            {
                using (var dlg = new OpenFileDialog())
                {
                    dlg.Title  = "Select Image to Send";
                    dlg.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.webp";

                    if (dlg.ShowDialog(this) != DialogResult.OK) return;

                    var fileInfo = new FileInfo(dlg.FileName);
                    if (fileInfo.Length > 5L * 1024 * 1024)
                    {
                        DarkMessageBox.ShowError(this,
                            "Image must be 5 MB or smaller.", "File Too Large");
                        return;
                    }

                    string ext      = Path.GetExtension(dlg.FileName).ToLowerInvariant();
                    string fileName = Guid.NewGuid().ToString("N") + ext;
                    string imagesDir = Path.Combine(Application.StartupPath, "ChatMedia", "Images");
                    string destPath  = Path.Combine(imagesDir, fileName);

                    File.Copy(dlg.FileName, destPath, overwrite: false);

                    // Store with forward slashes as required
                    string relativePath = "ChatMedia/Images/" + fileName;

                    bool sent = _messageService.SendImageMessage(
                        _currentChatId, _currentUserId, relativePath, _replyToMessageId);

                    if (sent)
                    {
                        CancelReply();
                        _lastMessageId = 0;
                        LoadAllMessages();
                    }
                    else
                    {
                        DarkMessageBox.ShowError(this, "Failed to send image.");
                    }
                }
            }
            catch (Exception ex)
            {
                DarkMessageBox.ShowError(this, "Error sending image: " + ex.Message);
            }
        }

        /// <summary>Builds an image bubble for a received/sent image message.</summary>
        private void BuildImageBubble(IMessage msg, Dictionary<string, Color> palette)
        {
            try
            {
                bool isMe    = msg.IsMyMessage;
                bool isLight = _currentTheme == "Light";

                Color bubbleColor = isMe
                    ? palette["AccentColor"]
                    : (isLight ? Color.FromArgb(235, 240, 250) : Color.FromArgb(24, 32, 52));

                string fullPath = string.Empty;
                bool   fileOk   = false;

                if (!string.IsNullOrEmpty(msg.ImagePath))
                {
                    fullPath = Path.Combine(
                        Application.StartupPath,
                        msg.ImagePath.Replace('/', Path.DirectorySeparatorChar));
                    fileOk = File.Exists(fullPath);
                }

                // --- reply quote block dimensions ---
                bool hasReply  = msg.ReplyToMessageId.HasValue;
                int  replyH    = hasReply ? 42 : 0;
                bool hasSender = !isMe && !string.IsNullOrEmpty(msg.SenderName);
                int  senderH   = hasSender ? 18 : 0;

                const int IMG_W   = 250;
                const int TIME_H  = 20;
                const int PAD     = 10;

                // Load image to measure aspect ratio
                Image imgToDraw = null;
                int imgH = 160; // default height if file missing
                if (fileOk)
                {
                    try { imgToDraw = Image.FromFile(fullPath); }
                    catch { fileOk = false; }
                }
                if (imgToDraw != null)
                    imgH = (int)((double)imgToDraw.Height / imgToDraw.Width * IMG_W);

                int rxH = 0;
                string rxDisplay = "";
                if (msg.Reactions != null && msg.Reactions.Count > 0)
                {
                    var grouped = msg.Reactions.GroupBy(r => r.ReactionType)
                                               .Select(g => $"{g.Key} {g.Count()}");
                    rxDisplay = string.Join("  ", grouped);
                    rxH = 22;
                }

                int bubbleW = IMG_W + PAD * 2;
                int bubbleH = PAD + replyH + senderH + imgH + 4 + TIME_H + rxH + PAD;

                var bubble = new Panel
                {
                    Size      = new Size(bubbleW, bubbleH),
                    BackColor = bubbleColor,
                    Tag       = msg.MessageId
                };
                using (var path = CreateRoundedPath(new Rectangle(0, 0, bubbleW, bubbleH), 12))
                    bubble.Region = new Region(path);

                int y = PAD;

                // Reply block
                if (hasReply)
                {
                    string replySender = msg.ReplyPreviewSender ?? "Unknown";
                    string replyText   = msg.ReplyPreviewText   ?? "[Message deleted]";
                    if (replyText.Length > 60) replyText = replyText.Substring(0, 60) + "…";

                    var pnlReply = new Panel
                    {
                        Location  = new Point(PAD, y),
                        Size      = new Size(bubbleW - PAD * 2, replyH - 4),
                        BackColor = isLight
                            ? (isMe ? Color.FromArgb(80, 130, 230) : Color.FromArgb(220, 230, 245))
                            : Color.FromArgb(isMe ? 30 : 15, isMe ? 70 : 22, isMe ? 170 : 45)
                    };
                    using (var rp = CreateRoundedPath(new Rectangle(0, 0, pnlReply.Width, pnlReply.Height), 6))
                        pnlReply.Region = new Region(rp);

                    pnlReply.Controls.Add(new Label
                    {
                        Text = "↩ @" + replySender, Location = new Point(6, 2),
                        Size = new Size(pnlReply.Width - 8, 16),
                        ForeColor = Color.FromArgb(130, 180, 255),
                        Font = new Font("Segoe UI", 7.5f, FontStyle.Bold), BackColor = Color.Transparent
                    });
                    pnlReply.Controls.Add(new Label
                    {
                        Text = replyText, Location = new Point(6, 18),
                        Size = new Size(pnlReply.Width - 8, 18),
                        ForeColor = Color.FromArgb(170, 190, 220),
                        Font = new Font("Segoe UI", 8f), BackColor = Color.Transparent, AutoEllipsis = true
                    });
                    bubble.Controls.Add(pnlReply);
                    y += replyH;
                }

                // Sender name (group chats)
                if (hasSender)
                {
                    bubble.Controls.Add(new Label
                    {
                        Text = "@" + msg.SenderName, Location = new Point(PAD, y),
                        Size = new Size(bubbleW - PAD * 2, senderH),
                        ForeColor = GetAvatarColor(msg.SenderName),
                        Font = new Font("Segoe UI", 8f, FontStyle.Bold), BackColor = bubbleColor
                    });
                    y += senderH + 2;
                }

                // Image or "not found" label
                if (!fileOk || imgToDraw == null)
                {
                    bubble.Controls.Add(new Label
                    {
                        Text      = "⚠ Media not found",
                        Location  = new Point(PAD, y),
                        Size      = new Size(IMG_W, imgH),
                        ForeColor = palette["MutedText"],
                        Font      = new Font("Segoe UI", 9f),
                        BackColor = bubbleColor,
                        TextAlign = ContentAlignment.MiddleCenter
                    });
                }
                else
                {
                    Image capturedImg = imgToDraw;  // capture for lambda
                    var pic = new PictureBox
                    {
                        Location  = new Point(PAD, y),
                        Size      = new Size(IMG_W, imgH),
                        SizeMode  = PictureBoxSizeMode.Zoom,
                        BackColor = bubbleColor,
                        Image     = capturedImg,
                        Cursor    = Cursors.Hand
                    };

                    string capturedPath = fullPath;
                    pic.Click += (s, ev) => OpenImageFullScreen(capturedPath);
                    bubble.Controls.Add(pic);
                }
                y += imgH + 4;

                // Time label
                string timeText = msg.GetFormattedTime() + "  " + GetStatusIcon(msg.MessageId);
                bubble.Controls.Add(new Label
                {
                    Text = timeText, Location = new Point(PAD, y),
                    Size = new Size(bubbleW - PAD * 2, TIME_H),
                    ForeColor = isMe ? Color.FromArgb(160, 195, 255) : palette["MutedText"],
                    Font = new Font("Segoe UI", 7.5f), BackColor = bubbleColor
                });
                y += TIME_H;

                if (rxH > 0)
                {
                    var lblRx = new Label
                    {
                        Text      = rxDisplay,
                        Location  = new Point(PAD, y),
                        Size      = new Size(bubbleW - PAD * 2, rxH),
                        ForeColor = isMe ? Color.FromArgb(160, 195, 255) : palette["MutedText"],
                        BackColor = bubbleColor,
                        Font      = new Font("Segoe UI", 9f),
                        TextAlign = ContentAlignment.BottomLeft
                    };
                    bubble.Controls.Add(lblRx);
                    y += rxH;
                }

                // Context menu
                var ctx = BuildMediaContextMenu(msg, "[Image]", isMe);

                bubble.ContextMenuStrip = ctx;
                foreach (Control c in bubble.Controls)
                    c.ContextMenuStrip = ctx;

                // Wrapper
                int msgAreaW = pnlMessages.ClientSize.Width > 0 ? pnlMessages.ClientSize.Width : 700;
                int bubbleX  = isMe ? msgAreaW - bubbleW - 16 : 16;

                var wrapper = new Panel
                {
                    Height    = bubbleH + 10,
                    Width     = msgAreaW,
                    Dock      = DockStyle.Top,
                    BackColor = Color.Transparent
                };
                bubble.Location = new Point(bubbleX, 5);
                bubble.Anchor   = isMe
                    ? AnchorStyles.Top | AnchorStyles.Right
                    : AnchorStyles.Top | AnchorStyles.Left;

                wrapper.Controls.Add(bubble);
                pnlMessages.Controls.Add(wrapper);
                wrapper.BringToFront();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[ChatForm.BuildImageBubble] " + ex.Message);
            }
        }

        /// <summary>Opens a full-screen image viewer with pinch-to-zoom emulation via mouse wheel.</summary>
        private void OpenImageFullScreen(string fullPath)
        {
            try
            {
                if (!File.Exists(fullPath))
                {
                    DarkMessageBox.ShowError(this, "Image file not found.", "Not Found");
                    return;
                }

                Image img;
                try { img = Image.FromFile(fullPath); }
                catch (Exception ex)
                {
                    DarkMessageBox.ShowError(this, "Cannot open image: " + ex.Message);
                    return;
                }

                var viewer = new Form
                {
                    Text            = "Image Viewer — scroll to zoom, click to close",
                    Size            = new Size(900, 700),
                    BackColor       = Color.FromArgb(10, 10, 15),
                    StartPosition   = FormStartPosition.CenterScreen,
                    FormBorderStyle = FormBorderStyle.Sizable,
                    TopMost         = true
                };

                var pic = new PictureBox
                {
                    Dock     = DockStyle.Fill,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image    = img,
                    Cursor   = Cursors.Hand
                };
                pic.Click  += (s, ev) => viewer.Close();

                // Mouse-wheel zoom
                float zoom = 1f;
                pic.MouseWheel += (s, ev) =>
                {
                    zoom += ev.Delta > 0 ? 0.1f : -0.1f;
                    zoom  = Math.Max(0.2f, Math.Min(zoom, 5f));
                    int w = (int)(img.Width  * zoom);
                    int h = (int)(img.Height * zoom);
                    pic.Size = new Size(Math.Max(w, viewer.ClientSize.Width),
                                        Math.Max(h, viewer.ClientSize.Height));
                };

                viewer.Controls.Add(pic);
                viewer.Show(this);
            }
            catch (Exception ex)
            {
                DarkMessageBox.ShowError(this, "Error opening image: " + ex.Message);
            }
        }

        // =========================================================
        // ✅ NEW: FEATURE 10 — VOICE MESSAGES
        // =========================================================

        /// <summary>Toggle: start or stop recording a voice message.</summary>
        private void BtnRecord_Click(object sender, EventArgs e)
        {
            if (_currentChatId <= 0)
            {
                DarkMessageBox.ShowInfo(this, "Please select a chat first.", "No Chat Selected");
                return;
            }

            if (!_isRecording)
                StartRecording();
            else
                StopRecordingAndSend();
        }

        private void StartRecording()
        {
            try
            {
                string voiceDir = Path.Combine(Application.StartupPath, "ChatMedia", "Voice");
                Directory.CreateDirectory(voiceDir);

                _pendingVoicePath = Path.Combine(voiceDir,
                    Guid.NewGuid().ToString("N") + ".wav");

                _waveIn            = new WaveInEvent();
                _waveIn.WaveFormat = new WaveFormat(16000, 1); // 16 kHz mono 16-bit
                _waveWriter        = new WaveFileWriter(_pendingVoicePath, _waveIn.WaveFormat);

                _waveIn.DataAvailable += (s, ev) =>
                {
                    try { _waveWriter?.Write(ev.Buffer, 0, ev.BytesRecorded); }
                    catch { }
                };

                _waveIn.StartRecording();
                _isRecording   = true;
                _recordSeconds = 0;

                // Update button appearance
                if (_btnRecord != null)
                {
                    _btnRecord.Text      = "⏹";
                    _btnRecord.ForeColor = Color.FromArgb(220, 60, 80);
                }

                // Show recording indicator
                if (_lblRecordingIndicator != null)
                    _lblRecordingIndicator.Visible = true;

                // Start timer to update indicator
                _recordTimer = new System.Windows.Forms.Timer { Interval = 1000 };
                _recordTimer.Tick += (s, ev) =>
                {
                    _recordSeconds++;
                    if (_lblRecordingIndicator != null)
                        _lblRecordingIndicator.Text = $"⏺ {_recordSeconds / 60}:{(_recordSeconds % 60):D2}";

                    // Max 3-minute recording
                    if (_recordSeconds >= 180)
                        StopRecordingAndSend();
                };
                _recordTimer.Start();
            }
            catch (Exception ex)
            {
                DarkMessageBox.ShowError(this, "Cannot start recording: " + ex.Message +
                    "\n\nMake sure a microphone is connected.");
                StopRecordingCleanup();
            }
        }

        private void StopRecordingAndSend()
        {
            try
            {
                StopRecordingCleanup();

                if (string.IsNullOrEmpty(_pendingVoicePath) || !File.Exists(_pendingVoicePath))
                    return;

                string relativePath = "ChatMedia/Voice/" + Path.GetFileName(_pendingVoicePath);

                bool sent = _messageService.SendVoiceMessage(
                    _currentChatId, _currentUserId, relativePath, _replyToMessageId);

                if (sent)
                {
                    CancelReply();
                    _lastMessageId = 0;
                    LoadAllMessages();
                }
                else
                {
                    DarkMessageBox.ShowError(this, "Failed to send voice message.");
                }
            }
            catch (Exception ex)
            {
                DarkMessageBox.ShowError(this, "Error sending voice message: " + ex.Message);
            }
        }

        private void StopRecordingCleanup()
        {
            try { _recordTimer?.Stop(); _recordTimer?.Dispose(); _recordTimer = null; } catch { }
            try { _waveIn?.StopRecording(); } catch { }
            try { _waveIn?.Dispose(); _waveIn = null; } catch { }
            try { _waveWriter?.Flush(); _waveWriter?.Dispose(); _waveWriter = null; } catch { }

            _isRecording = false;

            if (_btnRecord != null)
            {
                _btnRecord.Text      = "🎤";
                var palette = ChatNova.Helpers.ThemeManager.GetColors(_currentTheme);
                _btnRecord.ForeColor = _currentTheme == "Light" ? Color.FromArgb(40, 40, 40) : palette["AccentColor"];
            }

            if (_lblRecordingIndicator != null)
            {
                _lblRecordingIndicator.Visible = false;
                _lblRecordingIndicator.Text    = "⏺ 0:00";
            }
        }

        /// <summary>Builds a voice-message bubble with play/pause button and duration.</summary>
        private void BuildVoiceBubble(IMessage msg, Dictionary<string, Color> palette)
        {
            try
            {
                bool isMe    = msg.IsMyMessage;
                bool isLight = _currentTheme == "Light";

                Color bubbleColor = isMe
                    ? palette["AccentColor"]
                    : (isLight ? Color.FromArgb(235, 240, 250) : Color.FromArgb(24, 32, 52));

                string fullPath = string.Empty;
                bool   fileOk   = false;

                if (!string.IsNullOrEmpty(msg.VoicePath))
                {
                    fullPath = Path.Combine(
                        Application.StartupPath,
                        msg.VoicePath.Replace('/', Path.DirectorySeparatorChar));
                    fileOk = File.Exists(fullPath);
                }

                bool hasReply  = msg.ReplyToMessageId.HasValue;
                int  replyH    = hasReply ? 42 : 0;
                bool hasSender = !isMe && !string.IsNullOrEmpty(msg.SenderName);
                int  senderH   = hasSender ? 18 : 0;

                const int BUBBLE_W = 280;
                const int PLAYER_H = 44;
                const int TIME_H   = 20;
                const int PAD      = 10;

                int rxH = 0;
                string rxDisplay = "";
                if (msg.Reactions != null && msg.Reactions.Count > 0)
                {
                    var grouped = msg.Reactions.GroupBy(r => r.ReactionType)
                                               .Select(g => $"{g.Key} {g.Count()}");
                    rxDisplay = string.Join("  ", grouped);
                    rxH = 22;
                }

                int bubbleH = PAD + replyH + senderH + PLAYER_H + 4 + TIME_H + rxH + PAD;

                var bubble = new Panel
                {
                    Size      = new Size(BUBBLE_W, bubbleH),
                    BackColor = bubbleColor,
                    Tag       = msg.MessageId
                };
                using (var path = CreateRoundedPath(new Rectangle(0, 0, BUBBLE_W, bubbleH), 12))
                    bubble.Region = new Region(path);

                int y = PAD;

                // Reply block
                if (hasReply)
                {
                    string replySender = msg.ReplyPreviewSender ?? "Unknown";
                    string replyText   = msg.ReplyPreviewText   ?? "[Message deleted]";
                    if (replyText.Length > 60) replyText = replyText.Substring(0, 60) + "…";

                    var pnlReply = new Panel
                    {
                        Location  = new Point(PAD, y),
                        Size      = new Size(BUBBLE_W - PAD * 2, replyH - 4),
                        BackColor = isLight
                            ? (isMe ? Color.FromArgb(80, 130, 230) : Color.FromArgb(220, 230, 245))
                            : Color.FromArgb(isMe ? 30 : 15, isMe ? 70 : 22, isMe ? 170 : 45)
                    };
                    using (var rp = CreateRoundedPath(new Rectangle(0, 0, pnlReply.Width, pnlReply.Height), 6))
                        pnlReply.Region = new Region(rp);

                    pnlReply.Controls.Add(new Label
                    {
                        Text = "↩ @" + replySender, Location = new Point(6, 2),
                        Size = new Size(pnlReply.Width - 8, 16),
                        ForeColor = Color.FromArgb(130, 180, 255),
                        Font = new Font("Segoe UI", 7.5f, FontStyle.Bold), BackColor = Color.Transparent
                    });
                    pnlReply.Controls.Add(new Label
                    {
                        Text = replyText, Location = new Point(6, 18),
                        Size = new Size(pnlReply.Width - 8, 18),
                        ForeColor = Color.FromArgb(170, 190, 220),
                        Font = new Font("Segoe UI", 8f), BackColor = Color.Transparent, AutoEllipsis = true
                    });
                    bubble.Controls.Add(pnlReply);
                    y += replyH;
                }

                if (hasSender)
                {
                    bubble.Controls.Add(new Label
                    {
                        Text = "@" + msg.SenderName, Location = new Point(PAD, y),
                        Size = new Size(BUBBLE_W - PAD * 2, senderH),
                        ForeColor = GetAvatarColor(msg.SenderName),
                        Font = new Font("Segoe UI", 8f, FontStyle.Bold), BackColor = bubbleColor
                    });
                    y += senderH + 2;
                }

                // Player row
                Color textColor = isMe ? Color.White : palette["ForeColor"];

                // Resolve duration label
                string durationText = "0:00";
                if (fileOk)
                {
                    try
                    {
                        using (var reader = new WaveFileReader(fullPath))
                            durationText = reader.TotalTime.ToString(@"m\:ss");
                    }
                    catch { }
                }

                var btnPlay = new Button
                {
                    Text      = fileOk ? "▶" : "⚠",
                    Size      = new Size(36, 36),
                    Location  = new Point(PAD, y + 4),
                    FlatStyle = FlatStyle.Flat,
                    Font      = new Font("Segoe UI", 13f),
                    BackColor = isMe
                        ? Color.FromArgb(50, 110, 210)
                        : (isLight ? Color.FromArgb(200, 210, 230) : Color.FromArgb(35, 45, 70)),
                    ForeColor = textColor,
                    Cursor    = fileOk ? Cursors.Hand : Cursors.Default
                };
                btnPlay.FlatAppearance.BorderSize = 0;

                var lblDuration = new Label
                {
                    Text      = "🎤  " + durationText,
                    Location  = new Point(btnPlay.Right + 8, y + 12),
                    Size      = new Size(BUBBLE_W - btnPlay.Right - PAD * 2 - 8, 20),
                    ForeColor = textColor,
                    BackColor = bubbleColor,
                    Font      = new Font("Segoe UI", 9f)
                };

                if (fileOk)
                {
                    string capturedPath = fullPath;
                    bool   isPlaying   = false;
                    IWavePlayer localPlayer = null;

                    btnPlay.Click += (s, ev) =>
                    {
                        try
                        {
                            if (!isPlaying)
                            {
                                // Stop any currently playing audio
                                try { _currentPlayer?.Stop(); _currentPlayer?.Dispose(); } catch { }

                                localPlayer    = new WaveOutEvent();
                                _currentPlayer = localPlayer;

                                var audioReader = new WaveFileReader(capturedPath);
                                localPlayer.Init(audioReader);
                                localPlayer.Play();
                                localPlayer.PlaybackStopped += (ps, pe) =>
                                {
                                    // Switch back to Play on the UI thread
                                    if (btnPlay.IsHandleCreated)
                                        btnPlay.Invoke(new Action(() =>
                                        {
                                            btnPlay.Text = "▶";
                                            isPlaying    = false;
                                        }));
                                    audioReader.Dispose();
                                };

                                btnPlay.Text = "⏸";
                                isPlaying    = true;
                            }
                            else
                            {
                                localPlayer?.Pause();
                                btnPlay.Text = "▶";
                                isPlaying    = false;
                            }
                        }
                        catch (Exception ex)
                        {
                            DarkMessageBox.ShowError(this, "Playback error: " + ex.Message);
                        }
                    };
                }

                bubble.Controls.Add(btnPlay);
                bubble.Controls.Add(lblDuration);
                y += PLAYER_H;

                // Time label
                string timeText = msg.GetFormattedTime() + "  " + GetStatusIcon(msg.MessageId);
                bubble.Controls.Add(new Label
                {
                    Text = timeText, Location = new Point(PAD, y + 4),
                    Size = new Size(BUBBLE_W - PAD * 2, TIME_H),
                    ForeColor = isMe ? Color.FromArgb(160, 195, 255) : palette["MutedText"],
                    Font = new Font("Segoe UI", 7.5f), BackColor = bubbleColor
                });
                y += TIME_H + 4;

                if (rxH > 0)
                {
                    var lblRx = new Label
                    {
                        Text      = rxDisplay,
                        Location  = new Point(PAD, y),
                        Size      = new Size(BUBBLE_W - PAD * 2, rxH),
                        ForeColor = isMe ? Color.FromArgb(160, 195, 255) : palette["MutedText"],
                        BackColor = bubbleColor,
                        Font      = new Font("Segoe UI", 9f),
                        TextAlign = ContentAlignment.BottomLeft
                    };
                    bubble.Controls.Add(lblRx);
                    y += rxH;
                }

                // Context menu
                var ctx = BuildMediaContextMenu(msg, "[Voice Message]", isMe);

                bubble.ContextMenuStrip = ctx;
                foreach (Control c in bubble.Controls)
                    c.ContextMenuStrip = ctx;

                // Wrapper
                int msgAreaW = pnlMessages.ClientSize.Width > 0 ? pnlMessages.ClientSize.Width : 700;
                int bubbleX  = isMe ? msgAreaW - BUBBLE_W - 16 : 16;

                var wrapper = new Panel
                {
                    Height    = bubbleH + 10,
                    Width     = msgAreaW,
                    Dock      = DockStyle.Top,
                    BackColor = Color.Transparent
                };
                bubble.Location = new Point(bubbleX, 5);
                bubble.Anchor   = isMe
                    ? AnchorStyles.Top | AnchorStyles.Right
                    : AnchorStyles.Top | AnchorStyles.Left;

                wrapper.Controls.Add(bubble);
                pnlMessages.Controls.Add(wrapper);
                wrapper.BringToFront();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[ChatForm.BuildVoiceBubble] " + ex.Message);
            }
        }

        private ContextMenuStrip BuildMediaContextMenu(IMessage msg, string previewText, bool isMe)
        {
            var ctx = new ContextMenuStrip();
            ctx.Renderer = new DarkMenuRenderer();
            ctx.ShowImageMargin = false;
            
            int msgIdContext = msg.MessageId;
            string capturedSender = msg.SenderName;
            
            if (!msg.IsDeleted)
            {
                var pnlEmojis = new FlowLayoutPanel
                {
                    FlowDirection = FlowDirection.LeftToRight,
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    WrapContents = false,
                    BackColor = Color.Transparent,
                    Margin = new Padding(0)
                };

                string[] emojis = { "👍", "❤️", "😂" };
                foreach (var emoji in emojis)
                {
                    var emojiPalette = ChatNova.Helpers.ThemeManager.GetColors(_currentTheme);
                    var btnEmoji = new Label
                    {
                        Text = emoji,
                        Font = new Font("Segoe UI Emoji", 14f),
                        AutoSize = true,
                        Cursor = Cursors.Hand,
                        Margin = new Padding(4, 2, 4, 2),
                        ForeColor = emojiPalette["ForeColor"]
                    };
                    string capturedEmoji = emoji;
                    btnEmoji.Click += (s, ev) => {
                        ctx.Close();
                        HandleReaction(msgIdContext, capturedEmoji);
                    };
                    pnlEmojis.Controls.Add(btnEmoji);
                }

                var host = new ToolStripControlHost(pnlEmojis);
                host.Margin = new Padding(0);
                host.Padding = new Padding(0);
                
                ctx.Items.Add(host);
                ctx.Items.Add(new ToolStripSeparator());

                ctx.Items.Add("↩  Reply", null, (s, ev) =>
                    ShowReplyBar(msgIdContext, capturedSender, previewText));

                bool isPinned = _pinnedMessages != null &&
                                _pinnedMessages.Any(p => p.MessageId == msgIdContext);
                if (!isPinned)
                {
                    ctx.Items.Add("📌  Pin Message", null, (s, ev) =>
                    {
                        try
                        {
                            _messageService.PinMessage(_currentChatId, msgIdContext, _currentUserId);
                            LoadPinnedMessages();
                        }
                        catch (Exception ex)
                        {
                            DarkMessageBox.ShowError(this, "Error pinning: " + ex.Message);
                        }
                    });
                }
                else
                {
                    var pm = _pinnedMessages?.FirstOrDefault(p => p.MessageId == msgIdContext);
                    if (pm != null)
                    {
                        int capturedPinnedId = pm.PinnedId;
                        ctx.Items.Add("📌  Unpin", null, (s, ev) =>
                        {
                            try
                            {
                                _messageService.UnpinMessage(capturedPinnedId);
                                LoadPinnedMessages();
                            }
                            catch (Exception ex)
                            {
                                DarkMessageBox.ShowError(this, "Error unpinning: " + ex.Message);
                            }
                        });
                    }
                }

                ctx.Items.Add(new ToolStripSeparator());
            }

            if (isMe)
            {
                ctx.Items.Add("🗑  Delete", null, (s, ev) =>
                    DeleteMessage_Click(s, ev, msgIdContext));
            }
            return ctx;
        }

        // =========================================================
        // CURRENT-USER AVATAR (sidebar header)
        // =========================================================
        private void SetupCurrentUserAvatar()
        {
            string name    = SessionManager.CurrentUsername ?? "U";
            Color  aColor  = GetAvatarColor(name);
            string initial = name.Length > 0 ? name.Substring(0, 1).ToUpper() : "U";

            var pnlAv = new Panel
            {
                Size      = new Size(44, 44),
                Location  = new Point(12, 18),
                BackColor = Color.Transparent
            };

            Color  cColor = aColor;
            string cInit  = initial;
            pnlAv.Paint += (s, pe) =>
            {
                pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                pe.Graphics.FillEllipse(new SolidBrush(cColor), 1, 1, 42, 42);
                var sf = new StringFormat
                {
                    Alignment     = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                pe.Graphics.DrawString(cInit,
                    new Font("Segoe UI", 16f, FontStyle.Bold),
                    Brushes.White,
                    new RectangleF(0, 0, 44, 44), sf);
            };

            pnlSidebarHeader.Controls.Add(pnlAv);
            pnlAv.BringToFront();
        }

        // =========================================================
        // CHAT TILE VISUAL LIST
        // Updated for Feature 6: shows contact notes
        // =========================================================
        private void RefreshChatTiles()
        {
            if (pnlChatList == null) return;
            pnlChatList.SuspendLayout();
            pnlChatList.Controls.Clear();

            if (_userChats.Count == 0)
            {
                var lblEmpty = new Label
                {
                    Text      = "No conversations yet.\n\nSearch for users above\nto start chatting!",
                    ForeColor = Color.FromArgb(107, 122, 153),
                    Font      = new Font("Segoe UI", 9.5f),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock      = DockStyle.Fill,
                    BackColor = Color.Transparent
                };
                pnlChatList.Controls.Add(lblEmpty);
                pnlChatList.ResumeLayout(true);
                return;
            }

            // Feature 6: load notes for all chat contacts
            try
            {
                var contactIds = _userChats
                    .Where(c => c.IsPrivate())
                    .Select(c =>
                    {
                        // We need the other user's ID — embedded via OtherPersonName in Chat
                        // We can't directly get other user ID from Chat model, so skip for now
                        // and just look up via a simple approach
                        return 0; // placeholder — handled in tile creation via GetOtherUserId per tile
                    })
                    .Where(id => id > 0)
                    .ToList();
                // Notes will be shown per-tile using cached data; refresh on load
            }
            catch { }

            for (int i = 0; i < _userChats.Count; i++)
                pnlChatList.Controls.Add(CreateChatTile(_userChats[i], i));

            pnlChatList.ResumeLayout(true);
        }

        private Panel CreateChatTile(Chat chat, int chatIndex)
        {
            var palette = ChatNova.Helpers.ThemeManager.GetColors(_currentTheme);
            bool  isSelected = chat.ChatId == _currentChatId;
            
            Color tileBg = isSelected
                ? (_currentTheme == "Light" ? Color.FromArgb(220, 230, 250) : Color.FromArgb(26, 38, 62))
                : palette["PanelColor"];

            var tile = new Panel
            {
                Height    = 70,
                Dock      = DockStyle.Top,
                BackColor = tileBg,
                Cursor    = Cursors.Hand
            };

            Color  avatarColor = GetAvatarColor(chat.GetDisplayName());
            string initials    = chat.IsGroup()
                ? "G"
                : (chat.GetDisplayName().Length > 0
                    ? chat.GetDisplayName().Substring(0, 1).ToUpper()
                    : "?");

            var pnlAvatar = new Panel
            {
                Size      = new Size(44, 44),
                Location  = new Point(12, 13),
                BackColor = Color.Transparent
            };
            Image profileImage = null;
            if (!chat.IsGroup() && chat.OtherPersonProfilePicture != null)
            {
                try
                {
                    using (var ms = new System.IO.MemoryStream(chat.OtherPersonProfilePicture))
                    {
                        // We clone it so we can dispose the stream
                        using (var tempImg = Image.FromStream(ms))
                        {
                            profileImage = new Bitmap(tempImg);
                        }
                    }
                }
                catch { }
            }

            Color  cColor = avatarColor;
            string cInit  = initials;
            pnlAvatar.Paint += (s, pe) =>
            {
                pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                if (profileImage != null)
                {
                    using (var gp = new System.Drawing.Drawing2D.GraphicsPath())
                    {
                        gp.AddEllipse(1, 1, 42, 42);
                        pe.Graphics.SetClip(gp);
                        pe.Graphics.DrawImage(profileImage, new Rectangle(1, 1, 42, 42));
                        pe.Graphics.ResetClip();
                    }
                }
                else
                {
                    pe.Graphics.FillEllipse(new SolidBrush(cColor), 1, 1, 42, 42);
                    var sf = new StringFormat
                    {
                        Alignment     = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    pe.Graphics.DrawString(cInit,
                        new Font("Segoe UI", 15f, FontStyle.Bold),
                        Brushes.White,
                        new RectangleF(0, 0, 44, 44), sf);
                }
            };

            var lblName = new Label
            {
                Text         = chat.GetDisplayName(),
                Location     = new Point(66, 12),
                Size         = new Size(148, 22),
                ForeColor    = palette["ForeColor"],
                Font         = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                BackColor    = Color.Transparent,
                AutoEllipsis = true
            };

            var lblPreview = new Label
            {
                Text         = chat.GetMessagePreview(),
                Location     = new Point(66, 36),
                Size         = new Size(148, 20),
                ForeColor    = palette["MutedText"],
                Font         = new Font("Segoe UI", 8.5f),
                BackColor    = Color.Transparent,
                AutoEllipsis = true
            };

            var lblTime = new Label
            {
                Text      = chat.GetFormattedTime(),
                Location  = new Point(218, 12),
                Size      = new Size(36, 16),
                ForeColor = palette["MutedText"],
                Font      = new Font("Segoe UI", 7.5f),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.TopRight
            };

            var sep = new Panel
            {
                Height    = 1,
                Dock      = DockStyle.Bottom,
                BackColor = palette["BorderColor"]
            };

            tile.Controls.Add(pnlAvatar);
            tile.Controls.Add(lblName);
            tile.Controls.Add(lblPreview);
            tile.Controls.Add(lblTime);
            tile.Controls.Add(sep);

            if (chat.UnreadCount > 0)
            {
                var badge = new Label
                {
                    Text      = chat.UnreadCount > 99 ? "99+" : chat.UnreadCount.ToString(),
                    Size      = new Size(26, 18),
                    Location  = new Point(220, 38),
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.White,
                    BackColor = Color.FromArgb(79, 142, 247),
                    Font      = new Font("Segoe UI", 7.5f, FontStyle.Bold)
                };
                tile.Controls.Add(badge);
            }

            // --- Feature 8: Show contact's active note & open NoteViewDialog on click ---
            if (!chat.IsGroup() && chat.OtherPersonId > 0)
            {
                try
                {
                    // Try full likes-aware query; fall back to basic note if IUserNoteLikes doesn't exist yet
                    UserNote contactNote = null;
                    try
                    {
                        contactNote = _notesService.GetActiveNoteWithLikes(chat.OtherPersonId, _currentUserId);
                    }
                    catch
                    {
                        contactNote = _notesService.GetActiveNote(chat.OtherPersonId);
                    }

                    if (contactNote != null && !string.IsNullOrWhiteSpace(contactNote.NoteText))
                    {
                        // Shrink the preview label to make room for the note
                        lblPreview.Size     = new Size(148, 16);
                        lblPreview.Location = new Point(66, 34);

                        var noteText      = contactNote.NoteText;
                        int noteOwnerId   = chat.OtherPersonId;
                        int noteTileIdx   = chatIndex;
                        // Capture profile picture for dialog avatar
                        byte[] ownerPfp   = chat.OtherPersonProfilePicture;

                        var lblNote = new Label
                        {
                            Text         = "📝 " + noteText,
                            Location     = new Point(66, 50),
                            Size         = new Size(190, 16),
                            ForeColor    = palette["AccentColor"],
                            Font         = new Font("Segoe UI", 7.5f, FontStyle.Italic),
                            BackColor    = Color.Transparent,
                            AutoEllipsis = true,
                            Cursor       = Cursors.Hand,
                            Tag          = "note"
                        };

                        // Underline on hover to signal it's clickable
                        lblNote.MouseEnter += (s, ev) => lblNote.Font = new Font("Segoe UI", 7.5f, FontStyle.Italic | FontStyle.Underline);
                        lblNote.MouseLeave += (s, ev) => lblNote.Font = new Font("Segoe UI", 7.5f, FontStyle.Italic);

                        lblNote.Click += (s, ev) =>
                        {
                            // Reload with fresh like data; fall back to basic note if migration not run yet
                            UserNote freshNote = null;
                            try   { freshNote = _notesService.GetActiveNoteWithLikes(noteOwnerId, _currentUserId); }
                            catch { freshNote = _notesService.GetActiveNote(noteOwnerId); }
                            if (freshNote == null) return;

                            using (var dlg = new NoteViewDialog(freshNote, _currentUserId, _notesService, ownerPfp))
                            {
                                dlg.ShowDialog(this);

                                if (dlg.ReplyRequested)
                                {
                                    lstConversations.SelectedIndex = noteTileIdx;

                                    if (txtMessage != null)
                                    {
                                        txtMessage.Text           = $"↩ Note: \"{freshNote.NoteText}\" — ";
                                        txtMessage.Focus();
                                        txtMessage.SelectionStart = txtMessage.Text.Length;
                                    }
                                }
                            }
                        };

                        tile.Controls.Add(lblNote);
                    }
                }
                catch { /* never crash the list */ }
            }



            int capturedIdx    = chatIndex;
            int capturedChatId = chat.ChatId;

            EventHandler onEnter = (s, e) =>
            {
                if (capturedChatId != _currentChatId)
                    tile.BackColor = _currentTheme == "Light" ? Color.FromArgb(235, 240, 250) : Color.FromArgb(20, 28, 48);
            };
            EventHandler onLeave = (s, e) =>
            {
                if (capturedChatId != _currentChatId)
                    tile.BackColor = palette["PanelColor"];
            };
            EventHandler onClick = (s, e) =>
                lstConversations.SelectedIndex = capturedIdx;

            tile.MouseEnter += onEnter;
            tile.MouseLeave += onLeave;
            tile.Click      += onClick;

            foreach (Control c in tile.Controls)
            {
                c.MouseEnter += onEnter;
                c.MouseLeave += onLeave;
                c.Click      += onClick;
                c.Cursor      = Cursors.Hand;
            }

            return tile;
        }

        private Color GetAvatarColor(string name)
        {
            Color[] palette =
            {
                Color.FromArgb(79,  142, 247),
                Color.FromArgb(124, 92,  252),
                Color.FromArgb(76,  175, 138),
                Color.FromArgb(234, 113, 76),
                Color.FromArgb(220, 60,  100),
                Color.FromArgb(0,   188, 212),
                Color.FromArgb(233, 30,  99),
                Color.FromArgb(139, 195, 74),
            };
            if (string.IsNullOrEmpty(name)) return palette[0];
            return palette[Math.Abs(name[0]) % palette.Length];
        }

        private GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.Left,      rect.Top,        d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Top,        d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d,   0, 90);
            path.AddArc(rect.Left,      rect.Bottom - d, d, d,  90, 90);
            path.CloseFigure();
            return path;
        }

        // =========================================================
        // TITLE BAR INTERACTION
        // =========================================================
        private void TitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                _dragStartPoint = e.Location;
        }

        private void TitleBar_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left
             && WindowState != FormWindowState.Maximized)
            {
                this.Left += e.X - _dragStartPoint.X;
                this.Top  += e.Y - _dragStartPoint.Y;
            }
        }

        private void btnTitleClose_Click(object sender, EventArgs e)
        {
            _pollTimer.Stop();
            this.Close();
        }

        private void btnTitleMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnTitleMaximize_Click(object sender, EventArgs e)
        {
            this.WindowState = this.WindowState == FormWindowState.Maximized
                ? FormWindowState.Normal
                : FormWindowState.Maximized;
            btnTitleMaximize.Text = this.WindowState == FormWindowState.Maximized ? "▐▌" : "□";
        }
    }
}