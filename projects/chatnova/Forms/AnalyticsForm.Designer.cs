namespace ChatNova.Forms
{
    partial class AnalyticsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>
        /// Minimal InitializeComponent — wires form-level event handlers only.
        /// All controls are created programmatically in AnalyticsForm.cs (BuildUI method)
        /// to avoid Guna Designer-serialization issues.
        /// </summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();

            // ── Form ────────────────────────────────────────────────
            this.ClientSize      = new System.Drawing.Size(900, 620);
            this.MinimumSize     = new System.Drawing.Size(900, 620);
            this.Name            = "AnalyticsForm";
            this.Text            = "Analytics Dashboard";
            this.StartPosition   = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.MaximizeBox     = false;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;

            // Wire form events
            this.Load       += new System.EventHandler(this.AnalyticsForm_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.AnalyticsForm_FormClosed);

            this.ResumeLayout(false);
        }
    }
}
