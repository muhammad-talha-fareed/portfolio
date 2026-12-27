using ChatNova.Forms;
using ChatNova.Helpers;
using ChatNova.Services;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ChatNova.Forms
{
    /// <summary>
    /// KPI Analytics Dashboard — displays real-time statistics from the ChatNova database.
    /// Auto-refreshes every 30 seconds via an internal Timer.
    /// Applies ThemeManager colors on load and respects the current app theme.
    /// </summary>
    public partial class AnalyticsForm : Form
    {
        // ── Fields ─────────────────────────────────────────────────
        private readonly AnalyticsService _analyticsService;
        private readonly string           _currentTheme;
        private System.Windows.Forms.Timer _refreshTimer;

        // ── Value labels (KPI cards — 8 main cards) ───────────────
        private Label _valTotalUsers;
        private Label _valActiveUsers;
        private Label _valTotalChats;
        private Label _valTotalMessages;
        private Label _valMessagesToday;
        private Label _valTotalGroups;
        private Label _valTotalNotes;
        private Label _valTotalContacts;

        // ── Most Active User labels ────────────────────────────────
        private Label _valMostActiveUser;
        private Label _valMostActiveCount;

        // ── Recent Activity labels ─────────────────────────────────
        private Label _valLast24h;
        private Label _valLast7d;
        private Label _valLast30d;

        // ─────────────────────────────────────────────────────────
        // CONSTRUCTOR
        // ─────────────────────────────────────────────────────────

        /// <summary>
        /// Initializes the Analytics Dashboard.
        /// </summary>
        /// <param name="currentTheme">
        ///   "Dark" or "Light" — passed from ChatForm's current theme field.
        /// </param>
        public AnalyticsForm(string currentTheme)
        {
            InitializeComponent();

            _currentTheme    = currentTheme ?? "Dark";
            _analyticsService = new AnalyticsService();

            BuildUI();
        }

        // ─────────────────────────────────────────────────────────
        // FORM LOAD
        // ─────────────────────────────────────────────────────────

        private void AnalyticsForm_Load(object sender, EventArgs e)
        {
            ApplyTheme(_currentTheme);
            LoadAllKPIs();

            // Auto-refresh every 30 seconds
            _refreshTimer          = new System.Windows.Forms.Timer();
            _refreshTimer.Interval = 30000;
            _refreshTimer.Tick    += (s, ev) => LoadAllKPIs();
            _refreshTimer.Start();
        }

        private void AnalyticsForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _refreshTimer?.Stop();
            _refreshTimer?.Dispose();
        }

        // ─────────────────────────────────────────────────────────
        // BUILD UI  (all controls built in code — thin Designer)
        // ─────────────────────────────────────────────────────────

        private void BuildUI()
        {
            var palette = ThemeManager.GetColors(_currentTheme);

            // ── Form chrome ──────────────────────────────────────
            this.Text            = "Analytics Dashboard";
            this.BackColor       = palette["BackColor"];
            this.ForeColor       = palette["ForeColor"];
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.MinimumSize     = new Size(900, 620);
            this.MaximizeBox     = false;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.Font            = new Font("Segoe UI", 9f);

            // ── Header bar ───────────────────────────────────────
            var pnlHeader = new Guna2Panel
            {
                Dock            = DockStyle.Top,
                Height          = 56,
                FillColor       = palette["SurfaceColor"],
                BorderRadius    = 0,
                BorderThickness = 0,
                Name            = "pnlHeader"
            };

            var lblTitle = new Label
            {
                Text      = "📊  Analytics Dashboard",
                ForeColor = palette["ForeColor"],
                Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
                Location  = new Point(16, 0),
                Size      = new Size(420, 56),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent,
                Name      = "lblDashboardTitle"
            };

            var btnRefresh = new Guna2Button
            {
                Text              = "⟳  Refresh",
                Font              = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor         = Color.White,
                FillColor         = palette["AccentColor"],
                BorderRadius      = 8,
                BorderThickness   = 0,
                Animated          = true,
                Size              = new Size(110, 34),
                Anchor            = AnchorStyles.Top | AnchorStyles.Right,
                Name              = "btnRefresh"
            };
            btnRefresh.Location = new Point(pnlHeader.Width - 126, 11);
            btnRefresh.Anchor   = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.Click   += (s, e) => LoadAllKPIs();
            btnRefresh.HoverState.FillColor = ControlPaint.Light(palette["AccentColor"], 0.1f);

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(btnRefresh);

            // ── KPI card grid (FlowLayoutPanel) ──────────────────
            var flowKpi = new FlowLayoutPanel
            {
                Dock        = DockStyle.Top,
                Height      = 230,
                AutoScroll  = false,
                WrapContents = true,
                BackColor   = palette["BackColor"],
                Padding     = new Padding(14, 14, 0, 0),
                Name        = "flowKpi"
            };

            // Build 8 KPI cards
            _valTotalUsers    = AddKpiCard(flowKpi, "Total Users",     palette);
            _valActiveUsers   = AddKpiCard(flowKpi, "Active Users",    palette);
            _valTotalChats    = AddKpiCard(flowKpi, "Total Chats",     palette);
            _valTotalMessages = AddKpiCard(flowKpi, "Total Messages",  palette);
            _valMessagesToday = AddKpiCard(flowKpi, "Messages Today",  palette);
            _valTotalGroups   = AddKpiCard(flowKpi, "Total Groups",    palette);
            _valTotalNotes    = AddKpiCard(flowKpi, "Active Notes",    palette);
            _valTotalContacts = AddKpiCard(flowKpi, "Total Contacts",  palette);

            // ── Bottom section container ─────────────────────────
            var pnlBottom = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = palette["BackColor"],
                Padding   = new Padding(14, 12, 14, 14),
                Name      = "pnlBottom"
            };

            // ── Most Active User panel (left half) ───────────────
            var pnlMostActive = new Guna2Panel
            {
                Location        = new Point(14, 12),
                Size            = new Size(408, 160),
                FillColor       = palette["SurfaceColor"],
                BorderRadius    = 10,
                BorderThickness = 1,
                BorderColor     = palette["BorderColor"],
                Name            = "pnlMostActive"
            };

            var lblMostActiveTitle = new Label
            {
                Text      = "🏆  Most Active User",
                ForeColor = palette["MutedText"],
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                Location  = new Point(16, 14),
                Size      = new Size(360, 22),
                BackColor = Color.Transparent,
                Name      = "lblMostActiveTitle"
            };

            var lblMostActiveUserCaption = new Label
            {
                Text      = "Username",
                ForeColor = palette["MutedText"],
                Font      = new Font("Segoe UI", 9f),
                Location  = new Point(16, 50),
                Size      = new Size(200, 18),
                BackColor = Color.Transparent
            };

            _valMostActiveUser = new Label
            {
                Text      = "—",
                ForeColor = palette["ForeColor"],
                Font      = new Font("Segoe UI", 20f, FontStyle.Bold),
                Location  = new Point(16, 68),
                Size      = new Size(360, 36),
                BackColor = Color.Transparent,
                Name      = "valMostActiveUser"
            };

            var lblMsgCountCaption = new Label
            {
                Text      = "Messages sent:",
                ForeColor = palette["MutedText"],
                Font      = new Font("Segoe UI", 9f),
                Location  = new Point(16, 112),
                Size      = new Size(120, 18),
                BackColor = Color.Transparent
            };

            _valMostActiveCount = new Label
            {
                Text      = "—",
                ForeColor = palette["AccentColor"],
                Font      = new Font("Segoe UI", 13f, FontStyle.Bold),
                Location  = new Point(140, 110),
                Size      = new Size(200, 22),
                BackColor = Color.Transparent,
                Name      = "valMostActiveCount"
            };

            pnlMostActive.Controls.Add(lblMostActiveTitle);
            pnlMostActive.Controls.Add(lblMostActiveUserCaption);
            pnlMostActive.Controls.Add(_valMostActiveUser);
            pnlMostActive.Controls.Add(lblMsgCountCaption);
            pnlMostActive.Controls.Add(_valMostActiveCount);

            // ── Recent Activity panel (right half) ───────────────
            var pnlRecent = new Guna2Panel
            {
                Location        = new Point(436, 12),
                Size            = new Size(422, 160),
                FillColor       = palette["SurfaceColor"],
                BorderRadius    = 10,
                BorderThickness = 1,
                BorderColor     = palette["BorderColor"],
                Name            = "pnlRecent",
                Anchor          = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            var lblRecentTitle = new Label
            {
                Text      = "📈  Recent Activity",
                ForeColor = palette["MutedText"],
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                Location  = new Point(16, 14),
                Size      = new Size(380, 22),
                BackColor = Color.Transparent,
                Name      = "lblRecentTitle"
            };

            // Row 1 — Last 24 hours
            var lblCaption24h = new Label
            {
                Text      = "Last 24 hours:",
                ForeColor = palette["MutedText"],
                Font      = new Font("Segoe UI", 9f),
                Location  = new Point(16, 52),
                Size      = new Size(160, 20),
                BackColor = Color.Transparent
            };
            _valLast24h = new Label
            {
                Text      = "—",
                ForeColor = palette["AccentColor"],
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                Location  = new Point(180, 52),
                Size      = new Size(200, 20),
                BackColor = Color.Transparent,
                Name      = "valLast24h"
            };

            // Row 2 — Last 7 days
            var lblCaption7d = new Label
            {
                Text      = "Last 7 days:",
                ForeColor = palette["MutedText"],
                Font      = new Font("Segoe UI", 9f),
                Location  = new Point(16, 84),
                Size      = new Size(160, 20),
                BackColor = Color.Transparent
            };
            _valLast7d = new Label
            {
                Text      = "—",
                ForeColor = palette["AccentColor"],
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                Location  = new Point(180, 84),
                Size      = new Size(200, 20),
                BackColor = Color.Transparent,
                Name      = "valLast7d"
            };

            // Row 3 — Last 30 days
            var lblCaption30d = new Label
            {
                Text      = "Last 30 days:",
                ForeColor = palette["MutedText"],
                Font      = new Font("Segoe UI", 9f),
                Location  = new Point(16, 116),
                Size      = new Size(160, 20),
                BackColor = Color.Transparent
            };
            _valLast30d = new Label
            {
                Text      = "—",
                ForeColor = palette["AccentColor"],
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                Location  = new Point(180, 116),
                Size      = new Size(200, 20),
                BackColor = Color.Transparent,
                Name      = "valLast30d"
            };

            pnlRecent.Controls.Add(lblRecentTitle);
            pnlRecent.Controls.Add(lblCaption24h);
            pnlRecent.Controls.Add(_valLast24h);
            pnlRecent.Controls.Add(lblCaption7d);
            pnlRecent.Controls.Add(_valLast7d);
            pnlRecent.Controls.Add(lblCaption30d);
            pnlRecent.Controls.Add(_valLast30d);

            pnlBottom.Controls.Add(pnlMostActive);
            pnlBottom.Controls.Add(pnlRecent);

            // ── Footer status bar ─────────────────────────────────
            var pnlFooter = new Panel
            {
                Dock      = DockStyle.Bottom,
                Height    = 26,
                BackColor = palette["SurfaceColor"],
                Name      = "pnlFooter"
            };
            var lblRefreshNote = new Label
            {
                Text      = "Auto-refreshes every 30 seconds",
                ForeColor = palette["MutedText"],
                Font      = new Font("Segoe UI", 7.5f),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                Name      = "lblRefreshNote"
            };
            pnlFooter.Controls.Add(lblRefreshNote);

            // ── Assemble form (Bottom first, Fill, then Top docks) ─
            this.Controls.Add(pnlBottom);
            this.Controls.Add(pnlFooter);
            this.Controls.Add(flowKpi);
            this.Controls.Add(pnlHeader);
        }

        // ─────────────────────────────────────────────────────────
        // HELPER: Build one KPI card and return its value label
        // ─────────────────────────────────────────────────────────

        private Label AddKpiCard(FlowLayoutPanel flow,
                                  string title,
                                  Dictionary<string, Color> palette)
        {
            var card = new Guna2Panel
            {
                Size            = new Size(192, 96),
                FillColor       = palette["SurfaceColor"],
                BorderRadius    = 10,
                BorderThickness = 1,
                BorderColor     = palette["BorderColor"],
                Margin          = new Padding(0, 0, 12, 12),
                Name            = "card_" + title.Replace(" ", "")
            };

            var lblTitle = new Label
            {
                Text      = title,
                ForeColor = palette["MutedText"],
                Font      = new Font("Segoe UI", 9f),
                Location  = new Point(12, 10),
                Size      = new Size(168, 18),
                BackColor = Color.Transparent
            };

            var lblValue = new Label
            {
                Text      = "—",
                ForeColor = palette["ForeColor"],
                Font      = new Font("Segoe UI", 22f, FontStyle.Bold),
                Location  = new Point(12, 32),
                Size      = new Size(168, 50),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft,
                Name      = "val_" + title.Replace(" ", "")
            };

            card.Controls.Add(lblTitle);
            card.Controls.Add(lblValue);
            flow.Controls.Add(card);

            return lblValue;
        }

        // ─────────────────────────────────────────────────────────
        // LOAD ALL KPIs
        // ─────────────────────────────────────────────────────────

        /// <summary>
        /// Fetches all KPI data from AnalyticsService and updates every value label.
        /// Shows a DarkMessageBox if the service returns null (DB error).
        /// </summary>
        private void LoadAllKPIs()
        {
            try
            {
                var stats = _analyticsService.GetAllStats();

                if (stats == null)
                {
                    DarkMessageBox.ShowError(this,
                        "Could not load analytics data.",
                        "Analytics Error");
                    return;
                }

                // Null-guard every label — controls may not yet exist on first call
                if (_valTotalUsers    != null) _valTotalUsers.Text    = stats.TotalUsers.ToString("N0");
                if (_valActiveUsers   != null) _valActiveUsers.Text   = stats.ActiveUsers.ToString("N0");
                if (_valTotalChats    != null) _valTotalChats.Text    = stats.TotalChats.ToString("N0");
                if (_valTotalMessages != null) _valTotalMessages.Text = stats.TotalMessages.ToString("N0");
                if (_valMessagesToday != null) _valMessagesToday.Text = stats.MessagesToday.ToString("N0");
                if (_valTotalGroups   != null) _valTotalGroups.Text   = stats.TotalGroups.ToString("N0");
                if (_valTotalNotes    != null) _valTotalNotes.Text    = stats.TotalNotes.ToString("N0");
                if (_valTotalContacts != null) _valTotalContacts.Text = stats.TotalContacts.ToString("N0");

                if (_valMostActiveUser  != null) _valMostActiveUser.Text  = stats.MostActiveUsername;
                if (_valMostActiveCount != null) _valMostActiveCount.Text = stats.MostActiveUserCount.ToString("N0");

                if (_valLast24h != null) _valLast24h.Text = stats.MessagesToday.ToString("N0");
                if (_valLast7d  != null) _valLast7d.Text  = stats.MessagesThisWeek.ToString("N0");
                if (_valLast30d != null) _valLast30d.Text = stats.MessagesThisMonth.ToString("N0");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[AnalyticsForm.LoadAllKPIs] " + ex.Message);
                DarkMessageBox.ShowError(this, "Error refreshing analytics: " + ex.Message, "Analytics Error");
            }
        }

        // ─────────────────────────────────────────────────────────
        // APPLY THEME  (recursive — mirrors ChatForm pattern)
        // ─────────────────────────────────────────────────────────

        /// <summary>
        /// Applies the specified theme palette to every control on this form, recursively.
        /// Matches the ThemeManager.Apply recursive pattern used in ChatForm.
        /// </summary>
        private void ApplyTheme(string theme)
        {
            try
            {
                ThemeManager.Apply(this, theme);
                ApplyGunaTheme(this.Controls, theme);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[AnalyticsForm.ApplyTheme] " + ex.Message);
            }
        }

        /// <summary>
        /// Recursively applies theme colors to Guna2Panel and Guna2Button controls
        /// (ThemeManager.Apply does not reach Guna internals automatically).
        /// </summary>
        private void ApplyGunaTheme(Control.ControlCollection controls, string theme)
        {
            var palette = ThemeManager.GetColors(theme);

            foreach (Control ctrl in controls)
            {
                try
                {
                    if (ctrl is Guna2Panel gp)
                    {
                        gp.FillColor       = palette["SurfaceColor"];
                        gp.BorderColor     = palette["BorderColor"];
                    }
                    else if (ctrl is Guna2Button gb)
                    {
                        gb.FillColor = palette["AccentColor"];
                        gb.ForeColor = Color.White;
                        gb.HoverState.FillColor = ControlPaint.Light(palette["AccentColor"], 0.1f);
                    }
                    else if (ctrl is Label lbl && lbl.BackColor != Color.Transparent)
                    {
                        lbl.BackColor = palette["SurfaceColor"];
                    }

                    // Recurse
                    if (ctrl.Controls.Count > 0)
                        ApplyGunaTheme(ctrl.Controls, theme);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("[AnalyticsForm.ApplyGunaTheme] " + ctrl.Name + ": " + ex.Message);
                }
            }
        }
    }
}
