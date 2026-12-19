using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    public class GlassPanel : Panel
    {
        public GlassPanel()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            this.BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);

            using (GraphicsPath path = GetRoundedRectanglePath(rect, 25))
            {
                // ဖန်သားကဲ့သို့ သိမ်မွေ့သော အကြည်ရောင်နောက်ခံ (Semi-transparent Glass Fill)
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(40, 255, 255, 255)))
                {
                    g.FillPath(brush, path);
                }

                // ကတ်ပြားပတ်လည်တွင် လှပသော အလင်းတန်းဘောင်လေး ထည့်သွင်းခြင်း
                using (Pen pen = new Pen(Color.FromArgb(100, 255, 255, 255), 1.5f))
                {
                    g.DrawPath(pen, path);
                }
            }
        }

        private GraphicsPath GetRoundedRectanglePath(Rectangle rect, int radius)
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
}