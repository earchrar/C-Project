using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    public class GlowButton : Button
    {
        private bool _hover;
        private bool _down;

        public GlowButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.Transparent;
            ForeColor = Color.White;
            Font = new Font("Courier New", 12F, FontStyle.Bold);
            Cursor = Cursors.Hand;
            Size = new Size(420, 48);

            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor, true);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaintBackground(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // hover မှာ glow ပတ်လည်ထွက်ဖို့ နေရာချန်
            int m = 4;
            Rectangle rect = new Rectangle(m, m, Width - 1 - m * 2, Height - 1 - m * 2);
            if (rect.Width <= 0 || rect.Height <= 0) return;

            // Pink -> Magenta -> Cyan
            Color c1 = Color.FromArgb(255, 51, 153);
            Color c2 = Color.FromArgb(204, 0, 204);
            Color c3 = Color.FromArgb(0, 204, 255);

            if (_hover)
            {
                c1 = Color.FromArgb(255, 105, 180);
                c2 = Color.FromArgb(232, 70, 232);
                c3 = Color.FromArgb(70, 232, 255);
            }
            if (_down)
            {
                c1 = Color.FromArgb(210, 30, 120);
                c2 = Color.FromArgb(160, 0, 160);
                c3 = Color.FromArgb(0, 160, 210);
                rect.Offset(0, 1);
            }

            using (GraphicsPath path = RoundedPath(rect, 12))
            {
                // Glow (hover အချိန်)
                if (_hover && !_down)
                {
                    for (int i = 3; i >= 1; i--)
                    {
                        using (var glow = new Pen(Color.FromArgb(28, c2), i * 2.5f))
                            g.DrawPath(glow, path);
                    }
                }

                using (var brush = new LinearGradientBrush(rect, c1, c3, LinearGradientMode.Horizontal))
                {
                    brush.InterpolationColors = new ColorBlend
                    {
                        Colors = new[] { c1, c2, c3 },
                        Positions = new[] { 0f, 0.5f, 1f }
                    };
                    g.FillPath(brush, path);
                }

                // အပေါ်ပိုင်း အလင်းတန်း (glass shine)
                Rectangle shine = new Rectangle(rect.X, rect.Y, rect.Width, rect.Height / 2);
                using (var sb = new LinearGradientBrush(shine,
                    Color.FromArgb(_hover ? 70 : 45, 255, 255, 255),
                    Color.FromArgb(0, 255, 255, 255), LinearGradientMode.Vertical))
                {
                    g.SetClip(path);
                    g.FillRectangle(sb, shine);
                    g.ResetClip();
                }

                using (var pen = new Pen(Color.FromArgb(_hover ? 200 : 110, 255, 255, 255), 1.2f))
                    g.DrawPath(pen, path);
            }

            TextRenderer.DrawText(g, Text, Font, rect, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }

        private GraphicsPath RoundedPath(Rectangle r, int radius)
        {
            GraphicsPath p = new GraphicsPath();
            int d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }
}