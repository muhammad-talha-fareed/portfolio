using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ChatNova.Models;
using ChatNova.Services;
using Guna.UI2.WinForms;

namespace ChatNova.Forms
{
    /// <summary>
    /// Feature 8 — Note View Dialog.
    /// Shows a contact's note with Like/Reply, or own note with Delete + likers.
    /// </summary>
    public class NoteViewDialog : Form
    {
        // ── Public outputs ──────────────────────────────────────────────────
        public bool   ReplyRequested { get; private set; } = false;
        public bool   NoteDeleted    { get; private set; } = false;
        public string NoteText       { get; private set; }

        // ── State ────────────────────────────────────────────────────────────
        private UserNote          _note;
        private readonly int      _currentUserId;
        private readonly bool     _isMyNote;
        private readonly NotesService _notesService;
        private readonly string   _theme;
        private readonly byte[]   _profilePicture;   // optional — drawn in avatar

        // ── Dynamic controls ─────────────────────────────────────────────────
        private Point _drag;

        // Layout constants (client-area relative)
        private const int TITLE_H = 44;
        private const int FORM_W  = 390;

        // ─────────────────────────────────────────────────────────────────────
        /// <param name="profilePicture">Optional JPEG/PNG bytes for the avatar.</param>
        public NoteViewDialog(UserNote note, int currentUserId, NotesService notesService,
                              byte[] profilePicture = null)
        {
            _note           = note;
            _currentUserId  = currentUserId;
            _notesService   = notesService;
            _isMyNote       = (note.UserId == currentUserId);
            _theme          = ChatNova.Helpers.ThemeManager.CurrentTheme;
            NoteText        = note.NoteText;
            _profilePicture = profilePicture;
            BuildUI();
        }

        // ─────────────────────────────────────────────────────────────────────
        private void BuildUI()
        {
            var  palette = ChatNova.Helpers.ThemeManager.GetColors(_theme);
            bool isLight = _theme == "Light";

            // ── Form ─────────────────────────────────────────────────────────
            int formH = _isMyNote
                ? ((_note.Likers != null && _note.Likers.Count > 0) ? 360 : 320)
                : 310;

            this.Text            = "Note";
            this.ClientSize      = new Size(FORM_W, formH);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor       = palette["BackColor"];
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.TopMost         = true;

            this.Paint += (s, e) =>
            {
                using (var path = RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 14))
                using (var pen  = new Pen(palette["BorderColor"], 1f))
                    e.Graphics.DrawPath(pen, path);
            };

