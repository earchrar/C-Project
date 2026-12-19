using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    // Neon theme နဲ့ ကိုက်တဲ့ ရိုးရိုး Bar chart control (Toolbox ထဲမှာ Build ပြီးရင် ပေါ်လာမယ်)
    public class BarChartPanel : Control
    {
        private List<KeyValuePair<string, double>> _data = new List<KeyValuePair<string, double>>();

        private static readonly Color[] Palette =
        {
            Color.FromArgb(0, 229, 255),    // cyan
            Color.FromArgb(155, 93, 255),   // purple
            Color.FromArgb(255, 64, 160)    // pink
        };

        public BarChartPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = new Font("Courier New", 9F, FontStyle.Bold);
        }

        public void SetData(IEnumerable<KeyValuePair<string, double>> data)
        {
            _data = data.ToList();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // card background
            Rectangle card = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = RoundRect(card, 14))
            using (var fill = new SolidBrush(Color.FromArgb(150, 20, 24, 48)))
            using (var pen = new Pen(Color.FromArgb(70, 80, 115)))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }

            int left = 80, right = 30, top = 35, bottom = 40;
            Rectangle plot = new Rectangle(left, top, Width - left - right, Height - top - bottom);
            if (plot.Width <= 0 || plot.Height <= 0) return;

            using (var muted = new SolidBrush(Color.FromArgb(160, 174, 200)))
            using (var grid = new Pen(Color.FromArgb(50, 70, 80, 115)))
            using (var axis = new Pen(Color.FromArgb(110, 120, 160), 2))
            {
                g.DrawString("Calories (kcal)", Font, muted, 10, 8);

                double max = _data.Count == 0 ? 0 : _data.Max(d => d.Value);
                double step = NiceStep(max <= 0 ? 50 : max, 4);
                double yMax = Math.Max(step * Math.Ceiling(max / step), step);

                // gridlines + y labels
                for (double v = 0; v <= yMax + 0.001; v += step)
                {
                    float y = plot.Bottom - (float)(v / yMax * plot.Height);
                    g.DrawLine(grid, plot.Left, y, plot.Right, y);
                    string s = v.ToString("0");
                    SizeF sz = g.MeasureString(s, Font);
                    g.DrawString(s, Font, muted, plot.Left - sz.Width - 8, y - sz.Height / 2);
                }
                g.DrawLine(axis, plot.Left, plot.Top, plot.Left, plot.Bottom);
                g.DrawLine(axis, plot.Left, plot.Bottom, plot.Right, plot.Bottom);

                if (_data.Count == 0) return;

                float slot = plot.Width / (float)_data.Count;
                float barW = Math.Min(slot * 0.5f, 90f);

                for (int i = 0; i < _data.Count; i++)
                {
                    Color c = Palette[i % Palette.Length];
                    float h = (float)(_data[i].Value / yMax * plot.Height);
                    float x = plot.Left + slot * i + (slot - barW) / 2f;
                    RectangleF bar = new RectangleF(x, plot.Bottom - h, barW, Math.Max(h, 0));

                    if (h > 1)
                    {
                        using (var glow = new Pen(Color.FromArgb(70, c), 6))
                            g.DrawRectangle(glow, bar.X, bar.Y, bar.Width, bar.Height);
                        using (var br = new LinearGradientBrush(bar, c, Color.FromArgb(120, c), 90f))
                            g.FillRectangle(br, bar);

                        string val = _data[i].Value.ToString("0.#");
                        SizeF vs = g.MeasureString(val, Font);
                        using (var tb = new SolidBrush(c))
                            g.DrawString(val, Font, tb, x + (barW - vs.Width) / 2, bar.Y - vs.Height - 2);
                    }

                    SizeF ns = g.MeasureString(_data[i].Key, Font);
                    g.DrawString(_data[i].Key, Font, Brushes.White,
                        plot.Left + slot * i + (slot - ns.Width) / 2, plot.Bottom + 8);
                }
            }
        }

        private static double NiceStep(double max, int ticks)
        {
            double raw = max / ticks;
            double mag = Math.Pow(10, Math.Floor(Math.Log10(raw)));
            double n = raw / mag;
            double nice = n <= 1 ? 1 : n <= 2 ? 2 : n <= 5 ? 5 : 10;
            return nice * mag;
        }

        private static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }
}