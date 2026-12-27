using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ChatNova.Models;

namespace ChatNova.Forms
{
    public class SelectContactsDialog : Form
    {
        private Panel pnlHeader;
        private Label lblTitle;
        private FlowLayoutPanel pnlContacts;
        private Button btnOk;
        private Button btnCancel;

        public List<int> SelectedUserIds { get; private set; } = new List<int>();
        private List<CheckBox> _checkBoxes = new List<CheckBox>();

        public SelectContactsDialog(string title, List<Contact> contacts, List<int> preSelectedUserIds = null, string theme = "Dark")
        {
            this.Text = title;
            this.Size = new Size(350, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(15, 18, 28);
            this.ShowIcon = false;
            this.ShowInTaskbar = false;

            // Border
            var border = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(1),
                BackColor = Color.FromArgb(38, 50, 78)
            };
            this.Controls.Add(border);

            var innerContainer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(15, 18, 28)
            };
            border.Controls.Add(innerContainer);

            // Header
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(12, 15, 24)
            };
            innerContainer.Controls.Add(pnlHeader);

            lblTitle = new Label
            {
                Text = title,
                ForeColor = Color.FromArgb(215, 222, 240),
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 14)
            };
            pnlHeader.Controls.Add(lblTitle);

            // Bottom Panel
            var pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = Color.FromArgb(15, 18, 28)
            };
            innerContainer.Controls.Add(pnlBottom);

            btnCancel = new Button
            {
                Text = "Cancel",
                Size = new Size(80, 32),
                Location = new Point(150, 14),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(215, 222, 240),
                BackColor = Color.FromArgb(38, 50, 78),
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };
            pnlBottom.Controls.Add(btnCancel);

            btnOk = new Button
            {
                Text = "OK",
                Size = new Size(80, 32),
                Location = new Point(240, 14),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(47, 97, 215),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += BtnOk_Click;
            pnlBottom.Controls.Add(btnOk);

            // Contacts List
            pnlContacts = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(16)
            };
            innerContainer.Controls.Add(pnlContacts);
            pnlContacts.BringToFront();

            if (contacts.Count == 0)
            {
                var lblEmpty = new Label
                {
                    Text = "No contacts available.",
                    ForeColor = Color.FromArgb(107, 122, 153),
                    Font = new Font("Segoe UI", 10f),
                    AutoSize = true,
                    Margin = new Padding(0, 10, 0, 0)
                };
                pnlContacts.Controls.Add(lblEmpty);
            }
            else
            {
                foreach (var c in contacts)
                {
                    bool isPreSelected = preSelectedUserIds != null && preSelectedUserIds.Contains(c.ContactUserId);
                    var chk = new CheckBox
                    {
                        Text = c.GetDisplayName(),
                        Tag = c.ContactUserId,
                        ForeColor = isPreSelected ? Color.FromArgb(107, 122, 153) : Color.FromArgb(215, 222, 240),
                        Font = new Font("Segoe UI", 10f),
                        AutoSize = true,
                        Margin = new Padding(0, 5, 0, 5),
                        Cursor = isPreSelected ? Cursors.Default : Cursors.Hand,
                        Checked = isPreSelected,
                        AutoCheck = !isPreSelected
                    };
                    _checkBoxes.Add(chk);
                    pnlContacts.Controls.Add(chk);
                }
            }

            ChatNova.Helpers.ThemeManager.Apply(this, theme);

            // Explicitly set the CheckBoxes ForeColor based on Theme as ThemeManager might miss them
            var palette = ChatNova.Helpers.ThemeManager.GetColors(theme);
            foreach(var chk in _checkBoxes)
            {
                chk.ForeColor = chk.Checked && !chk.AutoCheck ? palette["MutedText"] : palette["ForeColor"];
            }

            // Also explicitly fix the OK button to the AccentColor
            btnOk.BackColor = palette["AccentColor"];
            btnOk.ForeColor = palette["ButtonFore"];
            
            // Fix header back color
            pnlHeader.BackColor = theme == "Light" ? palette["SurfaceColor"] : Color.FromArgb(12, 15, 24);
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            SelectedUserIds.Clear();
            foreach (var chk in _checkBoxes)
            {
                if (chk.Checked && chk.AutoCheck)
                {
                    SelectedUserIds.Add((int)chk.Tag);
                }
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
