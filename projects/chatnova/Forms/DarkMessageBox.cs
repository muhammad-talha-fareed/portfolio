using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace ChatNova.Forms
{
    /// <summary>
    /// Dark-themed replacement for System.Windows.Forms.MessageBox.
    /// Supports Info, Error, and Confirm (Yes/No) modes.
    /// </summary>
    public class DarkMessageBox : Form
    {
        // ── Palette ─────────────────────────────────────────────────────────
        private static readonly Color BG         = Color.FromArgb(15,  18,  28);
        private static readonly Color SURFACE    = Color.FromArgb(22,  27,  36);
        private static readonly Color BORDER_COL = Color.FromArgb(38,  50,  78);
        private static readonly Color ACCENT     = Color.FromArgb(79, 142, 247);
        private static readonly Color TEXT_PRI   = Color.FromArgb(232, 236, 242);
        private static readonly Color TEXT_MUT   = Color.FromArgb(107, 122, 153);
        private static readonly Color DANGER     = Color.FromArgb(220,  60,  60);
        private static readonly Color SUCCESS    = Color.FromArgb( 76, 175, 138);

        public enum Mode { Info, Error, Confirm }

        // ── Controls ────────────────────────────────────────────────────────
        private Panel      pnlTitleBar;
        private Label      lblTitle;
        private Button     btnX;
        private Label      lblIcon;
        private Label      lblMessage;
        private Guna2Button btnPrimary;
        private Guna2Button btnSecondary;   // only shown for Confirm mode

        private Point _drag;

        // ── Static helpers ──────────────────────────────────────────────────

        public static void ShowInfo(IWin32Window owner, string message, string title = "ChatNova")
            => Run(owner, title, message, Mode.Info);

        public static void ShowError(IWin32Window owner, string message, string title = "Error")
            => Run(owner, title, message, Mode.Error);

        public static DialogResult ShowConfirm(IWin32Window owner, string message, string title = "Confirm")
            => Run(owner, title, message, Mode.Confirm);

        private static DialogResult Run(IWin32Window owner, string title, string message, Mode mode)
        {
            using (var dlg = new DarkMessageBox(title, message, mode))
                return dlg.ShowDialog(owner);
        }

        // ── Constructor ─────────────────────────────────────────────────────
        public DarkMessageBox(string title, string message, Mode mode = Mode.Info)
        {
            var theme = ChatNova.Helpers.ThemeManager.CurrentTheme;
            var palette = ChatNova.Helpers.ThemeManager.GetColors(theme);
            bool isLight = theme == "Light";

            // ── Form ────────────────────────────────────────────────────────
            this.Text            = title;
            this.ClientSize      = new Size(420, 210);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor       = palette["BackColor"];
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;

            using (var path = RoundedRect(new Rectangle(0, 0, ClientSize.Width, ClientSize.Height), 12))
                this.Region = new Region(path);

            this.Paint += (s, e) =>
            {
                using (var path = RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 12))
                using (var pen = new Pen(palette["BorderColor"], 1f))
                    e.Graphics.DrawPath(pen, path);
            };

            // ── Title bar ───────────────────────────────────────────────────
            pnlTitleBar           = new Panel();
            pnlTitleBar.Height    = 40;
            pnlTitleBar.Dock      = DockStyle.Top;
            pnlTitleBar.BackColor = isLight ? palette["SurfaceColor"] : Color.FromArgb(10, 13, 22);
            pnlTitleBar.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) _drag = e.Location; };
            pnlTitleBar.MouseMove += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                { this.Left += e.X - _drag.X; this.Top += e.Y - _drag.Y; }
            };

            lblTitle           = new Label();
            lblTitle.Text      = title;
            lblTitle.ForeColor = palette["AccentColor"];
            lblTitle.Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblTitle.Location  = new Point(14, 0);
            lblTitle.Size      = new Size(300, 40);
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.BackColor = Color.Transparent;

            btnX           = new Button();
            btnX.Text      = "✕";
            btnX.Size      = new Size(40, 40);
            btnX.Location  = new Point(380, 0);
            btnX.FlatStyle = FlatStyle.Flat;
            btnX.FlatAppearance.BorderSize         = 0;
            btnX.FlatAppearance.MouseOverBackColor = isLight ? Color.FromArgb(240, 80, 80) : Color.FromArgb(180, 40, 40);
            btnX.BackColor = Color.Transparent;
            btnX.ForeColor = palette["MutedText"];
            btnX.Font      = new Font("Segoe UI", 11f);
            btnX.Cursor    = Cursors.Hand;
            btnX.Click    += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            pnlTitleBar.Controls.Add(lblTitle);
            pnlTitleBar.Controls.Add(btnX);

            // ── Icon ────────────────────────────────────────────────────────
            lblIcon           = new Label();
            lblIcon.Font      = new Font("Segoe UI Emoji", 24f);
            lblIcon.Location  = new Point(20, 52);
            lblIcon.Size      = new Size(52, 52);
            lblIcon.TextAlign = ContentAlignment.MiddleCenter;
            lblIcon.BackColor = Color.Transparent;

            switch (mode)
            {
                case Mode.Error:
                    lblIcon.Text      = "⛔";
                    lblTitle.ForeColor = DANGER;
                    break;
                case Mode.Confirm:
                    lblIcon.Text      = "❓";
                    lblTitle.ForeColor = Color.FromArgb(234, 179, 64);
                    break;
                default:
                    lblIcon.Text = "ℹ";
                    break;
            }

            // ── Message ─────────────────────────────────────────────────────
            lblMessage           = new Label();
            lblMessage.Text      = message;
            lblMessage.ForeColor = palette["ForeColor"];
            lblMessage.Font      = new Font("Segoe UI", 10f);
            lblMessage.Location  = new Point(80, 52);
            lblMessage.Size      = new Size(322, 80);
            lblMessage.BackColor = Color.Transparent;
            lblMessage.AutoSize  = false;
            // Wrap long text
            int measuredH = TextRenderer.MeasureText(message, lblMessage.Font,
                new Size(322, 0), TextFormatFlags.WordBreak).Height;
            lblMessage.Size = new Size(322, Math.Max(60, measuredH + 10));

            // Resize form to fit message
            int formH = 40 + 18 + lblMessage.Height + 10 + 46 + 16;
            this.ClientSize = new Size(420, Math.Max(190, formH));
            lblMessage.Location = new Point(80, 52);

            // ── Buttons ─────────────────────────────────────────────────────
            int btnY = this.ClientSize.Height - 52;

            btnPrimary                     = new Guna2Button();
            btnPrimary.Font                = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnPrimary.ForeColor           = Color.White;
            btnPrimary.BorderRadius        = 8;
            btnPrimary.BorderThickness     = 0;
            btnPrimary.Animated            = true;
            btnPrimary.Size                = new Size(90, 36);

            if (mode == Mode.Confirm)
            {
                btnPrimary.Text                 = "Yes";
                btnPrimary.FillColor            = DANGER;
                btnPrimary.HoverState.FillColor = Color.FromArgb(240, 80, 80);
                btnPrimary.PressedColor         = Color.FromArgb(160, 30, 30);
                btnPrimary.Location             = new Point(218, btnY);
                btnPrimary.Click               += (s, e) => { DialogResult = DialogResult.Yes; Close(); };

                btnSecondary                     = new Guna2Button();
                btnSecondary.Text                = "No";
                btnSecondary.Font                = new Font("Segoe UI", 9.5f);
                btnSecondary.ForeColor           = palette["MutedText"];
                btnSecondary.FillColor           = palette["SurfaceColor"];
                btnSecondary.HoverState.FillColor= isLight ? Color.FromArgb(220, 230, 245) : Color.FromArgb(30, 38, 58);
                btnSecondary.BorderColor         = palette["BorderColor"];
                btnSecondary.BorderThickness     = 1;
                btnSecondary.BorderRadius        = 8;
                btnSecondary.Animated            = true;
                btnSecondary.Location            = new Point(316, btnY);
                btnSecondary.Size                = new Size(90, 36);
                btnSecondary.Click              += (s, e) => { DialogResult = DialogResult.No; Close(); };
                this.Controls.Add(btnSecondary);
            }
            else
            {
                btnPrimary.Text                 = "OK";
                btnPrimary.FillColor            = palette["AccentColor"];
                btnPrimary.HoverState.FillColor = isLight ? Color.FromArgb(100, 160, 255) : Color.FromArgb(100, 160, 255); // Can be improved
                btnPrimary.PressedColor         = Color.FromArgb(55, 110, 220);
                btnPrimary.Location             = new Point(316, btnY);
                btnPrimary.Click               += (s, e) => { DialogResult = DialogResult.OK; Close(); };
            }

            // ── Assemble ────────────────────────────────────────────────────
            this.Controls.Add(pnlTitleBar);
            this.Controls.Add(lblIcon);
            this.Controls.Add(lblMessage);
            this.Controls.Add(btnPrimary);

            // Re-apply region after resize
            this.RegionChanged += (s, e) => { };
            using (var path = RoundedRect(new Rectangle(0, 0, ClientSize.Width, ClientSize.Height), 12))
                this.Region = new Region(path);

            // Keyboard: Enter = primary, Escape = cancel
            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { btnPrimary.PerformClick(); }
                if (e.KeyCode == Keys.Escape) { DialogResult = DialogResult.Cancel; Close(); }
            };
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(r.Left,      r.Top,          d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top,          d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d,   d, d,   0, 90);
            path.AddArc(r.Left,      r.Bottom - d,   d, d,  90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
