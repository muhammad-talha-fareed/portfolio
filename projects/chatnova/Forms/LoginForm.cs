using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChatNova.Forms;
using ChatNova.Helpers;
using ChatNova.Services;

namespace ChatNova
{
    public partial class LoginForm : Form
    {
        // -------------------------------------------------------
        // SERVICE — only AuthService needed for Login
        // -------------------------------------------------------
        private readonly AuthService _authService;
        private System.Drawing.Point _dragStartPoint;

        public LoginForm()
        {
            InitializeComponent();
            _authService = new AuthService();
            this.Load += LoginForm_Load;
        }

        private string _currentTheme = "Dark";
        private Button _btnThemeToggle;

        private void LoginForm_Load(object sender, EventArgs e)
        {
            _btnThemeToggle = new Button
            {
                Text = "🌙 Dark",
                Size = new Size(80, 36),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(107, 122, 153),
                Font = new Font("Segoe UI", 9f)
            };
            _btnThemeToggle.FlatAppearance.BorderSize = 0;
            _btnThemeToggle.Click += BtnThemeToggle_Click;

            _btnThemeToggle.Location = new Point(300, 0);
            
            var pnlTitleBar = this.Controls["pnlTitleBar"] as Panel;
            if (pnlTitleBar != null) pnlTitleBar.Controls.Add(_btnThemeToggle);

            _currentTheme = ThemeManager.CurrentTheme;
            _btnThemeToggle.Text = _currentTheme == "Dark" ? "🌙 Dark" : "☀ Light";
            ApplyTheme(_currentTheme);
        }

        private void BtnThemeToggle_Click(object sender, EventArgs e)
        {
            _currentTheme = _currentTheme == "Dark" ? "Light" : "Dark";
            _btnThemeToggle.Text = _currentTheme == "Dark" ? "🌙 Dark" : "☀ Light";
            ThemeManager.ThemeChangedLocally = true;
            ApplyTheme(_currentTheme);
        }

        private void ApplyTheme(string theme)
        {
            try 
            { 
                ThemeManager.Apply(this, theme); 
                var colors = ThemeManager.GetColors(theme);
                txtUsername.FillColor = colors["InputBack"];
                txtUsername.BorderColor = colors["BorderColor"];
                txtUsername.ForeColor = colors["ForeColor"];
                txtPassword.FillColor = colors["InputBack"];
                txtPassword.BorderColor = colors["BorderColor"];
                txtPassword.ForeColor = colors["ForeColor"];
                this.BackColor = colors["BackColor"];
                
                var pnlTitleBar = this.Controls["pnlTitleBar"] as Panel;
                if (pnlTitleBar != null) pnlTitleBar.BackColor = colors["PanelColor"];

                lnkSignUp.LinkColor = colors["AccentColor"];
                lnkSignUp.ActiveLinkColor = colors["ForeColor"];
                lnkSignUp.ForeColor = colors["MutedText"];

                lblError.ForeColor = Color.FromArgb(255, 83, 112);
            } 
            catch { }
        }

        // -------------------------------------------------------
        // LOGIN CLICK
        // -------------------------------------------------------
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            lblError.Visible = false;

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Validate — ignore placeholder text
            if (string.IsNullOrWhiteSpace(username)
                || txtUsername.ForeColor == Color.Gray)
            {
                ShowError("Please enter your username.");
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password)
                || txtPassword.ForeColor == Color.Gray)
            {
                ShowError("Please enter your password.");
                txtPassword.Focus();
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = "Logging in...";

            try
            {
                // Run in background — prevents UI freeze
                var user = await Task.Run(() =>
                    _authService.Login(username, password)
                );

                // SessionManager.Login() is called inside AuthService
                // so CurrentUserId is ready here
                ChatForm chatForm = new ChatForm(SessionManager.CurrentUserId);
                chatForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
                txtPassword.Clear();
                txtPassword.Focus();
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "Login";
            }
        }

        // -------------------------------------------------------
        // GO TO SIGNUP
        // -------------------------------------------------------
        private void lnkSignUp_LinkClicked(object sender,
            LinkLabelLinkClickedEventArgs e)
        {
            new SignupForm().Show();
            this.Hide();
        }

        // -------------------------------------------------------
        // ERROR DISPLAY
        // -------------------------------------------------------
        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }

        // -------------------------------------------------------
        // PLACEHOLDER — USERNAME
        // -------------------------------------------------------
        private void txtUsername_Enter(object sender, EventArgs e)
        {
            if (txtUsername.ForeColor == Color.Gray)
            {
                txtUsername.Text = "";
                txtUsername.ForeColor = Color.Black;
            }
        }

        private void txtUsername_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                txtUsername.Text = "Username";
                txtUsername.ForeColor = Color.Gray;
            }
        }

        // -------------------------------------------------------
        // PLACEHOLDER — PASSWORD
        // -------------------------------------------------------
        private void txtPassword_Enter(object sender, EventArgs e)
        {
            if (txtPassword.ForeColor == Color.Gray)
            {
                txtPassword.Text = "";
                txtPassword.ForeColor = Color.Black;
                txtPassword.UseSystemPasswordChar = true;
            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                txtPassword.Text = "Password";
                txtPassword.ForeColor = Color.Gray;
                txtPassword.UseSystemPasswordChar = false;
            }
        }

        // ── TITLE BAR INTERACTION ────────────────────────────────────────
        private void TitleBar_MouseDown(object sender,
            System.Windows.Forms.MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left)
                _dragStartPoint = e.Location;
        }

        private void TitleBar_MouseMove(object sender,
            System.Windows.Forms.MouseEventArgs e)
        {
            if (e.Button == System.Windows.Forms.MouseButtons.Left)
            {
                this.Left += e.X - _dragStartPoint.X;
                this.Top  += e.Y - _dragStartPoint.Y;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
        }
    }
}
