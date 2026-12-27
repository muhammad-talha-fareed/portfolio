using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace ChatNova.Forms
{
    /// <summary>
    /// Dark-themed replacement for Microsoft.VisualBasic.Interaction.InputBox.
    /// Usage: var dlg = new DarkInputDialog("Title", "Prompt", "default");
    ///        if (dlg.ShowDialog() == DialogResult.OK) use dlg.InputText;
    /// </summary>
    public class DarkInputDialog : Form
    {
        // ── Colors ──────────────────────────────────────────────────────────
        private static readonly Color BG         = Color.FromArgb(15,  18,  28);
        private static readonly Color SURFACE    = Color.FromArgb(22,  27,  36);
        private static readonly Color BORDER_COL = Color.FromArgb(38,  50,  78);
        private static readonly Color ACCENT     = Color.FromArgb(79, 142, 247);
        private static readonly Color TEXT_PRI   = Color.FromArgb(232, 236, 242);
        private static readonly Color TEXT_MUT   = Color.FromArgb(107, 122, 153);

        // ── Controls ────────────────────────────────────────────────────────
        private Panel          pnlTitleBar;
        private Label          lblTitle;
        private Button         btnX;
        private Label          lblPrompt;
        private Guna2TextBox   txtInput;
        private Guna2Button    btnOK;
        private Guna2Button    btnCancel;

        // ── Drag ────────────────────────────────────────────────────────────
        private Point _drag;

        /// <summary>Text entered by the user (valid when DialogResult == OK).</summary>
        public string InputText => txtInput.Text.Trim();

        public DarkInputDialog(string title, string prompt, string defaultText = "")
        {
            var theme = ChatNova.Helpers.ThemeManager.CurrentTheme;
            var palette = ChatNova.Helpers.ThemeManager.GetColors(theme);
            bool isLight = theme == "Light";

            // ── Form ────────────────────────────────────────────────────────
            this.Text            = title;
            this.ClientSize      = new Size(420, 200);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor       = palette["BackColor"];
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;

            // Rounded border via Region
            using (var path = RoundedRect(new Rectangle(0, 0, ClientSize.Width, ClientSize.Height), 12))
                this.Region = new Region(path);

            // Paint 1px accent border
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
            lblTitle.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) _drag = e.Location; };
            lblTitle.MouseMove += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                { this.Left += e.X - _drag.X; this.Top += e.Y - _drag.Y; }
            };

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

            // ── Prompt label ────────────────────────────────────────────────
            lblPrompt           = new Label();
            lblPrompt.Text      = prompt;
            lblPrompt.ForeColor = palette["MutedText"];
            lblPrompt.Font      = new Font("Segoe UI", 9.5f);
            lblPrompt.Location  = new Point(24, 54);
            lblPrompt.Size      = new Size(372, 22);
            lblPrompt.BackColor = Color.Transparent;

            // ── Text input ──────────────────────────────────────────────────
            txtInput                    = new Guna2TextBox();
            txtInput.Text               = defaultText;
            txtInput.FillColor          = palette["InputBack"];
            txtInput.BorderColor        = palette["BorderColor"];
            txtInput.ForeColor          = palette["ForeColor"];
            txtInput.Font               = new Font("Segoe UI", 10.5f);
            txtInput.BorderRadius       = 8;
            txtInput.BorderThickness    = 1;
            txtInput.Location           = new Point(24, 82);
            txtInput.Size               = new Size(372, 42);
            txtInput.KeyDown           += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; AcceptInput(); }
                if (e.KeyCode == Keys.Escape) { DialogResult = DialogResult.Cancel; Close(); }
            };

            // ── Buttons ─────────────────────────────────────────────────────
            btnOK                     = new Guna2Button();
            btnOK.Text                = "OK";
            btnOK.Font                = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            btnOK.ForeColor           = Color.White;
            btnOK.FillColor           = palette["AccentColor"];
            btnOK.HoverState.FillColor= isLight ? Color.FromArgb(100, 160, 255) : Color.FromArgb(100, 160, 255);
            btnOK.PressedColor        = Color.FromArgb(55, 110, 220);
            btnOK.BorderRadius        = 8;
            btnOK.BorderThickness     = 0;
            btnOK.Animated            = true;
            btnOK.Location            = new Point(224, 142);
            btnOK.Size                = new Size(82, 36);
            btnOK.Click              += (s, e) => AcceptInput();

            btnCancel                     = new Guna2Button();
            btnCancel.Text                = "Cancel";
            btnCancel.Font                = new Font("Segoe UI", 9.5f);
            btnCancel.ForeColor           = palette["MutedText"];
            btnCancel.FillColor           = palette["SurfaceColor"];
            btnCancel.HoverState.FillColor= isLight ? Color.FromArgb(220, 230, 245) : Color.FromArgb(30, 38, 58);
            btnCancel.BorderColor         = palette["BorderColor"];
            btnCancel.BorderThickness     = 1;
            btnCancel.BorderRadius        = 8;
            btnCancel.Animated            = true;
            btnCancel.Location            = new Point(314, 142);
            btnCancel.Size                = new Size(82, 36);
            btnCancel.Click              += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            // ── Assemble ─────────────────────────────────────────────────────
            this.Controls.Add(pnlTitleBar);
            this.Controls.Add(lblPrompt);
            this.Controls.Add(txtInput);
            this.Controls.Add(btnOK);
            this.Controls.Add(btnCancel);

            this.ActiveControl = txtInput;
        }

        private void AcceptInput()
        {
            DialogResult = DialogResult.OK;
            Close();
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