            this.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) _drag = e.Location; };
            this.MouseMove += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                    Location = new Point(Location.X + e.X - _drag.X, Location.Y + e.Y - _drag.Y);
            };

            // ── Title bar ─────────────────────────────────────────────────────
            var pnlTitle = new Panel
            {
                Height    = TITLE_H,
                Dock      = DockStyle.Top,
                BackColor = isLight ? palette["SurfaceColor"] : Color.FromArgb(10, 13, 22)
            };
            pnlTitle.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) _drag = e.Location; };
            pnlTitle.MouseMove += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                    Location = new Point(Location.X + e.X - _drag.X, Location.Y + e.Y - _drag.Y);
            };

            var lblTitle = new Label
            {
                Text      = _isMyNote ? "📝 My Note" : $"📝 {_note.Username ?? "Unknown"}'s Note",
                ForeColor = palette["AccentColor"],
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                Location  = new Point(14, 0),
                Size      = new Size(300, TITLE_H),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };

            var btnX = new Button
            {
                Text      = "✕",
                Size      = new Size(44, TITLE_H),
                Location  = new Point(FORM_W - 44, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = palette["MutedText"],
                Font      = new Font("Segoe UI", 11f),
                Cursor    = Cursors.Hand
            };
            btnX.FlatAppearance.BorderSize         = 0;
            btnX.FlatAppearance.MouseOverBackColor = isLight ? Color.FromArgb(240, 80, 80) : Color.FromArgb(180, 40, 40);
            btnX.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            pnlTitle.Controls.Add(lblTitle);
            pnlTitle.Controls.Add(btnX);
            this.Controls.Add(pnlTitle);

            // ── Avatar ────────────────────────────────────────────────────────
            const int AVT_SIZE = 60;
            var pnlAvatar = new Panel
            {
                Size      = new Size(AVT_SIZE, AVT_SIZE),
                Location  = new Point((FORM_W - AVT_SIZE) / 2, 58),
                BackColor = Color.Transparent
            };

            Color  avatarColor = GetAvatarColor(_note.Username ?? "?");
            string initials    = string.IsNullOrEmpty(_note.Username) ? "?" : _note.Username.Substring(0, 1).ToUpper();

            // Try to load profile picture
            Image profileImg = null;
            if (_profilePicture != null)
            {
                try
                {
                    using (var ms = new System.IO.MemoryStream(_profilePicture))
                    using (var tmp = Image.FromStream(ms))
                        profileImg = new Bitmap(tmp);
                }
                catch { }
            }

            pnlAvatar.Paint += (s, pe) =>
            {
                pe.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                // accent ring
                using (var pen = new Pen(palette["AccentColor"], 2.5f))
                    pe.Graphics.DrawEllipse(pen, 1, 1, AVT_SIZE - 3, AVT_SIZE - 3);

                if (profileImg != null)
                {
                    // clip to circle and draw photo
                    using (var gp = new GraphicsPath())
                    {
                        gp.AddEllipse(4, 4, AVT_SIZE - 8, AVT_SIZE - 8);
                        pe.Graphics.SetClip(gp);
                        pe.Graphics.DrawImage(profileImg, new Rectangle(4, 4, AVT_SIZE - 8, AVT_SIZE - 8));
                        pe.Graphics.ResetClip();
                    }
                }
                else
                {
                    pe.Graphics.FillEllipse(new SolidBrush(avatarColor), 4, 4, AVT_SIZE - 8, AVT_SIZE - 8);
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    pe.Graphics.DrawString(initials, new Font("Segoe UI", 18f, FontStyle.Bold),
                        Brushes.White, new RectangleF(4, 4, AVT_SIZE - 8, AVT_SIZE - 8), sf);
                }
            };
            this.Controls.Add(pnlAvatar);

            // ── Note text ─────────────────────────────────────────────────────
            var lblNote = new Label
            {
                Text      = $"\"{_note.NoteText}\"",
                Location  = new Point(20, 130),
                Size      = new Size(FORM_W - 40, 54),
                ForeColor = palette["ForeColor"],
                Font      = new Font("Segoe UI", 12f, FontStyle.Italic),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            this.Controls.Add(lblNote);

            // ── Expiry ────────────────────────────────────────────────────────
            var lblExpiry = new Label
            {
                Text      = _note.GetTimeRemaining(),
                Location  = new Point(20, 188),
                Size      = new Size(FORM_W - 40, 20),
                ForeColor = palette["MutedText"],
                Font      = new Font("Segoe UI", 8f),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            this.Controls.Add(lblExpiry);

            // ── Branch: own note vs contact note ─────────────────────────────
            if (_isMyNote)
                BuildOwnNoteSection(palette, isLight);
            else
                BuildContactNoteSection(palette, isLight);
        }

        // ── Own note: Likers + Delete ────────────────────────────────────────
        private void BuildOwnNoteSection(Dictionary<string, Color> palette, bool isLight)
        {
            // Likers display
            int likerY = 216;
            if (_note.Likers != null && _note.Likers.Count > 0)
            {
                var lblHeader = new Label
                {
                    Text      = $"❤️  Liked by {_note.LikeCount} {(_note.LikeCount == 1 ? "person" : "people")}:",
                    Location  = new Point(20, likerY),
                    Size      = new Size(FORM_W - 40, 20),
                    ForeColor = palette["MutedText"],
                    Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                    BackColor = Color.Transparent,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                this.Controls.Add(lblHeader);

                var lblLikers = new Label
                {
                    Text         = string.Join(",  ", _note.Likers),
                    Location     = new Point(20, likerY + 24),
                    Size         = new Size(FORM_W - 40, 36),
                    ForeColor    = palette["AccentColor"],
                    Font         = new Font("Segoe UI", 9f, FontStyle.Bold),
                    BackColor    = Color.Transparent,
                    AutoEllipsis = true,
                    TextAlign    = ContentAlignment.TopCenter
                };
                this.Controls.Add(lblLikers);
                likerY += 70;
            }
            else
            {
                var lblNoLikes = new Label
                {
                    Text      = "🤍  No likes yet",
                    Location  = new Point(20, likerY),
                    Size      = new Size(FORM_W - 40, 20),
                    ForeColor = palette["MutedText"],
                    Font      = new Font("Segoe UI", 8.5f, FontStyle.Italic),
                    BackColor = Color.Transparent,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                this.Controls.Add(lblNoLikes);
                likerY += 30;
            }

            // Delete button
            var btnDelete = new Guna2Button
            {
                Text            = "🗑  Delete My Note",
                Location        = new Point((FORM_W - 200) / 2, likerY + 8),
                Size            = new Size(200, 36),
                FillColor       = isLight ? Color.FromArgb(220, 60, 60) : Color.FromArgb(180, 40, 40),
                HoverState      = { FillColor = Color.FromArgb(200, 30, 30) },
                PressedColor    = Color.FromArgb(160, 20, 20),
                ForeColor       = Color.White,
                Font            = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                BorderRadius    = 10,
                BorderThickness = 0,
                Animated        = true,
                Cursor          = Cursors.Hand
            };
            btnDelete.Click += (s, e) =>
            {
                var confirm = DarkMessageBox.ShowConfirm(this, "Delete your note? This cannot be undone.", "Delete Note");
                if (confirm == DialogResult.Yes)
                {
                    _notesService.DeleteNote(_currentUserId);
                    NoteDeleted  = true;
                    DialogResult = DialogResult.OK;
                    Close();
                }
            };
            this.Controls.Add(btnDelete);
        }

        // ── Contact note: Like button (self-drawing) + Reply ─────────────────
        private void BuildContactNoteSection(Dictionary<string, Color> palette, bool isLight)
        {
            const int LIKE_Y   = 216;
            const int PILL_W   = 120;
            const int PILL_H   = 44;

            Color likedColor = Color.FromArgb(220, 60, 100);
            Color idleColor  = isLight ? Color.FromArgb(140, 150, 170) : Color.FromArgb(130, 145, 175);
            Color pillBg     = isLight ? Color.FromArgb(232, 238, 252) : Color.FromArgb(28, 36, 58);
            Color pillBorder = isLight ? Color.FromArgb(200, 210, 230) : Color.FromArgb(50, 65, 100);

            // Single panel — draws everything itself, zero child controls
            var pnlLike = new Panel
            {
                Location  = new Point((FORM_W - PILL_W) / 2, LIKE_Y),
                Size      = new Size(PILL_W, PILL_H),
                BackColor = Color.Transparent,
                Cursor    = Cursors.Hand
            };

            pnlLike.Paint += (s, pe) =>
            {
                var g = pe.Graphics;
                g.SmoothingMode              = SmoothingMode.AntiAlias;
                g.TextRenderingHint          = System.Drawing.Text.TextRenderingHint.AntiAlias;

                // Draw pill background
                using (var path = RoundedRect(new Rectangle(0, 0, PILL_W - 1, PILL_H - 1), 22))
                {
                    g.FillPath(new SolidBrush(pillBg), path);
                    g.DrawPath(new Pen(pillBorder, 1f), path);
                }

                Color heartColor = _note.IsLikedByMe ? likedColor : idleColor;
                string heartChar = _note.IsLikedByMe ? "\u2665" : "\u2661";  // ♥ or ♡
                string countText = _note.LikeCount > 0 ? _note.LikeCount.ToString() : "Like";

                // Heart glyph
                using (var f = new Font("Segoe UI", 17f, FontStyle.Bold))
                using (var b = new SolidBrush(heartColor))
                    g.DrawString(heartChar, f, b, new PointF(10, 6));

                // Count / "Like" text
                using (var f = new Font("Segoe UI", 10f, FontStyle.Bold))
                using (var b = new SolidBrush(heartColor))
                    g.DrawString(countText, f, b, new PointF(48, 13));
            };

            pnlLike.Click += (s, ev) =>
            {
                try
                {
                    bool nowLiked     = _notesService.ToggleLike(_note.NoteId, _currentUserId);
                    _note.IsLikedByMe = nowLiked;
                    _note.LikeCount   = nowLiked
                        ? _note.LikeCount + 1
                        : Math.Max(0, _note.LikeCount - 1);

                    pnlLike.Invalidate();  // triggers repaint → new heart + count drawn
                }
                catch
                {
                    // Use native MessageBox so it always appears on top of TopMost dialog
                    MessageBox.Show(
                        "Like feature requires the IUserNoteLikes table.\n\nPlease run Feature_Migrations.sql in SSMS first.",
                        "Migration Required",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            };

            // Hover highlight
            pnlLike.MouseEnter += (s, ev) => { pnlLike.BackColor = isLight ? Color.FromArgb(215, 225, 248) : Color.FromArgb(38, 50, 80); pnlLike.Invalidate(); };
            pnlLike.MouseLeave += (s, ev) => { pnlLike.BackColor = Color.Transparent; pnlLike.Invalidate(); };

            this.Controls.Add(pnlLike);

            // ── Reply button ──────────────────────────────────────────────────
            var btnReply = new Guna2Button
            {
                Text            = "\u21a9  Reply to Note",
                Location        = new Point((FORM_W - 200) / 2, LIKE_Y + 54),
                Size            = new Size(200, 36),
                FillColor       = palette["AccentColor"],
                HoverState      = { FillColor = Color.FromArgb(100, 160, 255) },
                PressedColor    = Color.FromArgb(55, 110, 220),
                ForeColor       = Color.White,
                Font            = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                BorderRadius    = 10,
                BorderThickness = 0,
                Animated        = true,
                Cursor          = Cursors.Hand
            };
            btnReply.Click += (s, e) => { ReplyRequested = true; DialogResult = DialogResult.OK; Close(); };
            this.Controls.Add(btnReply);
        }



        // ── Helpers ──────────────────────────────────────────────────────────
        private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            path.AddArc(bounds.X,                       bounds.Y,                        radius * 2, radius * 2, 180, 90);
            path.AddArc(bounds.Right  - radius * 2,     bounds.Y,                        radius * 2, radius * 2, 270, 90);
            path.AddArc(bounds.Right  - radius * 2,     bounds.Bottom - radius * 2,      radius * 2, radius * 2,   0, 90);
            path.AddArc(bounds.X,                       bounds.Bottom - radius * 2,      radius * 2, radius * 2,  90, 90);
            path.CloseFigure();
            return path;
        }

        private static Color GetAvatarColor(string name)
        {
            Color[] colors =
            {
                Color.FromArgb(79,  142, 247), Color.FromArgb(124, 92,  252),
                Color.FromArgb(76,  175, 138), Color.FromArgb(234, 113, 76),
                Color.FromArgb(220, 60,  100), Color.FromArgb(0,   188, 212),
                Color.FromArgb(233, 30,  99),  Color.FromArgb(139, 195, 74),
            };
            if (string.IsNullOrEmpty(name)) return colors[0];
            return colors[Math.Abs(name[0]) % colors.Length];
        }
    }
}
