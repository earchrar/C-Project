using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    internal static class ProfileTheme
    {
        public static readonly Color Cyan = Color.FromArgb(0, 229, 255);
        public static readonly Color Violet = Color.FromArgb(155, 92, 255);
        public static readonly Color Pink = Color.FromArgb(255, 64, 160);
        public static readonly Color Muted = Color.FromArgb(160, 174, 200);
        public static readonly Color Soft = Color.FromArgb(203, 213, 235);

        public static GraphicsPath RoundedRect(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    /// <summary>Circular avatar with a neon gradient ring and the user's initial.</summary>
    internal class AvatarPanel : Control
    {
        private string _letter = "?";

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Letter
        {
            get { return _letter; }
            set { _letter = string.IsNullOrEmpty(value) ? "?" : value; Invalidate(); }
        }

        public AvatarPanel()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Size = new Size(120, 120);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            Rectangle circle = new Rectangle(6, 6, Width - 13, Height - 13);

            using (Pen glow = new Pen(Color.FromArgb(45, ProfileTheme.Violet), 9f))
            {
                g.DrawEllipse(glow, circle);
            }

            using (LinearGradientBrush lgb = new LinearGradientBrush(ClientRectangle, ProfileTheme.Cyan, ProfileTheme.Pink, 45f))
            {
                lgb.InterpolationColors = new ColorBlend(3)
                {
                    Colors = new Color[] { ProfileTheme.Cyan, ProfileTheme.Violet, ProfileTheme.Pink },
                    Positions = new float[] { 0f, 0.5f, 1f }
                };
                using (Pen ring = new Pen(lgb, 3f))
                {
                    g.DrawEllipse(ring, circle);
                }
            }

            Rectangle inner = Rectangle.Inflate(circle, -7, -7);
            using (SolidBrush fill = new SolidBrush(Color.FromArgb(215, 22, 27, 46)))
            {
                g.FillEllipse(fill, inner);
            }

            using (Font f = new Font("Courier New", Height * 0.34f, FontStyle.Bold, GraphicsUnit.Pixel))
            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (SolidBrush txt = new SolidBrush(Color.White))
            {
                g.DrawString(_letter, f, txt, new RectangleF(inner.X, inner.Y, inner.Width, inner.Height), sf);
            }
        }
    }

    internal enum SidebarIcon { Dashboard, Activity, Profile, Logout }

    /// <summary>Sidebar navigation item: GDI+ icon + text, hover / active / danger states.</summary>
    internal class SidebarButton : Control
    {
        private bool _hover;
        private bool _active;
        private bool _danger;
        private SidebarIcon _icon;

        public SidebarIcon IconKind { get { return _icon; } set { _icon = value; Invalidate(); } }
        public bool Active { get { return _active; } set { _active = value; Invalidate(); } }
        public bool Danger { get { return _danger; } set { _danger = value; Invalidate(); } }

        public SidebarButton()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Font = new Font("Courier New", 11F, FontStyle.Bold);
            Size = new Size(240, 50);
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hover = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hover = false; Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color accent = _danger ? ProfileTheme.Pink : ProfileTheme.Cyan;
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);

            using (GraphicsPath path = ProfileTheme.RoundedRect(rect, 12))
            {
                if (_active)
                {
                    using (LinearGradientBrush lgb = new LinearGradientBrush(rect,
                        Color.FromArgb(80, ProfileTheme.Cyan), Color.FromArgb(80, ProfileTheme.Violet), 0f))
                    {
                        g.FillPath(lgb, path);
                    }
                    using (Pen p = new Pen(Color.FromArgb(170, accent), 1.5f))
                    {
                        g.DrawPath(p, path);
                    }
                    using (SolidBrush bar = new SolidBrush(accent))
                    using (GraphicsPath barPath = ProfileTheme.RoundedRect(new Rectangle(0, 12, 4, Height - 25), 2))
                    {
                        g.FillPath(bar, barPath);
                    }
                }
                else if (_hover)
                {
                    using (SolidBrush b = new SolidBrush(_danger ? Color.FromArgb(45, ProfileTheme.Pink) : Color.FromArgb(32, 255, 255, 255)))
                    {
                        g.FillPath(b, path);
                    }
                }
            }

            bool lit = _active || _hover;
            Color fg = lit ? (_danger ? ProfileTheme.Pink : Color.White) : ProfileTheme.Soft;
            Color iconCol = lit ? accent : ProfileTheme.Soft;

            Rectangle iconRect = new Rectangle(20, (Height - 22) / 2, 22, 22);
            DrawIcon(g, iconRect, iconCol);

            TextRenderer.DrawText(g, Text, Font, new Rectangle(56, 0, Width - 64, Height), fg,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }

        private void DrawIcon(Graphics g, Rectangle r, Color col)
        {
            float x = r.X, y = r.Y;
            using (Pen p = new Pen(col, 1.8f))
            {
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                p.LineJoin = LineJoin.Round;

                switch (_icon)
                {
                    case SidebarIcon.Dashboard:
                        g.DrawRectangle(p, x + 1, y + 1, 8, 8);
                        g.DrawRectangle(p, x + 13, y + 1, 8, 8);
                        g.DrawRectangle(p, x + 1, y + 13, 8, 8);
                        g.DrawRectangle(p, x + 13, y + 13, 8, 8);
                        break;

                    case SidebarIcon.Activity:
                        g.DrawLines(p, new PointF[]
                        {
                            new PointF(x, y + 11), new PointF(x + 5, y + 11),
                            new PointF(x + 8, y + 3), new PointF(x + 13, y + 19),
                            new PointF(x + 16, y + 11), new PointF(x + 22, y + 11)
                        });
                        break;

                    case SidebarIcon.Profile:
                        g.DrawEllipse(p, x + 6.5f, y + 1, 9, 9);
                        g.DrawArc(p, x + 2, y + 13, 18, 16, 180, 180);
                        break;

                    case SidebarIcon.Logout:
                        g.DrawLines(p, new PointF[]
                        {
                            new PointF(x + 9, y + 2), new PointF(x + 2, y + 2),
                            new PointF(x + 2, y + 20), new PointF(x + 9, y + 20)
                        });
                        g.DrawLine(p, x + 8, y + 11, x + 20, y + 11);
                        g.DrawLines(p, new PointF[]
                        {
                            new PointF(x + 16, y + 7), new PointF(x + 20, y + 11), new PointF(x + 16, y + 15)
                        });
                        break;
                }
            }
        }
    }

    /// <summary>
    /// One single glass box that shows all profile rows
    /// (Username / Email / Phone / Address / Gender) as read-only text.
    /// </summary>
    internal class ProfileInfoPanel : Control
    {
        private static readonly string[] Captions = { "Username", "Email", "Phone Number", "Address", "Gender" };
        private static readonly Color[] Dots = { ProfileTheme.Cyan, ProfileTheme.Violet, ProfileTheme.Pink, ProfileTheme.Cyan, ProfileTheme.Violet };
        private readonly string[] _values = { "", "", "", "", "" };

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Username { get { return _values[0]; } set { _values[0] = value ?? ""; Invalidate(); } }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Email { get { return _values[1]; } set { _values[1] = value ?? ""; Invalidate(); } }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Phone { get { return _values[2]; } set { _values[2] = value ?? ""; Invalidate(); } }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Address { get { return _values[3]; } set { _values[3] = value ?? ""; Invalidate(); } }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Gender { get { return _values[4]; } set { _values[4] = value ?? ""; Invalidate(); } }

        public ProfileInfoPanel()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Size = new Size(662, 340);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = ProfileTheme.RoundedRect(rect, 16))
            {
                using (SolidBrush fill = new SolidBrush(Color.FromArgb(95, 22, 27, 46)))
                {
                    g.FillPath(fill, path);
                }
                using (Pen border = new Pen(Color.FromArgb(70, 255, 255, 255), 1f))
                {
                    g.DrawPath(border, path);
                }
            }

            int rows = Captions.Length;
            int rowH = Height / rows;

            using (StringFormat sf = new StringFormat
            {
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            })
            using (Font capFont = new Font("Courier New", 11F, FontStyle.Bold))
            using (Font valFont = new Font("Courier New", 12.5F, FontStyle.Bold))
            using (SolidBrush capBrush = new SolidBrush(ProfileTheme.Soft))
            using (SolidBrush valBrush = new SolidBrush(Color.White))
            using (Pen divider = new Pen(Color.FromArgb(45, 255, 255, 255), 1f))
            {
                for (int i = 0; i < rows; i++)
                {
                    int top = i * rowH;

                    if (i > 0)
                    {
                        g.DrawLine(divider, 24, top, Width - 24, top);
                    }

                    using (SolidBrush dot = new SolidBrush(Dots[i]))
                    {
                        g.FillEllipse(dot, 28, top + rowH / 2 - 4, 8, 8);
                    }

                    g.DrawString(Captions[i], capFont, capBrush, new RectangleF(50, top, 170, rowH), sf);

                    string shown = string.IsNullOrWhiteSpace(_values[i]) ? "—" : _values[i];
                    g.DrawString(shown, valFont, valBrush, new RectangleF(230, top, Width - 250, rowH), sf);
                }
            }
        }
    }
}