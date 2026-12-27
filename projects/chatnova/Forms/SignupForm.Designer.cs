namespace ChatNova.Forms
{
    partial class SignupForm
    {
        private System.ComponentModel.IContainer components = null;

        // ── Title bar ──────────────────────────────────────────────────────
        private System.Windows.Forms.Panel       pnlTitleBar;
        private System.Windows.Forms.Label       lblTitleBarText;
        private System.Windows.Forms.Button      btnClose;
        private System.Windows.Forms.Button      btnMinimize;

        // ── Field labels ───────────────────────────────────────────────────
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblConfirmPwd;

        // ── Input controls (Guna2) ─────────────────────────────────────────
        private Guna.UI2.WinForms.Guna2TextBox txtUsername;
        private Guna.UI2.WinForms.Guna2TextBox txtEmail;
        private Guna.UI2.WinForms.Guna2TextBox txtPhone;
        private Guna.UI2.WinForms.Guna2TextBox txtPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtConfirmPwd;

        // ── Buttons (Guna2) ────────────────────────────────────────────────
        private Guna.UI2.WinForms.Guna2Button btnSignup;
        private Guna.UI2.WinForms.Guna2Button btnBackToLogin;

        // ── Status labels ──────────────────────────────────────────────────
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label lblSuccess;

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
            this.lblTitle        = new System.Windows.Forms.Label();
            this.lblUsername     = new System.Windows.Forms.Label();
            this.lblEmail        = new System.Windows.Forms.Label();
            this.lblPhone        = new System.Windows.Forms.Label();
            this.lblPassword     = new System.Windows.Forms.Label();
            this.lblConfirmPwd   = new System.Windows.Forms.Label();
            this.txtUsername     = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtEmail        = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtPhone        = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtPassword     = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtConfirmPwd   = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnSignup       = new Guna.UI2.WinForms.Guna2Button();
            this.btnBackToLogin  = new Guna.UI2.WinForms.Guna2Button();
            this.lblError        = new System.Windows.Forms.Label();
            this.lblSuccess      = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // ================================================================
            // FORM
            // ================================================================
            this.ClientSize      = new System.Drawing.Size(460, 660);
            this.Name            = "SignupForm";
            this.Text            = "ChatNova - Create Account";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.BackColor       = System.Drawing.Color.FromArgb(13, 15, 20);
            this.MaximizeBox     = false;
            this.AcceptButton    = this.btnSignup;

            // ================================================================
            // TITLE BAR
            // ================================================================
            this.pnlTitleBar.Dock      = System.Windows.Forms.DockStyle.Top;
            this.pnlTitleBar.Height    = 36;
            this.pnlTitleBar.BackColor = System.Drawing.Color.FromArgb(8, 10, 16);
            this.pnlTitleBar.Name      = "pnlTitleBar";
            this.pnlTitleBar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TitleBar_MouseDown);
            this.pnlTitleBar.MouseMove += new System.Windows.Forms.MouseEventHandler(this.TitleBar_MouseMove);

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
            // PAGE TITLE
            // ================================================================
            this.lblTitle.Text      = "Create Account";
            this.lblTitle.Font      = new System.Drawing.Font("Segoe UI", 20f,
                                         System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(232, 236, 242);
            this.lblTitle.Location  = new System.Drawing.Point(50, 46);
            this.lblTitle.Size      = new System.Drawing.Size(360, 44);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Name      = "lblTitle";

            // ── Helper to build field labels consistently ─────────────────
            System.Drawing.Color labelColor = System.Drawing.Color.FromArgb(107, 122, 153);
            System.Drawing.Font  labelFont  = new System.Drawing.Font("Segoe UI", 8.5f,
                                                 System.Drawing.FontStyle.Bold);

            // ================================================================
            // USERNAME
            // ================================================================
            this.lblUsername.Text      = "USERNAME  *";
            this.lblUsername.ForeColor = labelColor;
            this.lblUsername.Font      = labelFont;
            this.lblUsername.Location  = new System.Drawing.Point(50, 104);
            this.lblUsername.Size      = new System.Drawing.Size(360, 16);
            this.lblUsername.BackColor = System.Drawing.Color.Transparent;
            this.lblUsername.Name      = "lblUsername";

            this.txtUsername.BorderRadius         = 10;
            this.txtUsername.FillColor            = System.Drawing.Color.FromArgb(22, 27, 36);
            this.txtUsername.BorderColor          = System.Drawing.Color.FromArgb(38, 50, 78);
            this.txtUsername.ForeColor            = System.Drawing.Color.FromArgb(232, 236, 242);
            this.txtUsername.PlaceholderText      = "Choose a username";
            this.txtUsername.PlaceholderForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.txtUsername.Font                 = new System.Drawing.Font("Segoe UI", 10.5f);
            this.txtUsername.Location             = new System.Drawing.Point(50, 122);
            this.txtUsername.Size                 = new System.Drawing.Size(360, 44);
            this.txtUsername.Name                 = "txtUsername";
            this.txtUsername.TabIndex             = 0;

            // ================================================================
            // EMAIL
            // ================================================================
            this.lblEmail.Text      = "EMAIL  ";
            this.lblEmail.ForeColor = labelColor;
            this.lblEmail.Font      = labelFont;
            this.lblEmail.Location  = new System.Drawing.Point(50, 178);
            this.lblEmail.Size      = new System.Drawing.Size(360, 16);
            this.lblEmail.BackColor = System.Drawing.Color.Transparent;
            this.lblEmail.Name      = "lblEmail";

            this.txtEmail.BorderRadius         = 10;
            this.txtEmail.FillColor            = System.Drawing.Color.FromArgb(22, 27, 36);
            this.txtEmail.BorderColor          = System.Drawing.Color.FromArgb(38, 50, 78);
            this.txtEmail.ForeColor            = System.Drawing.Color.FromArgb(232, 236, 242);
            this.txtEmail.PlaceholderText      = "you@example.com";
            this.txtEmail.PlaceholderForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.txtEmail.Font                 = new System.Drawing.Font("Segoe UI", 10.5f);
            this.txtEmail.Location             = new System.Drawing.Point(50, 196);
            this.txtEmail.Size                 = new System.Drawing.Size(360, 44);
            this.txtEmail.Name                 = "txtEmail";
            this.txtEmail.TabIndex             = 1;

            // ================================================================
            // PHONE
            // ================================================================
            this.lblPhone.Text      = "PHONE  ";
            this.lblPhone.ForeColor = labelColor;
            this.lblPhone.Font      = labelFont;
            this.lblPhone.Location  = new System.Drawing.Point(50, 252);
            this.lblPhone.Size      = new System.Drawing.Size(360, 16);
            this.lblPhone.BackColor = System.Drawing.Color.Transparent;
            this.lblPhone.Name      = "lblPhone";

            this.txtPhone.BorderRadius         = 10;
            this.txtPhone.FillColor            = System.Drawing.Color.FromArgb(22, 27, 36);
            this.txtPhone.BorderColor          = System.Drawing.Color.FromArgb(38, 50, 78);
            this.txtPhone.ForeColor            = System.Drawing.Color.FromArgb(232, 236, 242);
            this.txtPhone.PlaceholderText      = "+92 1234567890";
            this.txtPhone.PlaceholderForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.txtPhone.Font                 = new System.Drawing.Font("Segoe UI", 10.5f);
            this.txtPhone.Location             = new System.Drawing.Point(50, 270);
            this.txtPhone.Size                 = new System.Drawing.Size(360, 44);
            this.txtPhone.Name                 = "txtPhone";
            this.txtPhone.TabIndex             = 2;

            // ================================================================
            // PASSWORD
            // ================================================================
            this.lblPassword.Text      = "PASSWORD  *";
            this.lblPassword.ForeColor = labelColor;
            this.lblPassword.Font      = labelFont;
            this.lblPassword.Location  = new System.Drawing.Point(50, 326);
            this.lblPassword.Size      = new System.Drawing.Size(360, 16);
            this.lblPassword.BackColor = System.Drawing.Color.Transparent;
            this.lblPassword.Name      = "lblPassword";

            this.txtPassword.BorderRadius         = 10;
            this.txtPassword.FillColor            = System.Drawing.Color.FromArgb(22, 27, 36);
            this.txtPassword.BorderColor          = System.Drawing.Color.FromArgb(38, 50, 78);
            this.txtPassword.ForeColor            = System.Drawing.Color.FromArgb(232, 236, 242);
            this.txtPassword.PlaceholderText      = "At least 6 characters";
            this.txtPassword.PlaceholderForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.txtPassword.Font                 = new System.Drawing.Font("Segoe UI", 10.5f);
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Location             = new System.Drawing.Point(50, 344);
            this.txtPassword.Size                 = new System.Drawing.Size(360, 44);
            this.txtPassword.Name                 = "txtPassword";
            this.txtPassword.TabIndex             = 3;

            // ================================================================
            // CONFIRM PASSWORD
            // ================================================================
            this.lblConfirmPwd.Text      = "CONFIRM PASSWORD  *";
            this.lblConfirmPwd.ForeColor = labelColor;
            this.lblConfirmPwd.Font      = labelFont;
            this.lblConfirmPwd.Location  = new System.Drawing.Point(50, 400);
            this.lblConfirmPwd.Size      = new System.Drawing.Size(360, 16);
            this.lblConfirmPwd.BackColor = System.Drawing.Color.Transparent;
            this.lblConfirmPwd.Name      = "lblConfirmPwd";

            this.txtConfirmPwd.BorderRadius         = 10;
            this.txtConfirmPwd.FillColor            = System.Drawing.Color.FromArgb(22, 27, 36);
            this.txtConfirmPwd.BorderColor          = System.Drawing.Color.FromArgb(38, 50, 78);
            this.txtConfirmPwd.ForeColor            = System.Drawing.Color.FromArgb(232, 236, 242);
            this.txtConfirmPwd.PlaceholderText      = "Repeat your password";
            this.txtConfirmPwd.PlaceholderForeColor = System.Drawing.Color.FromArgb(107, 122, 153);
            this.txtConfirmPwd.Font                 = new System.Drawing.Font("Segoe UI", 10.5f);
            this.txtConfirmPwd.UseSystemPasswordChar = true;
            this.txtConfirmPwd.Location             = new System.Drawing.Point(50, 418);
            this.txtConfirmPwd.Size                 = new System.Drawing.Size(360, 44);
            this.txtConfirmPwd.Name                 = "txtConfirmPwd";
            this.txtConfirmPwd.TabIndex             = 4;

            // ================================================================
            // CREATE ACCOUNT BUTTON (gradient)
            // ================================================================
            this.btnSignup.Text         = "Create Account";
            this.btnSignup.Font         = new System.Drawing.Font("Segoe UI", 11f,
                                              System.Drawing.FontStyle.Bold);
            this.btnSignup.ForeColor    = System.Drawing.Color.White;
            this.btnSignup.FillColor    = System.Drawing.Color.FromArgb(79, 142, 247);
            this.btnSignup.HoverState.FillColor = System.Drawing.Color.FromArgb(100, 160, 255);
            this.btnSignup.PressedColor = System.Drawing.Color.FromArgb(55, 110, 220);
            this.btnSignup.BorderRadius = 10;
            this.btnSignup.BorderThickness = 0;
            this.btnSignup.Animated     = true;
            this.btnSignup.Location     = new System.Drawing.Point(50, 480);
            this.btnSignup.Size         = new System.Drawing.Size(360, 50);
            this.btnSignup.Name         = "btnSignup";
            this.btnSignup.TabIndex     = 5;
            this.btnSignup.Click       += new System.EventHandler(this.btnSignup_Click);

            // ================================================================
            // BACK TO LOGIN BUTTON (subtle secondary style)
            // ================================================================
            this.btnBackToLogin.Text         = "← Back to Login";
            this.btnBackToLogin.Font         = new System.Drawing.Font("Segoe UI", 9.5f);
            this.btnBackToLogin.ForeColor    = System.Drawing.Color.FromArgb(107, 122, 153);
            this.btnBackToLogin.FillColor    = System.Drawing.Color.FromArgb(22, 27, 36);
            this.btnBackToLogin.HoverState.FillColor = System.Drawing.Color.FromArgb(30, 38, 58);
            this.btnBackToLogin.BorderColor  = System.Drawing.Color.FromArgb(38, 50, 78);
            this.btnBackToLogin.BorderThickness = 1;
            this.btnBackToLogin.BorderRadius = 10;
            this.btnBackToLogin.Animated     = true;
            this.btnBackToLogin.Location     = new System.Drawing.Point(50, 542);
            this.btnBackToLogin.Size         = new System.Drawing.Size(360, 40);
            this.btnBackToLogin.Name         = "btnBackToLogin";
            this.btnBackToLogin.TabIndex     = 6;
            this.btnBackToLogin.Click       += new System.EventHandler(this.btnBackToLogin_Click);

            // ================================================================
            // STATUS LABELS
            // ================================================================
            this.lblError.Location  = new System.Drawing.Point(50, 594);
            this.lblError.Size      = new System.Drawing.Size(360, 22);
            this.lblError.Name      = "lblError";
            this.lblError.Font      = new System.Drawing.Font("Segoe UI", 9f);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(255, 83, 112);
            this.lblError.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblError.BackColor = System.Drawing.Color.Transparent;
            this.lblError.Visible   = false;
            this.lblError.TabIndex  = 7;

            this.lblSuccess.Location  = new System.Drawing.Point(50, 620);
            this.lblSuccess.Size      = new System.Drawing.Size(360, 22);
            this.lblSuccess.Name      = "lblSuccess";
            this.lblSuccess.Font      = new System.Drawing.Font("Segoe UI", 9f);
            this.lblSuccess.ForeColor = System.Drawing.Color.FromArgb(76, 175, 138);
            this.lblSuccess.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSuccess.BackColor = System.Drawing.Color.Transparent;
            this.lblSuccess.Visible   = false;
            this.lblSuccess.TabIndex  = 8;

            // ================================================================
            // ASSEMBLE FORM
            // ================================================================
            this.Controls.Add(this.pnlTitleBar);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblUsername);
            this.Controls.Add(this.txtUsername);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.lblPassword);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.lblConfirmPwd);
            this.Controls.Add(this.txtConfirmPwd);
            this.Controls.Add(this.btnSignup);
            this.Controls.Add(this.btnBackToLogin);
            this.Controls.Add(this.lblError);
            this.Controls.Add(this.lblSuccess);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}