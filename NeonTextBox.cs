using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FitnessTrackerAssignment
{
    public class NeonTextBox : UserControl
    {
        private const int EM_SETCUEBANNER = 0x1501;

        private static readonly Color FillColor = Color.FromArgb(24, 30, 58);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        private readonly TextBox _inner;
        private bool _focused;
        private string _placeholder = "";

        public int CornerRadius { get; set; } = 10;

        [Browsable(true)]
        public string Placeholder
        {
            get { return _placeholder; }
            set { _placeholder = value ?? ""; ApplyCue(); }
        }

        [Browsable(true)]
        public override string Text
        {
            get { return _inner.Text; }
            set { _inner.Text = value; }
        }

        public NeonTextBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.Transparent;
            Height = 44;

            _inner = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = FillColor,
                ForeColor = Neon.Cyan,
                Font = Neon.Px(15, FontStyle.Bold),
                Dock = DockStyle.None
            };

            _inner.GotFocus += (s, e) => { _focused = true; Invalidate(); };
            _inner.LostFocus += (s, e) => { _focused = false; Invalidate(); };
            _inner.TextChanged += (s, e) => OnTextChanged(e);
            _inner.KeyDown += (s, e) => OnKeyDown(e);
            _inner.HandleCreated += (s, e) => ApplyCue();

            Controls.Add(_inner);
            LayoutInner();
        }

        private void ApplyCue()
        {
            if (_inner != null && _inner.IsHandleCreated)
                SendMessage(_inner.Handle, EM_SETCUEBANNER, (IntPtr)1, _placeholder);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutInner();
        }

        private void LayoutInner()
        {
            if (_inner == null) return;
            int padX = 16;
            int innerH = _inner.Font.Height + 6;
            int padY = Math.Max(4, (Height - innerH) / 2);
            _inner.SetBounds(padX, padY, Math.Max(10, Width - padX * 2), innerH);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle box = new Rectangle(2, 2, Width - 5, Height - 5);
            if (box.Width <= 0 || box.Height <= 0) return;

            using (var path = Neon.RoundRect(box, CornerRadius))
            {
                // နောက်ခံ
                using (var fill = new SolidBrush(FillColor))
                    g.FillPath(fill, path);

                if (_focused)
                {
                    Color pink = Color.FromArgb(255, 51, 153);
                    Color magenta = Color.FromArgb(204, 0, 204);
                    Color cyan = Color.FromArgb(0, 204, 255);

                    // Glow
                    for (int i = 3; i >= 1; i--)
                    {
                        using (var gb = new LinearGradientBrush(box, pink, cyan, LinearGradientMode.Horizontal))
                        {
                            gb.InterpolationColors = new ColorBlend
                            {
                                Colors = new[] { Color.FromArgb(30, pink), Color.FromArgb(30, magenta), Color.FromArgb(30, cyan) },
                                Positions = new[] { 0f, 0.5f, 1f }
                            };
                            using (var glow = new Pen(gb, i * 2.5f))
                                g.DrawPath(glow, path);
                        }
                    }

                    // Gradient ဘောင်
                    using (var brush = new LinearGradientBrush(box, pink, cyan, LinearGradientMode.Horizontal))
                    {
                        brush.InterpolationColors = new ColorBlend
                        {
                            Colors = new[] { pink, magenta, cyan },
                            Positions = new[] { 0f, 0.5f, 1f }
                        };
                        using (var pen = new Pen(brush, 1.8f))
                            g.DrawPath(pen, path);
                    }
                }
                else
                {
                    using (var pen = new Pen(Color.FromArgb(120, Neon.Line), 1.2f))
                        g.DrawPath(pen, path);
                }
            }
        }

        public new bool Focus()
        {
            return _inner.Focus();
        }
    }
}