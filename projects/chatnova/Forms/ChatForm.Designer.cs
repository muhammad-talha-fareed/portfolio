namespace ChatNova.Forms
{
    partial class ChatForm
    {
        private System.ComponentModel.IContainer components = null;

        // ── Original controls (kept — referenced in ChatForm.cs) ───────────
        private System.Windows.Forms.Label              lblCurrentUser;
        private System.Windows.Forms.Label              lblContactName;
        private System.Windows.Forms.ListBox            lstConversations;   // hidden, drives logic
        private System.Windows.Forms.Panel              pnlMessages;
        private Guna.UI2.WinForms.Guna2TextBox         txtMessage;
        private Guna.UI2.WinForms.Guna2Button          btnSend;
        private Guna.UI2.WinForms.Guna2TextBox         txtSearch;
        private Guna.UI2.WinForms.Guna2Button          btnSearch;
        private Guna.UI2.WinForms.Guna2Button          btnLogout;
        private Guna.UI2.WinForms.Guna2Button          btnBlock;
        private Guna.UI2.WinForms.Guna2Button          btnNewGroup;
        private Guna.UI2.WinForms.Guna2Button          btnLeaveGroup;
        private Guna.UI2.WinForms.Guna2Button          btnAddMembers;

        // ── New layout panels ──────────────────────────────────────────────
        private System.Windows.Forms.Panel              pnlTitleBar;
        private System.Windows.Forms.Label              lblTitleBarText;
        private System.Windows.Forms.Button             btnTitleClose;
        private System.Windows.Forms.Button             btnTitleMinimize;
        private System.Windows.Forms.Button             btnTitleMaximize;
        private System.Windows.Forms.Panel              pnlBody;

        // Sidebar
        private System.Windows.Forms.Panel              pnlSidebar;
        private System.Windows.Forms.Panel              pnlSidebarHeader;
        private System.Windows.Forms.Panel              pnlSearchContainer;
        private System.Windows.Forms.Panel              pnlChatList;        // visual tile list
        private System.Windows.Forms.Panel              pnlSidebarFooter;
        private System.Windows.Forms.Panel              pnlSidebarDivider;

        // Chat area
        private System.Windows.Forms.Panel              pnlChatArea;
        private System.Windows.Forms.Panel              pnlChatHeader;
        private System.Windows.Forms.Label              lblContactStatus;
        private System.Windows.Forms.Panel              pnlInputBar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            // Instantiate all controls
            this.pnlTitleBar       = new System.Windows.Forms.Panel();
            this.lblTitleBarText   = new System.Windows.Forms.Label();
            this.btnTitleClose     = new System.Windows.Forms.Button();
            this.btnTitleMinimize  = new System.Windows.Forms.Button();
            this.btnTitleMaximize  = new System.Windows.Forms.Button();
            this.pnlBody           = new System.Windows.Forms.Panel();
            this.pnlSidebar        = new System.Windows.Forms.Panel();
            this.pnlSidebarHeader  = new System.Windows.Forms.Panel();
            this.pnlSearchContainer= new System.Windows.Forms.Panel();
            this.pnlChatList       = new System.Windows.Forms.Panel();
            this.pnlSidebarFooter  = new System.Windows.Forms.Panel();
            this.pnlSidebarDivider = new System.Windows.Forms.Panel();
            this.pnlChatArea       = new System.Windows.Forms.Panel();
            this.pnlChatHeader     = new System.Windows.Forms.Panel();
            this.pnlInputBar       = new System.Windows.Forms.Panel();
            this.pnlMessages       = new System.Windows.Forms.Panel();

            this.lblCurrentUser    = new System.Windows.Forms.Label();
            this.lblContactName    = new System.Windows.Forms.Label();
            this.lblContactStatus  = new System.Windows.Forms.Label();
            this.lstConversations  = new System.Windows.Forms.ListBox();

            this.txtSearch  = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnSearch  = new Guna.UI2.WinForms.Guna2Button();
            this.btnNewGroup= new Guna.UI2.WinForms.Guna2Button();
            this.btnLogout  = new Guna.UI2.WinForms.Guna2Button();
            this.txtMessage = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnSend    = new Guna.UI2.WinForms.Guna2Button();
            this.btnBlock   = new Guna.UI2.WinForms.Guna2Button();
            this.btnLeaveGroup = new Guna.UI2.WinForms.Guna2Button();
            this.btnAddMembers = new Guna.UI2.WinForms.Guna2Button();

            this.SuspendLayout();

            // ================================================================
            // FORM
            // ================================================================
            this.ClientSize      = new System.Drawing.Size(1060, 680);
            this.MinimumSize     = new System.Drawing.Size(900, 600);
            this.Name            = "ChatForm";
            this.Text            = "ChatNova";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.BackColor       = System.Drawing.Color.FromArgb(13, 15, 20);
            this.FormClosing    += new System.Windows.Forms.FormClosingEventHandler(this.ChatForm_FormClosing);
            this.Load           += new System.EventHandler(this.ChatForm_Load);

            // ================================================================
            // TITLE BAR (36px, drag-able)
            // ================================================================
            this.pnlTitleBar.Dock      = System.Windows.Forms.DockStyle.Top;
            this.pnlTitleBar.Size      = new System.Drawing.Size(1060, 36);
            this.pnlTitleBar.BackColor = System.Drawing.Color.FromArgb(8, 10, 16);
            this.pnlTitleBar.Name      = "pnlTitleBar";
            this.pnlTitleBar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TitleBar_MouseDown);
            this.pnlTitleBar.MouseMove += new System.Windows.Forms.MouseEventHandler(this.TitleBar_MouseMove);

            this.lblTitleBarText.Text      = "✦  ChatNova";
            this.lblTitleBarText.ForeColor = System.Drawing.Color.FromArgb(79, 142, 247);
            this.lblTitleBarText.Font      = new System.Drawing.Font("Segoe UI", 9f,
                                                System.Drawing.FontStyle.Bold);
            this.lblTitleBarText.Location  = new System.Drawing.Point(12, 0);
            this.lblTitleBarText.Size      = new System.Drawing.Size(160, 36);
            this.lblTitleBarText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitleBarText.Name      = "lblTitleBarText";
            this.lblTitleBarText.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TitleBar_MouseDown);
            this.lblTitleBarText.MouseMove += new System.Windows.Forms.MouseEventHandler(this.TitleBar_MouseMove);

            // Close
            this.btnTitleClose.Text                              = "✕";
            this.btnTitleClose.Size                              = new System.Drawing.Size(40, 36);
            this.btnTitleClose.Location                          = new System.Drawing.Point(1020, 0);
            this.btnTitleClose.Anchor                            = System.Windows.Forms.AnchorStyles.Top
                                                                 | System.Windows.Forms.AnchorStyles.Right;
            this.btnTitleClose.FlatStyle                         = System.Windows.Forms.FlatStyle.Flat;
            this.btnTitleClose.FlatAppearance.BorderSize         = 0;
            this.btnTitleClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(192, 40, 40);
            this.btnTitleClose.BackColor                         = System.Drawing.Color.Transparent;
            this.btnTitleClose.ForeColor                         = System.Drawing.Color.FromArgb(107, 122, 153);
            this.btnTitleClose.Font                              = new System.Drawing.Font("Segoe UI", 11f);
            this.btnTitleClose.Name                              = "btnTitleClose";
            this.btnTitleClose.Cursor                            = System.Windows.Forms.Cursors.Hand;
            this.btnTitleClose.Click += new System.EventHandler(this.btnTitleClose_Click);

            // Maximize
            this.btnTitleMaximize.Text                              = "□";
            this.btnTitleMaximize.Size                              = new System.Drawing.Size(40, 36);
            this.btnTitleMaximize.Location                          = new System.Drawing.Point(980, 0);
            this.btnTitleMaximize.Anchor                            = System.Windows.Forms.AnchorStyles.Top
                                                                    | System.Windows.Forms.AnchorStyles.Right;
            this.btnTitleMaximize.FlatStyle                         = System.Windows.Forms.FlatStyle.Flat;
            this.btnTitleMaximize.FlatAppearance.BorderSize         = 0;
            this.btnTitleMaximize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(38, 50, 78);
            this.btnTitleMaximize.BackColor                         = System.Drawing.Color.Transparent;
            this.btnTitleMaximize.ForeColor                         = System.Drawing.Color.FromArgb(107, 122, 153);
            this.btnTitleMaximize.Font                              = new System.Drawing.Font("Segoe UI", 11f);
            this.btnTitleMaximize.Name                              = "btnTitleMaximize";
            this.btnTitleMaximize.Cursor                            = System.Windows.Forms.Cursors.Hand;
            this.btnTitleMaximize.Click += new System.EventHandler(this.btnTitleMaximize_Click);

            // Minimize
            this.btnTitleMinimize.Text                              = "─";
            this.btnTitleMinimize.Size                              = new System.Drawing.Size(40, 36);
            this.btnTitleMinimize.Location                          = new System.Drawing.Point(940, 0);
            this.btnTitleMinimize.Anchor                            = System.Windows.Forms.AnchorStyles.Top
                                                                    | System.Windows.Forms.AnchorStyles.Right;
            this.btnTitleMinimize.FlatStyle                         = System.Windows.Forms.FlatStyle.Flat;
            this.btnTitleMinimize.FlatAppearance.BorderSize         = 0;
            this.btnTitleMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(38, 50, 78);
            this.btnTitleMinimize.BackColor                         = System.Drawing.Color.Transparent;
            this.btnTitleMinimize.ForeColor                         = System.Drawing.Color.FromArgb(107, 122, 153);
            this.btnTitleMinimize.Font                              = new System.Drawing.Font("Segoe UI", 11f);
            this.btnTitleMinimize.Name                              = "btnTitleMinimize";
            this.btnTitleMinimize.Cursor                            = System.Windows.Forms.Cursors.Hand;
            this.btnTitleMinimize.Click += new System.EventHandler(this.btnTitleMinimize_Click);

            this.pnlTitleBar.Controls.Add(this.lblTitleBarText);
            this.pnlTitleBar.Controls.Add(this.btnTitleMinimize);
            this.pnlTitleBar.Controls.Add(this.btnTitleMaximize);
            this.pnlTitleBar.Controls.Add(this.btnTitleClose);

            // ================================================================
            // BODY PANEL (fills below title bar)
            // ================================================================
            this.pnlBody.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(13, 15, 20);
            this.pnlBody.Name      = "pnlBody";

            // ================================================================
            // SIDEBAR DIVIDER (1px line between sidebar and chat)
            // ================================================================
            this.pnlSidebarDivider.Dock      = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebarDivider.Width     = 1;
            this.pnlSidebarDivider.BackColor = System.Drawing.Color.FromArgb(22, 30, 50);
            this.pnlSidebarDivider.Name      = "pnlSidebarDivider";

            // ================================================================
            // SIDEBAR (left panel, 265px)
            // ================================================================
            this.pnlSidebar.Dock      = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Width     = 265;
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(15, 18, 28);
            this.pnlSidebar.Name      = "pnlSidebar";

            // ── Sidebar Header (80px) ─────────────────────────────────────
            this.pnlSidebarHeader.Dock      = System.Windows.Forms.DockStyle.Top;
            this.pnlSidebarHeader.Height    = 80;
            this.pnlSidebarHeader.BackColor = System.Drawing.Color.FromArgb(12, 15, 24);
            this.pnlSidebarHeader.Name      = "pnlSidebarHeader";

            // Current user label (shown inside sidebar header)
            this.lblCurrentUser.Text      = "User";
            this.lblCurrentUser.ForeColor = System.Drawing.Color.FromArgb(215, 222, 240);
            this.lblCurrentUser.Font      = new System.Drawing.Font("Segoe UI", 10f,
                                               System.Drawing.FontStyle.Bold);
            this.lblCurrentUser.Location  = new System.Drawing.Point(62, 16);
            this.lblCurrentUser.Size      = new System.Drawing.Size(180, 22);
            this.lblCurrentUser.BackColor = System.Drawing.Color.Transparent;
            this.lblCurrentUser.AutoEllipsis = true;
            this.lblCurrentUser.Name      = "lblCurrentUser";

            // "Online" tag label
            var lblOnlineTag = new System.Windows.Forms.Label();
            lblOnlineTag.Text      = "● Online";
            lblOnlineTag.ForeColor = System.Drawing.Color.FromArgb(76, 175, 138);
            lblOnlineTag.Font      = new System.Drawing.Font("Segoe UI", 8f);
            lblOnlineTag.Location  = new System.Drawing.Point(62, 40);
            lblOnlineTag.Size      = new System.Drawing.Size(80, 16);
            lblOnlineTag.BackColor = System.Drawing.Color.Transparent;
            lblOnlineTag.Name      = "lblOnlineTag";

            this.pnlSidebarHeader.Controls.Add(this.lblCurrentUser);
            this.pnlSidebarHeader.Controls.Add(lblOnlineTag);

            // ── Search Container (58px) ───────────────────────────────────
            this.pnlSearchContainer.Dock      = System.Windows.Forms.DockStyle.Top;
            this.pnlSearchContainer.Height    = 58;
            this.pnlSearchContainer.BackColor = System.Drawing.Color.FromArgb(15, 18, 28);
            this.pnlSearchContainer.Name      = "pnlSearchContainer";
            this.pnlSearchContainer.Padding   = new System.Windows.Forms.Padding(0, 1, 0, 0);

            // Bottom border line for search area
            var pnlSearchBorder = new System.Windows.Forms.Panel();
            pnlSearchBorder.Dock      = System.Windows.Forms.DockStyle.Bottom;
            pnlSearchBorder.Height    = 1;
            pnlSearchBorder.BackColor = System.Drawing.Color.FromArgb(22, 30, 50);

            this.txtSearch.BorderRadius         = 8;
            this.txtSearch.FillColor            = System.Drawing.Color.FromArgb(22, 28, 42);
            this.txtSearch.BorderColor          = System.Drawing.Color.FromArgb(38, 50, 78);
            this.txtSearch.ForeColor            = System.Drawing.Color.FromArgb(232, 236, 242);
            this.txtSearch.PlaceholderText      = "🔍  Search users...";
            this.txtSearch.PlaceholderForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.txtSearch.Font                 = new System.Drawing.Font("Segoe UI", 9.5f);
            this.txtSearch.Location             = new System.Drawing.Point(10, 10);
            this.txtSearch.Size                 = new System.Drawing.Size(188, 36);
            this.txtSearch.Name                 = "txtSearch";
            this.txtSearch.TabIndex             = 0;

            this.btnSearch.Text         = "Go";
            this.btnSearch.Font         = new System.Drawing.Font("Segoe UI", 8.5f,
                                              System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor    = System.Drawing.Color.White;
            this.btnSearch.FillColor    = System.Drawing.Color.FromArgb(79, 142, 247);
            this.btnSearch.HoverState.FillColor = System.Drawing.Color.FromArgb(100, 160, 255);
            this.btnSearch.BorderRadius = 8;
            this.btnSearch.BorderThickness = 0;
            this.btnSearch.Location     = new System.Drawing.Point(204, 10);
            this.btnSearch.Size         = new System.Drawing.Size(52, 36);
            this.btnSearch.Name         = "btnSearch";
            this.btnSearch.TabIndex     = 1;
            this.btnSearch.Click       += new System.EventHandler(this.btnSearch_Click);

            this.pnlSearchContainer.Controls.Add(this.txtSearch);
            this.pnlSearchContainer.Controls.Add(this.btnSearch);
            this.pnlSearchContainer.Controls.Add(pnlSearchBorder);

            // ── Sidebar Footer (116px) — New Group + Logout ───────────────
            this.pnlSidebarFooter.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSidebarFooter.Height    = 116;
            this.pnlSidebarFooter.BackColor = System.Drawing.Color.FromArgb(12, 15, 24);
            this.pnlSidebarFooter.Name      = "pnlSidebarFooter";

            // Top border of footer
            var pnlFooterBorder = new System.Windows.Forms.Panel();
            pnlFooterBorder.Dock      = System.Windows.Forms.DockStyle.Top;
            pnlFooterBorder.Height    = 1;
            pnlFooterBorder.BackColor = System.Drawing.Color.FromArgb(22, 30, 50);
            this.pnlSidebarFooter.Controls.Add(pnlFooterBorder);

            this.btnNewGroup.Text         = "+ New Group";
            this.btnNewGroup.Font         = new System.Drawing.Font("Segoe UI", 9.5f,
                                                System.Drawing.FontStyle.Bold);
            this.btnNewGroup.ForeColor    = System.Drawing.Color.White;
            this.btnNewGroup.FillColor    = System.Drawing.Color.FromArgb(0, 150, 120);
            this.btnNewGroup.HoverState.FillColor = System.Drawing.Color.FromArgb(0, 188, 160);
            this.btnNewGroup.PressedColor = System.Drawing.Color.FromArgb(0, 120, 100);
            this.btnNewGroup.BorderRadius = 8;
            this.btnNewGroup.BorderThickness = 0;
            this.btnNewGroup.Animated     = true;
            this.btnNewGroup.Location     = new System.Drawing.Point(10, 12);
            this.btnNewGroup.Size         = new System.Drawing.Size(245, 38);
            this.btnNewGroup.Name         = "btnNewGroup";
            this.btnNewGroup.TabIndex     = 2;
            this.btnNewGroup.Click       += new System.EventHandler(this.btnNewGroup_Click);

            this.btnLogout.Text         = "Logout";
            this.btnLogout.Font         = new System.Drawing.Font("Segoe UI", 9.5f);
            this.btnLogout.ForeColor    = System.Drawing.Color.FromArgb(180, 190, 210);
            this.btnLogout.FillColor    = System.Drawing.Color.FromArgb(28, 35, 52);
            this.btnLogout.HoverState.FillColor = System.Drawing.Color.FromArgb(40, 50, 75);
            this.btnLogout.BorderColor  = System.Drawing.Color.FromArgb(38, 50, 78);
            this.btnLogout.BorderThickness = 1;
            this.btnLogout.BorderRadius = 8;
            this.btnLogout.Animated     = true;
            this.btnLogout.Location     = new System.Drawing.Point(10, 60);
            this.btnLogout.Size         = new System.Drawing.Size(245, 38);
            this.btnLogout.Name         = "btnLogout";
            this.btnLogout.TabIndex     = 3;
            this.btnLogout.Click       += new System.EventHandler(this.btnLogout_Click);

            this.pnlSidebarFooter.Controls.Add(this.btnNewGroup);
            this.pnlSidebarFooter.Controls.Add(this.btnLogout);

            // ── Chat List Panel (fills remaining sidebar) ─────────────────
            this.pnlChatList.Dock       = System.Windows.Forms.DockStyle.Fill;
            this.pnlChatList.AutoScroll = true;
            this.pnlChatList.BackColor  = System.Drawing.Color.FromArgb(15, 18, 28);
            this.pnlChatList.Name       = "pnlChatList";

            // ── HIDDEN ListBox (drives selection logic — never visible) ────
            this.lstConversations.Visible          = false;
            this.lstConversations.Size             = new System.Drawing.Size(0, 0);
            this.lstConversations.Location         = new System.Drawing.Point(0, 0);
            this.lstConversations.Name             = "lstConversations";
            this.lstConversations.SelectedIndexChanged +=
                new System.EventHandler(this.lstConversations_SelectedIndexChanged);

            // Assemble sidebar (DockStyle.Top in order → sidebarHeader then searchContainer)
            this.pnlSidebar.Controls.Add(this.pnlChatList);          // Fill
            this.pnlSidebar.Controls.Add(this.pnlSidebarFooter);     // Bottom
            this.pnlSidebar.Controls.Add(this.pnlSearchContainer);   // Top (after header)
            this.pnlSidebar.Controls.Add(this.pnlSidebarHeader);     // Top (very first)
            this.pnlSidebar.Controls.Add(this.lstConversations);      // Hidden

            // ================================================================
            // CHAT AREA (fills rest of body)
            // ================================================================
            this.pnlChatArea.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.pnlChatArea.BackColor = System.Drawing.Color.FromArgb(13, 15, 20);
            this.pnlChatArea.Name      = "pnlChatArea";

            // ── Chat Header (64px) ────────────────────────────────────────
            this.pnlChatHeader.Dock      = System.Windows.Forms.DockStyle.Top;
            this.pnlChatHeader.Size      = new System.Drawing.Size(794, 64);
            this.pnlChatHeader.BackColor = System.Drawing.Color.FromArgb(15, 18, 28);
            this.pnlChatHeader.Name      = "pnlChatHeader";

            // Bottom border
            var pnlHeaderBorder = new System.Windows.Forms.Panel();
            pnlHeaderBorder.Dock      = System.Windows.Forms.DockStyle.Bottom;
            pnlHeaderBorder.Height    = 1;
            pnlHeaderBorder.BackColor = System.Drawing.Color.FromArgb(22, 30, 50);
            this.pnlChatHeader.Controls.Add(pnlHeaderBorder);

            this.lblContactName.Text      = "Select a conversation";
            this.lblContactName.Font      = new System.Drawing.Font("Segoe UI", 13f,
                                               System.Drawing.FontStyle.Bold);
            this.lblContactName.ForeColor = System.Drawing.Color.FromArgb(232, 236, 242);
            this.lblContactName.Location  = new System.Drawing.Point(18, 10);
            this.lblContactName.Size      = new System.Drawing.Size(500, 26);
            this.lblContactName.BackColor = System.Drawing.Color.Transparent;
            this.lblContactName.Name      = "lblContactName";

            this.lblContactStatus.Text      = "—";
            this.lblContactStatus.Font      = new System.Drawing.Font("Segoe UI", 8.5f);
            this.lblContactStatus.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblContactStatus.Location  = new System.Drawing.Point(18, 36);
            this.lblContactStatus.Size      = new System.Drawing.Size(300, 16);
            this.lblContactStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblContactStatus.Name      = "lblContactStatus";

            this.btnBlock.Text         = "Block";
            this.btnBlock.Font         = new System.Drawing.Font("Segoe UI", 8.5f,
                                             System.Drawing.FontStyle.Bold);
            this.btnBlock.ForeColor    = System.Drawing.Color.White;
            this.btnBlock.FillColor    = System.Drawing.Color.FromArgb(180, 40, 40);
            this.btnBlock.HoverState.FillColor = System.Drawing.Color.FromArgb(220, 60, 60);
            this.btnBlock.PressedColor = System.Drawing.Color.FromArgb(150, 30, 30);
            this.btnBlock.BorderRadius = 8;
            this.btnBlock.BorderThickness = 0;
            this.btnBlock.Anchor       = System.Windows.Forms.AnchorStyles.Right
                                       | System.Windows.Forms.AnchorStyles.Top;
            this.btnBlock.Location     = new System.Drawing.Point(689, 15);
            this.btnBlock.Size         = new System.Drawing.Size(90, 34);
            this.btnBlock.Name         = "btnBlock";
            this.btnBlock.Click       += new System.EventHandler(this.btnBlock_Click);

            this.btnLeaveGroup.Text         = "Leave";
            this.btnLeaveGroup.Font         = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            this.btnLeaveGroup.ForeColor    = System.Drawing.Color.White;
            this.btnLeaveGroup.FillColor    = System.Drawing.Color.FromArgb(180, 40, 40);
            this.btnLeaveGroup.HoverState.FillColor = System.Drawing.Color.FromArgb(220, 60, 60);
            this.btnLeaveGroup.PressedColor = System.Drawing.Color.FromArgb(150, 30, 30);
            this.btnLeaveGroup.BorderRadius = 8;
            this.btnLeaveGroup.BorderThickness = 0;
            this.btnLeaveGroup.Anchor       = System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Top;
            this.btnLeaveGroup.Location     = new System.Drawing.Point(689, 15);
            this.btnLeaveGroup.Size         = new System.Drawing.Size(90, 34);
            this.btnLeaveGroup.Name         = "btnLeaveGroup";
            this.btnLeaveGroup.Click       += new System.EventHandler(this.btnLeaveGroup_Click);
            this.btnLeaveGroup.Visible      = false;

            this.btnAddMembers.Text         = "Add Members";
            this.btnAddMembers.Font         = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            this.btnAddMembers.ForeColor    = System.Drawing.Color.White;
            this.btnAddMembers.FillColor    = System.Drawing.Color.FromArgb(47, 97, 215);
            this.btnAddMembers.HoverState.FillColor = System.Drawing.Color.FromArgb(60, 115, 240);
            this.btnAddMembers.PressedColor = System.Drawing.Color.FromArgb(35, 75, 175);
            this.btnAddMembers.BorderRadius = 8;
            this.btnAddMembers.BorderThickness = 0;
            this.btnAddMembers.Anchor       = System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Top;
            this.btnAddMembers.Location     = new System.Drawing.Point(579, 15);
            this.btnAddMembers.Size         = new System.Drawing.Size(100, 34);
            this.btnAddMembers.Name         = "btnAddMembers";
            this.btnAddMembers.Click       += new System.EventHandler(this.btnAddMembers_Click);
            this.btnAddMembers.Visible      = false;

            this.pnlChatHeader.Controls.Add(this.lblContactName);
            this.pnlChatHeader.Controls.Add(this.lblContactStatus);
            this.pnlChatHeader.Controls.Add(this.btnBlock);
            this.pnlChatHeader.Controls.Add(this.btnLeaveGroup);
            this.pnlChatHeader.Controls.Add(this.btnAddMembers);

            // ── Input Bar (72px, bottom) ──────────────────────────────────
            this.pnlInputBar.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.pnlInputBar.Size      = new System.Drawing.Size(794, 72);
            this.pnlInputBar.BackColor = System.Drawing.Color.FromArgb(18, 22, 34);
            this.pnlInputBar.Name      = "pnlInputBar";

            // Top border
            var pnlInputBorder = new System.Windows.Forms.Panel();
            pnlInputBorder.Dock      = System.Windows.Forms.DockStyle.Top;
            pnlInputBorder.Height    = 1;
            pnlInputBorder.BackColor = System.Drawing.Color.FromArgb(22, 30, 50);
            this.pnlInputBar.Controls.Add(pnlInputBorder);

            this.txtMessage.BorderRadius         = 10;
            this.txtMessage.FillColor            = System.Drawing.Color.FromArgb(26, 32, 48);
            this.txtMessage.BorderColor          = System.Drawing.Color.FromArgb(38, 50, 78);
            this.txtMessage.ForeColor            = System.Drawing.Color.FromArgb(232, 236, 242);
            this.txtMessage.PlaceholderText      = "Type a message...";
            this.txtMessage.PlaceholderForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.txtMessage.Font                 = new System.Drawing.Font("Segoe UI", 10.5f);
            this.txtMessage.Enabled              = false;
            this.txtMessage.Location             = new System.Drawing.Point(14, 15);
            this.txtMessage.Size                 = new System.Drawing.Size(646, 42);
            this.txtMessage.Anchor               = System.Windows.Forms.AnchorStyles.Left
                                                 | System.Windows.Forms.AnchorStyles.Right
                                                 | System.Windows.Forms.AnchorStyles.Top;
            this.txtMessage.Name                 = "txtMessage";
            this.txtMessage.TabIndex             = 0;
            this.txtMessage.KeyDown             += new System.Windows.Forms.KeyEventHandler(
                                                       this.txtMessage_KeyDown);

            this.btnSend.Text         = "➤ Send";
            this.btnSend.Font         = new System.Drawing.Font("Segoe UI", 10f,
                                            System.Drawing.FontStyle.Bold);
            this.btnSend.ForeColor    = System.Drawing.Color.White;
            this.btnSend.FillColor    = System.Drawing.Color.FromArgb(79, 142, 247);
            this.btnSend.HoverState.FillColor = System.Drawing.Color.FromArgb(100, 160, 255);
            this.btnSend.PressedColor = System.Drawing.Color.FromArgb(55, 110, 220);
            this.btnSend.BorderRadius = 10;
            this.btnSend.BorderThickness = 0;
            this.btnSend.Animated     = true;
            this.btnSend.Enabled      = false;
            this.btnSend.Location     = new System.Drawing.Point(670, 15);
            this.btnSend.Size         = new System.Drawing.Size(110, 42);
            this.btnSend.Anchor       = System.Windows.Forms.AnchorStyles.Right
                                      | System.Windows.Forms.AnchorStyles.Top;
            this.btnSend.Name         = "btnSend";
            this.btnSend.TabIndex     = 1;
            this.btnSend.Click       += new System.EventHandler(this.btnSend_Click);

            this.pnlInputBar.Controls.Add(this.txtMessage);
            this.pnlInputBar.Controls.Add(this.btnSend);

            // ── Messages Panel (fills chat area) ──────────────────────────
            this.pnlMessages.Dock        = System.Windows.Forms.DockStyle.Fill;
            this.pnlMessages.AutoScroll  = true;
            this.pnlMessages.BackColor   = System.Drawing.Color.FromArgb(13, 15, 20);
            this.pnlMessages.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.pnlMessages.Padding     = new System.Windows.Forms.Padding(0, 8, 0, 8);
            this.pnlMessages.Name        = "pnlMessages";

            // Assemble chat area (Top first, then Bottom, then Fill)
            this.pnlChatArea.Controls.Add(this.pnlMessages);     // Fill — must be added first
            this.pnlChatArea.Controls.Add(this.pnlInputBar);     // Bottom
            this.pnlChatArea.Controls.Add(this.pnlChatHeader);   // Top

            // ================================================================
            // ASSEMBLE BODY (sidebar left, divider, then chat area fills)
            // ================================================================
            this.pnlBody.Controls.Add(this.pnlChatArea);         // Fill — add first
            this.pnlBody.Controls.Add(this.pnlSidebarDivider);   // Left (1px)
            this.pnlBody.Controls.Add(this.pnlSidebar);          // Left (265px)

            // ================================================================
            // ASSEMBLE FORM
            // ================================================================
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlTitleBar);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}