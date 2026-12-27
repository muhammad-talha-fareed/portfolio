namespace ChatNova
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        // ── Title bar ──────────────────────────────────────────────────────
        private System.Windows.Forms.Panel       pnlTitleBar;
        private System.Windows.Forms.Label       lblTitleBarText;
        private System.Windows.Forms.Button      btnClose;
        private System.Windows.Forms.Button      btnMinimize;

        // ── Content ────────────────────────────────────────────────────────
        private System.Windows.Forms.Label       lblLogo;
        private System.Windows.Forms.Label       lblWelcome;
        private System.Windows.Forms.Label       lblSubtitle;
        private Guna.UI2.WinForms.Guna2TextBox  txtUsername;
        private Guna.UI2.WinForms.Guna2TextBox  txtPassword;
        private Guna.UI2.WinForms.Guna2Button   btnLogin;
        private System.Windows.Forms.Label       lblError;
        private System.Windows.Forms.LinkLabel   lnkSignUp;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTitleBar     = new System.Windows.Forms.Panel();
            this.lblTitleBarText = new System.Windows.Forms.Label();
            this.btnClose        = new System.Windows.Forms.Button();
            this.btnMinimize     = new System.Windows.Forms.Button();
            this.lblLogo         = new System.Windows.Forms.Label();
            this.lblWelcome      = new System.Windows.Forms.Label();
            this.lblSubtitle     = new System.Windows.Forms.Label();
            this.txtUsername     = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtPassword     = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnLogin        = new Guna.UI2.WinForms.Guna2Button();
            this.lblError        = new System.Windows.Forms.Label();
            this.lnkSignUp       = new System.Windows.Forms.LinkLabel();
            this.SuspendLayout();

            // ================================================================
            // FORM
            // ================================================================
            this.ClientSize      = new System.Drawing.Size(460, 580);
            this.Name            = "LoginForm";
            this.Text            = "ChatNova";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.BackColor       = System.Drawing.Color.FromArgb(13, 15, 20);
            this.MaximizeBox     = false;
            this.AcceptButton    = this.btnLogin;

            // ================================================================
            // TITLE BAR (drag-able, dark strip at top)
            // ================================================================
            this.pnlTitleBar.Dock      = System.Windows.Forms.DockStyle.Top;
            this.pnlTitleBar.Height    = 36;
            this.pnlTitleBar.BackColor = System.Drawing.Color.FromArgb(8, 10, 16);
            this.pnlTitleBar.Name      = "pnlTitleBar";
            this.pnlTitleBar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TitleBar_MouseDown);
            this.pnlTitleBar.MouseMove += new System.Windows.Forms.MouseEventHandler(this.TitleBar_MouseMove);

            // App name label (left of title bar)
            this.lblTitleBarText.Text      = "✦  ChatNova";
            this.lblTitleBarText.ForeColor = System.Drawing.Color.FromArgb(79, 142, 247);
            this.lblTitleBarText.Font      = new System.Drawing.Font("Segoe UI", 9f,
                                                System.Drawing.FontStyle.Bold);
            this.lblTitleBarText.Location  = new System.Drawing.Point(12, 0);
            this.lblTitleBarText.Size      = new System.Drawing.Size(150, 36);
            this.lblTitleBarText.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitleBarText.Name      = "lblTitleBarText";
            this.lblTitleBarText.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TitleBar_MouseDown);
            this.lblTitleBarText.MouseMove += new System.Windows.Forms.MouseEventHandler(this.TitleBar_MouseMove);

            // Close button
            this.btnClose.Text                              = "✕";
            this.btnClose.Size                              = new System.Drawing.Size(40, 36);
            this.btnClose.Location                          = new System.Drawing.Point(420, 0);
            this.btnClose.FlatStyle                         = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.FlatAppearance.BorderSize         = 0;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(192, 40, 40);
            this.btnClose.BackColor                         = System.Drawing.Color.Transparent;
            this.btnClose.ForeColor                         = System.Drawing.Color.FromArgb(107, 122, 153);
            this.btnClose.Font                              = new System.Drawing.Font("Segoe UI", 11f);
            this.btnClose.Name                              = "btnClose";
            this.btnClose.Cursor                            = System.Windows.Forms.Cursors.Hand;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            // Minimize button
            this.btnMinimize.Text                              = "─";
            this.btnMinimize.Size                              = new System.Drawing.Size(40, 36);
            this.btnMinimize.Location                          = new System.Drawing.Point(380, 0);
            this.btnMinimize.FlatStyle                         = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinimize.FlatAppearance.BorderSize         = 0;
            this.btnMinimize.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(38, 50, 78);
            this.btnMinimize.BackColor                         = System.Drawing.Color.Transparent;
            this.btnMinimize.ForeColor                         = System.Drawing.Color.FromArgb(107, 122, 153);
            this.btnMinimize.Font                              = new System.Drawing.Font("Segoe UI", 11f);
            this.btnMinimize.Name                              = "btnMinimize";
            this.btnMinimize.Cursor                            = System.Windows.Forms.Cursors.Hand;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);

            this.pnlTitleBar.Controls.Add(this.lblTitleBarText);
            this.pnlTitleBar.Controls.Add(this.btnMinimize);
            this.pnlTitleBar.Controls.Add(this.btnClose);

            // ================================================================
            // LOGO / ICON
            // ================================================================
            this.lblLogo.Text      = "💬";
            this.lblLogo.Font      = new System.Drawing.Font("Segoe UI Emoji", 42f);
            this.lblLogo.Location  = new System.Drawing.Point(130, 48);
            this.lblLogo.Size      = new System.Drawing.Size(200, 80);
            this.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLogo.BackColor = System.Drawing.Color.Transparent;
            this.lblLogo.Name      = "lblLogo";

            // ================================================================
            // WELCOME HEADING
            // ================================================================
            this.lblWelcome.Text      = "Welcome back";
            this.lblWelcome.Font      = new System.Drawing.Font("Segoe UI", 22f,
                                           System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(232, 236, 242);
            this.lblWelcome.Location  = new System.Drawing.Point(50, 136);
            this.lblWelcome.Size      = new System.Drawing.Size(360, 48);
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcome.Name      = "lblWelcome";

            // ================================================================
            // SUBTITLE
            // ================================================================
            this.lblSubtitle.Text      = "Sign in to continue to ChatNova";
            this.lblSubtitle.Font      = new System.Drawing.Font("Segoe UI", 9.5f);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lblSubtitle.Location  = new System.Drawing.Point(50, 184);
            this.lblSubtitle.Size      = new System.Drawing.Size(360, 22);
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Name      = "lblSubtitle";

            // ================================================================
            // USERNAME TEXTBOX (Guna2)
            // ================================================================
            this.txtUsername.BorderRadius        = 10;
            this.txtUsername.FillColor           = System.Drawing.Color.FromArgb(22, 27, 36);
            this.txtUsername.BorderColor         = System.Drawing.Color.FromArgb(38, 50, 78);
            this.txtUsername.ForeColor           = System.Drawing.Color.FromArgb(232, 236, 242);
            this.txtUsername.PlaceholderText     = "Username or Email";
            this.txtUsername.PlaceholderForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.txtUsername.Font                = new System.Drawing.Font("Segoe UI", 10.5f);
            this.txtUsername.Location            = new System.Drawing.Point(50, 220);
            this.txtUsername.Size                = new System.Drawing.Size(360, 46);
            this.txtUsername.Name                = "txtUsername";
            this.txtUsername.TabIndex            = 0;

            // ================================================================
            // PASSWORD TEXTBOX (Guna2)
            // ================================================================
            this.txtPassword.BorderRadius         = 10;
            this.txtPassword.FillColor            = System.Drawing.Color.FromArgb(22, 27, 36);
            this.txtPassword.BorderColor          = System.Drawing.Color.FromArgb(38, 50, 78);
            this.txtPassword.ForeColor            = System.Drawing.Color.FromArgb(232, 236, 242);
            this.txtPassword.PlaceholderText      = "Password";
            this.txtPassword.PlaceholderForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.txtPassword.Font                 = new System.Drawing.Font("Segoe UI", 10.5f);
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Location             = new System.Drawing.Point(50, 282);
            this.txtPassword.Size                 = new System.Drawing.Size(360, 46);
            this.txtPassword.Name                 = "txtPassword";
            this.txtPassword.TabIndex             = 1;

            // ================================================================
            // LOGIN BUTTON (Guna2, gradient)
            // ================================================================
            this.btnLogin.Text              = "Sign In";
            this.btnLogin.Font              = new System.Drawing.Font("Segoe UI", 11f,
                                                 System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor         = System.Drawing.Color.White;
            this.btnLogin.FillColor         = System.Drawing.Color.FromArgb(79, 142, 247);
            this.btnLogin.HoverState.FillColor = System.Drawing.Color.FromArgb(100, 160, 255);
            this.btnLogin.PressedColor      = System.Drawing.Color.FromArgb(55, 110, 220);
            this.btnLogin.BorderRadius      = 10;
            this.btnLogin.BorderThickness   = 0;
            this.btnLogin.Animated          = true;
            this.btnLogin.Location          = new System.Drawing.Point(50, 346);
            this.btnLogin.Size              = new System.Drawing.Size(360, 50);
            this.btnLogin.Name              = "btnLogin";
            this.btnLogin.TabIndex          = 2;
            this.btnLogin.Click            += new System.EventHandler(this.btnLogin_Click);

            // ================================================================
            // ERROR LABEL
            // ================================================================
            this.lblError.Location  = new System.Drawing.Point(50, 408);
            this.lblError.Size      = new System.Drawing.Size(360, 24);
            this.lblError.Name      = "lblError";
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(255, 83, 112);
            this.lblError.Font      = new System.Drawing.Font("Segoe UI", 9f);
            this.lblError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblError.BackColor = System.Drawing.Color.Transparent;
            this.lblError.Visible   = false;
            this.lblError.TabIndex  = 3;

            // ================================================================
            // SIGN-UP LINK
            // ================================================================
            this.lnkSignUp.Text           = "Don't have an account?  Sign Up →";
            this.lnkSignUp.Font           = new System.Drawing.Font("Segoe UI", 9.5f);
            this.lnkSignUp.ForeColor      = System.Drawing.Color.FromArgb(107, 122, 153);
            this.lnkSignUp.LinkColor      = System.Drawing.Color.FromArgb(79, 142, 247);
            this.lnkSignUp.ActiveLinkColor = System.Drawing.Color.FromArgb(124, 92, 252);
            this.lnkSignUp.LinkBehavior   = System.Windows.Forms.LinkBehavior.NeverUnderline;
            this.lnkSignUp.Location       = new System.Drawing.Point(50, 444);
            this.lnkSignUp.Size           = new System.Drawing.Size(360, 26);
            this.lnkSignUp.TextAlign      = System.Drawing.ContentAlignment.MiddleCenter;
            this.lnkSignUp.BackColor      = System.Drawing.Color.Transparent;
            this.lnkSignUp.Name           = "lnkSignUp";
            this.lnkSignUp.TabIndex       = 4;
            this.lnkSignUp.TabStop        = true;
            this.lnkSignUp.LinkClicked   += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(
                                                this.lnkSignUp_LinkClicked);

            // ================================================================
            // ASSEMBLE FORM
            // ================================================================
            this.Controls.Add(this.pnlTitleBar);
            this.Controls.Add(this.lblLogo);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.lnkSignUp);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}