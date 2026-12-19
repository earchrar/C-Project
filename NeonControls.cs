using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    public static class Neon
    {
        public static readonly Color Cyan = Color.FromArgb(0, 229, 255);
        public static readonly Color Violet = Color.FromArgb(155, 93, 255);
        public static readonly Color Pink = Color.FromArgb(255, 64, 160);
        public static readonly Color Muted = Color.FromArgb(160, 174, 200);
        public static readonly Color Line = Color.FromArgb(70, 80, 115);

        public static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            int d = Math.Max(2, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        // Font ကို pixel unit နဲ့ ဆောက်တယ် => DPI / AutoScale ဘယ်လိုပဲဖြစ်ဖြစ် control size နဲ့ အချိုးကျ ဆက်ရှိနေမယ်
        public static Font Px(float px, FontStyle style = FontStyle.Regular, string family = "Courier New")
        {
            return new Font(family, Math.Max(6f, px), style, GraphicsUnit.Pixel);
        }
    }

    // ───────────────────────── Goal / progress panel ─────────────────────────
    // Design size 780 x 128 — layout အားလုံးကို အဲဒီ size ကနေ scale လုပ်ထားတယ်
    // Burned ပြောင်းတိုင်း ကိန်းဂဏန်းတွေ တဖြည်းဖြည်း တက်လာပြီး progress bar က အရည်လို လှိုင်းလေးနဲ့ ပြည့်တက်လာမယ်
    public class GoalProgressPanel : Control
    {
        private int _target;
        private int _burned;
        private float _shown;        // animation အတွက် ပြနေတဲ့ burned တန်ဖိုး
        private float _wavePhase;
        private float _waveAmp;      // 1 = လှိုင်းအပြည့်၊ 0 = ငြိမ်
        private readonly Timer _anim = new Timer { Interval = 16 };

        public GoalProgressPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            _anim.Tick += OnAnimTick;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _anim.Dispose();
            base.Dispose(disposing);
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Target { get { return _target; } set { _target = value; Invalidate(); } }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Burned
        {
            get { return _burned; }
            set
            {
                _burned = Math.Max(0, value);
                if (DesignMode) { _shown = _burned; Invalidate(); }
                else _anim.Start();
            }
        }

        // တကယ့် progress (DB ကနေ တွက်ထားတဲ့) — animation မပါ
        public int Percent
        {
            get { return _target <= 0 ? 0 : Math.Min(100, (int)Math.Round(_burned * 100.0 / _target)); }
        }

        private float ShownPercent
        {
            get { return _target <= 0 ? 0f : Math.Min(100f, _shown * 100f / _target); }
        }

        private void OnAnimTick(object sender, EventArgs e)
        {
            float diff = _burned - _shown;
            bool moving = Math.Abs(diff) > 0.5f;

            if (moving)
            {
                float step = Math.Max(Math.Abs(diff) * 0.10f, 1f);
                if (step >= Math.Abs(diff)) _shown = _burned;
                else _shown += Math.Sign(diff) * step;
                _waveAmp = 1f;
            }
            else
            {
                _shown = _burned;
                _waveAmp *= 0.93f;
            }

            _wavePhase += 0.22f;
            if (_wavePhase > 1000f) _wavePhase = 0f;

            if (!moving && _waveAmp < 0.03f)
            {
                _waveAmp = 0f;
                _anim.Stop();
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            float s = Math.Min(Width / 780f, Height / 128f);
            if (s <= 0) return;

            Rectangle box = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = Neon.RoundRect(box, (int)(16 * s)))
            using (var fill = new SolidBrush(Color.FromArgb(90, 18, 22, 46)))
            using (var pen = new Pen(Color.FromArgb(140, Neon.Line), 1.2f))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }

            bool hasGoal = _target > 0;
            bool reached = hasGoal && _burned >= _target;
            float sp = ShownPercent;
            int shownBurned = (int)Math.Round(_shown);
            int shownPct = (int)Math.Round(sp);
            float pad = 22 * s;

            using (var f = Neon.Px(13 * s, FontStyle.Bold))
            using (var b = new SolidBrush(Neon.Cyan))
                g.DrawString("YOUR CALORIE GOAL STATUS", f, b, pad, 14 * s);

            if (reached)
            {
                using (var f = Neon.Px(13 * s, FontStyle.Bold))
                using (var b = new SolidBrush(Neon.Pink))
                using (var sf = new StringFormat { Alignment = StringAlignment.Far })
                    g.DrawString("GOAL REACHED!", f, b, new RectangleF(0, 14 * s, Width - pad, 22 * s), sf);
            }

            string[] labels = { "Target", "Burned Today", "Progress" };
            string[] values =
            {
                hasGoal ? _target + " kcal" : "--",
                shownBurned + " kcal",
                hasGoal ? shownPct + "%" : "--"
            };
            Color[] colors = { Color.White, Neon.Cyan, Neon.Pink };

            float colW = (Width - pad * 2) / 3f;
            for (int i = 0; i < 3; i++)
            {
                float x = pad + i * colW;
                using (var lf = Neon.Px(12 * s))
                using (var lb = new SolidBrush(Neon.Muted))
                    g.DrawString(labels[i], lf, lb, x, 42 * s);
                using (var vf = Neon.Px(21 * s, FontStyle.Bold))
                using (var vb = new SolidBrush(colors[i]))
                    g.DrawString(values[i], vf, vb, x, 60 * s);
            }

            // ── Progress bar (အရည်လို တက်လာမယ်) ──
            int barH = Math.Max(8, (int)(14 * s));
            int pctW = (int)(60 * s);
            Rectangle track = new Rectangle((int)pad, (int)(98 * s), (int)(Width - pad * 2 - pctW), barH);
            using (var tp = Neon.RoundRect(track, barH / 2))
            using (var tb = new SolidBrush(Color.FromArgb(120, 50, 58, 90)))
                g.FillPath(tb, tp);

            if (hasGoal && sp > 0.2f)
            {
                float fw = Math.Max(barH, track.Width * sp / 100f);

                using (var gb = new LinearGradientBrush(track, Neon.Cyan, Neon.Pink, LinearGradientMode.Horizontal))
                {
                    gb.InterpolationColors = new ColorBlend
                    {
                        Colors = new[] { Neon.Cyan, Neon.Violet, Neon.Pink },
                        Positions = new[] { 0f, 0.5f, 1f }
                    };

                    if (_waveAmp < 0.02f)
                    {
                        // ငြိမ်နေချိန် — ပုံမှန် ဝိုင်းထောင့် bar
                        Rectangle fr = new Rectangle(track.X, track.Y, (int)fw, barH);
                        using (var fp = Neon.RoundRect(fr, barH / 2))
                            g.FillPath(gb, fp);
                    }
                    else
                    {
                        // တက်နေချိန် — ညာဘက်အစွန်းမှာ လှိုင်းလေး လှုပ်နေမယ်
                        float amp = 3.5f * s * _waveAmp;
                        var pts = new System.Collections.Generic.List<PointF>();
                        pts.Add(new PointF(track.X, track.Y));
                        const int steps = 12;
                        for (int i = 0; i <= steps; i++)
                        {
                            float y = track.Y + barH * (float)i / steps;
                            float x = track.X + fw + amp * (float)Math.Sin(_wavePhase + i * 0.9f);
                            pts.Add(new PointF(x, y));
                        }
                        pts.Add(new PointF(track.X, track.Bottom));

                        using (var clip = Neon.RoundRect(track, barH / 2))
                        {
                            g.SetClip(clip, CombineMode.Intersect);
                            g.FillPolygon(gb, pts.ToArray());
                            g.ResetClip();
                        }
                    }
                }
            }

            using (var pf = Neon.Px(15 * s, FontStyle.Bold))
            using (var pb = new SolidBrush(Color.White))
            using (var sf = new StringFormat
            {
                Alignment = StringAlignment.Far,
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.NoWrap
            })
                g.DrawString(hasGoal ? shownPct + "%" : "No goal", pf, pb,
                    new RectangleF(track.Right + 4 * s, track.Y - 6 * s, pctW - 4 * s, barH + 12 * s), sf);
        }
    }

    // ───────────────────────────── Activity card ─────────────────────────────
    // Design size 244 x 140
    public class ActivityCard : Control
    {
        private bool _hover;

        public ActivityCard()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
        }

        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string Emoji { get; set; }
        public Color Accent { get; set; } = Neon.Cyan;

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            float s = Math.Min(Width / 244f, Height / 140f);
            if (s <= 0) return;

            Rectangle box = new Rectangle(1, 1, Width - 3, Height - 3);
            using (var path = Neon.RoundRect(box, (int)(16 * s)))
            using (var fill = new SolidBrush(Color.FromArgb(_hover ? 120 : 75, 20, 24, 50)))
            using (var pen = new Pen(Color.FromArgb(_hover ? 255 : 120, Accent), _hover ? 2f : 1.2f))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }

            using (var center = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.NoWrap
            })
            {
                // Emoji / icon
                using (var ef = Neon.Px(26 * s, FontStyle.Regular, "Segoe UI Emoji"))
                using (var eb = new SolidBrush(Accent))
                    g.DrawString(Emoji ?? "", ef, eb, new RectangleF(0, 8 * s, Width, 38 * s), center);

                // Title
                using (var tf = Neon.Px(16 * s, FontStyle.Bold))
                    g.DrawString(Title ?? "", tf, Brushes.White, new RectangleF(0, 48 * s, Width, 22 * s), center);

                // Subtitle
                using (var sf = Neon.Px(11 * s))
                using (var sb = new SolidBrush(Neon.Muted))
                    g.DrawString(Subtitle ?? "", sf, sb, new RectangleF(0, 71 * s, Width, 16 * s), center);

                // Button (subtitle အောက်မှာ နေရာအလုံအလောက် ချန်ထားတယ်)
                int bw = (int)(130 * s), bh = (int)(28 * s);
                Rectangle btn = new Rectangle((Width - bw) / 2, (int)(Height - 8 * s - bh), bw, bh);
                using (var bp = Neon.RoundRect(btn, bh / 2))
                using (var bpen = new Pen(Accent, 1.5f))
                {
                    if (_hover) using (var bb = new SolidBrush(Accent)) g.FillPath(bb, bp);
                    g.DrawPath(bpen, bp);
                }
                using (var bf = Neon.Px(12 * s, FontStyle.Bold))
                using (var bb2 = new SolidBrush(_hover ? Color.FromArgb(15, 18, 38) : Accent))
                    g.DrawString("Select & Go", bf, bb2, btn, center);
            }
        }
    }

    // ─────────────────────────────── Neon button ─────────────────────────────
    public class NeonButton : Control
    {
        private bool _hover;

        public NeonButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Font = new Font("Courier New", 10F, FontStyle.Bold);
        }

        public Color Accent { get; set; } = Neon.Cyan;

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

            Rectangle r = new Rectangle(1, 1, Width - 3, Height - 3);
            using (var p = Neon.RoundRect(r, Math.Max(2, Height / 2 - 2)))
            using (var pen = new Pen(Accent, 1.6f))
            {
                using (var fill = new SolidBrush(_hover ? Accent : Color.FromArgb(70, 18, 22, 46)))
                    g.FillPath(fill, p);
                g.DrawPath(pen, p);
            }
            using (var sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                FormatFlags = StringFormatFlags.NoWrap
            })
            using (var b = new SolidBrush(_hover ? Color.FromArgb(15, 18, 38) : Accent))
                g.DrawString(Text, Font, b, new RectangleF(0, 0, Width, Height), sf);
        }
    }
}