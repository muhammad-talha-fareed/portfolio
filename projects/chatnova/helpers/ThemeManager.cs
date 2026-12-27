using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ChatNova.Helpers
{
    /// <summary>
    /// Feature 5 — Dark / Light Mode Toggle.
    /// Static class that applies a theme palette to any Form and all its child controls.
    /// Two palettes: "Dark" (existing app colours) and "Light".
    /// </summary>
    public static class ThemeManager
    {
        public static string CurrentTheme { get; private set; } = "Dark";
        public static bool ThemeChangedLocally { get; set; } = false;

        // ===========================================================
        // PALETTE DEFINITIONS
        // ===========================================================

        private static readonly Dictionary<string, Color> DarkPalette = new Dictionary<string, Color>
        {
            { "BackColor",      Color.FromArgb(13,  15,  20)  },
            { "ForeColor",      Color.FromArgb(215, 222, 240) },
            { "AccentColor",    Color.FromArgb(79,  142, 247) },
            { "PanelColor",     Color.FromArgb(15,  18,  28)  },
            { "SurfaceColor",   Color.FromArgb(22,  27,  36)  },
            { "BorderColor",    Color.FromArgb(38,  50,  78)  },
            { "MutedText",      Color.FromArgb(107, 122, 153) },
            { "InputBack",      Color.FromArgb(22,  27,  36)  },
            { "ButtonBack",     Color.FromArgb(79,  142, 247) },
            { "ButtonFore",     Color.White                    },
        };

        private static readonly Dictionary<string, Color> LightPalette = new Dictionary<string, Color>
        {
            { "BackColor",      Color.FromArgb(245, 247, 252) },
            { "ForeColor",      Color.FromArgb(30,  40,  60)  },
            { "AccentColor",    Color.FromArgb(62,  120, 232) },
            { "PanelColor",     Color.FromArgb(255, 255, 255) },
            { "SurfaceColor",   Color.FromArgb(235, 238, 248) },
            { "BorderColor",    Color.FromArgb(200, 210, 230) },
            { "MutedText",      Color.FromArgb(110, 125, 155) },
            { "InputBack",      Color.FromArgb(240, 244, 252) },
            { "ButtonBack",     Color.FromArgb(62,  120, 232) },
            { "ButtonFore",     Color.White                    },
        };

        // ===========================================================
        // PUBLIC API
        // ===========================================================

        /// <summary>
        /// Returns the colour palette for the given theme name.
        /// Falls back to Dark on unknown theme.
        /// </summary>
        public static Dictionary<string, Color> GetColors(string theme)
        {
            return (theme == "Light") ? LightPalette : DarkPalette;
        }

        /// <summary>
        /// Applies the given theme to the form and all descendant controls.
        /// Safe to call at any time — does not throw.
        /// </summary>
        public static void Apply(Form form, string theme)
        {
            try
            {
                CurrentTheme = theme;
                if (form == null) return;
                var palette = GetColors(theme);
                ApplyToControl(form, palette);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[ThemeManager.Apply] " + ex.Message);
            }
        }

        // ===========================================================
        // INTERNAL RECURSIVE APPLICATOR
        // ===========================================================

        private static void ApplyToControl(Control ctrl, Dictionary<string, Color> palette)
        {
            if (ctrl == null) return;

            try
            {
                // Determine whether this is a "surface" (panel/group) or form
                if (ctrl is Form)
                {
                    ctrl.BackColor = palette["BackColor"];
                    ctrl.ForeColor = palette["ForeColor"];
                }
                else if (ctrl is Panel || ctrl is GroupBox || ctrl is TabPage)
                {
                    ctrl.BackColor = palette["PanelColor"];
                    ctrl.ForeColor = palette["ForeColor"];
                }
                else if (ctrl is Label)
                {
                    // Preserve transparent backgrounds — only change ForeColor
                    if (ctrl.BackColor != Color.Transparent)
                        ctrl.BackColor = palette["PanelColor"];
                    ctrl.ForeColor = palette["ForeColor"];
                }
                else if (ctrl is TextBox || ctrl is RichTextBox)
                {
                    ctrl.BackColor = palette["InputBack"];
                    ctrl.ForeColor = palette["ForeColor"];
                }
                else if (ctrl is ListBox)
                {
                    ctrl.BackColor = palette["SurfaceColor"];
                    ctrl.ForeColor = palette["ForeColor"];
                }
                else if (ctrl is Button btn)
                {
                    if (btn.FlatStyle == FlatStyle.Flat && btn.Height <= 26)
                    {
                        // Make small utility buttons blend into the panel
                        btn.BackColor = palette["PanelColor"];
                        btn.ForeColor = palette["AccentColor"];
                        btn.FlatAppearance.BorderColor = palette["BorderColor"];
                    }
                    else
                    {
                        ctrl.BackColor = palette["ButtonBack"];
                        ctrl.ForeColor = palette["ButtonFore"];
                    }
                }
                else
                {
                    // Guna controls and others — set what we can safely
                    try { ctrl.BackColor = palette["PanelColor"];  } catch { }
                    try { ctrl.ForeColor = palette["ForeColor"];   } catch { }
                }

                // Recurse into children
                foreach (Control child in ctrl.Controls)
                    ApplyToControl(child, palette);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[ThemeManager.ApplyToControl] " + ctrl?.Name + ": " + ex.Message);
            }
        }
    }
}
