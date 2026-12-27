using System.Drawing;
using System.Windows.Forms;

namespace ChatNova.Forms
{
    /// <summary>
    /// Custom color table for dark-themed ContextMenuStrip / ToolStrip.
    /// Assign via: menu.Renderer = new DarkMenuRenderer();
    /// </summary>
    public sealed class DarkMenuColorTable : ProfessionalColorTable
    {
        private Color GetColor(string key) => ChatNova.Helpers.ThemeManager.GetColors(ChatNova.Helpers.ThemeManager.CurrentTheme)[key];
        
        private Color BG        => GetColor("SurfaceColor");
        private Color HIGHLIGHT => ChatNova.Helpers.ThemeManager.CurrentTheme == "Light" ? Color.FromArgb(220, 230, 245) : Color.FromArgb(38,  50,  78);
        private Color BORDER    => GetColor("BorderColor");
        private Color SEP       => GetColor("BorderColor");

        // ── Menu background ──────────────────────────────────────────────────
        public override Color MenuBorder                          => BORDER;
        public override Color MenuItemBorder                      => Color.Transparent;
        public override Color MenuItemSelected                    => HIGHLIGHT;
        public override Color MenuItemSelectedGradientBegin       => HIGHLIGHT;
        public override Color MenuItemSelectedGradientEnd         => HIGHLIGHT;
        public override Color MenuItemPressedGradientBegin        => HIGHLIGHT;
        public override Color MenuItemPressedGradientEnd          => HIGHLIGHT;
        public override Color MenuItemPressedGradientMiddle       => HIGHLIGHT;
        public override Color ToolStripDropDownBackground         => BG;
        public override Color ImageMarginGradientBegin            => BG;
        public override Color ImageMarginGradientMiddle           => BG;
        public override Color ImageMarginGradientEnd              => BG;

        // ── Separator ────────────────────────────────────────────────────────
        public override Color SeparatorDark                       => SEP;
        public override Color SeparatorLight                      => SEP;
    }

    public sealed class DarkMenuRenderer : ToolStripProfessionalRenderer
    {
        public DarkMenuRenderer() : base(new DarkMenuColorTable())
        {
            RoundedEdges = false;
        }

        // Force text forecolor — the base renderer ignores ForeColor on items
        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            var palette = ChatNova.Helpers.ThemeManager.GetColors(ChatNova.Helpers.ThemeManager.CurrentTheme);
            e.TextColor = palette["ForeColor"];
            base.OnRenderItemText(e);
        }

        // Remove the checkmark column gap
        protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
        {
            var palette = ChatNova.Helpers.ThemeManager.GetColors(ChatNova.Helpers.ThemeManager.CurrentTheme);
            e.Graphics.FillRectangle(
                new System.Drawing.SolidBrush(palette["SurfaceColor"]),
                e.AffectedBounds);
        }

        // Dark border around the whole dropdown
        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            var palette = ChatNova.Helpers.ThemeManager.GetColors(ChatNova.Helpers.ThemeManager.CurrentTheme);
            var r = e.AffectedBounds;
            r.Width--;
            r.Height--;
            e.Graphics.DrawRectangle(
                new System.Drawing.Pen(palette["BorderColor"], 1),
                r);
        }
    }
}
