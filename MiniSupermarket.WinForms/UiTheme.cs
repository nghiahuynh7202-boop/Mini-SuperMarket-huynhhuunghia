using System.Drawing.Drawing2D;
using System.Globalization;

namespace MiniSupermarket.WinForms
{
    // Màu, font và các thành phần giao diện dùng chung cho mọi form
    public static class UiTheme
    {
        public static readonly Color Primary = Color.FromArgb(53, 89, 125);      // xanh dương bụi
        public static readonly Color PrimaryHover = Color.FromArgb(41, 71, 100);
        public static readonly Color PrimaryDark = Color.FromArgb(39, 67, 95);
        public static readonly Color SideHover = Color.FromArgb(65, 103, 144);
        public static readonly Color SideLine = Color.FromArgb(80, 115, 153);
        public static readonly Color SideMuted = Color.FromArgb(219, 231, 244);
        public static readonly Color Honey = Color.FromArgb(246, 208, 138);      // vàng mật: mục menu đang chọn
        public static readonly Color HoneyText = Color.FromArgb(58, 42, 12);
        public static readonly Color Soft = Color.FromArgb(229, 238, 247);
        public static readonly Color SoftHover = Color.FromArgb(213, 227, 241);
        public static readonly Color Page = Color.FromArgb(245, 248, 251);
        public static readonly Color Line = Color.FromArgb(217, 221, 227);
        public static readonly Color FieldLine = Color.FromArgb(170, 178, 192);
        public static readonly Color Ink = Color.FromArgb(27, 33, 48);
        public static readonly Color Muted = Color.FromArgb(86, 96, 114);
        public static readonly Color Danger = Color.FromArgb(176, 50, 37);
        public static readonly Color DangerTint = Color.FromArgb(251, 234, 232);
        public static readonly Color Disabled = Color.FromArgb(213, 217, 224);
        public static readonly Color DisabledText = Color.FromArgb(76, 85, 104);

        public static readonly CultureInfo Vietnamese = CultureInfo.GetCultureInfo("vi-VN");

        public static string Money(decimal value) => value.ToString("N0", Vietnamese);

        // Toàn bộ kích thước trong code tính ở 96 DPI; phóng theo màn hình một lần sau khi dựng xong.
        // Font tính bằng point nên tự phóng, không cần xử lý.
        public static void ScaleForDpi(Form form)
        {
            form.AutoScaleMode = AutoScaleMode.None;
            float factor = form.DeviceDpi / 96f;
            if (factor != 1f) form.Scale(new SizeF(factor, factor));
        }

        public static Font Font(float size, FontStyle style = FontStyle.Regular) => new("Segoe UI", size, style);

        public static GraphicsPath RoundedPath(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = Line;
            grid.RowHeadersVisible = false;
            grid.AllowUserToResizeRows = false;
            grid.EnableHeadersVisualStyles = false;
            grid.Font = Font(10F);

            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = grid.LogicalToDeviceUnits(38);
            grid.ColumnHeadersDefaultCellStyle.BackColor = Soft;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = PrimaryDark;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Soft;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = PrimaryDark;
            grid.ColumnHeadersDefaultCellStyle.Font = Font(9.5F, FontStyle.Bold);

            grid.RowTemplate.Height = grid.LogicalToDeviceUnits(40);
            grid.DefaultCellStyle.ForeColor = Ink;
            grid.DefaultCellStyle.SelectionBackColor = Soft;
            grid.DefaultCellStyle.SelectionForeColor = Ink;
            grid.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
        }

        // Ô nhập chữ có viền bo góc
        public static RoundedPanel Box(TextBox input, float fontSize = 10.5F)
        {
            input.BorderStyle = BorderStyle.None;
            input.Font = Font(fontSize);
            input.BackColor = Color.White;

            var box = new RoundedPanel { BorderColor = FieldLine, Radius = 8, Height = input.PreferredHeight + 16 };
            box.Controls.Add(input);
            box.Layout += (s, e) =>
                input.SetBounds(10, (box.Height - input.Height) / 2, box.Width - 20, input.Height);
            box.Click += (s, e) => input.Focus();
            input.Enter += (s, e) => box.BorderColor = Primary;
            input.Leave += (s, e) => box.BorderColor = FieldLine;
            return box;
        }

        // Bố cục chung cho các trang quản lý: thanh tìm kiếm, bảng bên trái, ô nhập và nút bên phải
        public static void BuildCrud(Form form, Control[] toolbar, DataGridView grid,
            (string Label, Control Input)[] fields, RoundedButton[] actions)
        {
            form.SuspendLayout();
            form.Controls.Clear();
            form.BackColor = Page;
            form.Padding = new Padding(12);
            form.Font = Font(10F);

            var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = toolbar.Length == 0 ? 0 : 50, WrapContents = false };
            foreach (var control in toolbar)
            {
                var item = control is TextBox text ? Box(text) : control;
                if (control is TextBox) item.Width = 280;
                item.Margin = new Padding(0, control is ComboBox ? 6 : 0, 8, 0);
                if (item is RoundedButton button) button.Size = new Size(90, 36);
                top.Controls.Add(item);
            }

            StyleGrid(grid);
            grid.Dock = DockStyle.Fill;
            var gridCard = new RoundedPanel { Dock = DockStyle.Fill, Padding = new Padding(6) };
            gridCard.Controls.Add(grid);

            var rows = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, AutoScroll = true, BackColor = Color.White };
            rows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            foreach (var (label, input) in fields)
            {
                AddRow(rows, new Label { Text = label, AutoSize = true, ForeColor = Muted, Margin = new Padding(0, 8, 0, 2) });
                Control item = input is TextBox text ? Box(text) : input;
                item.Dock = DockStyle.Top;
                item.Margin = new Padding(0);
                if (input is TextBox { Multiline: true } area)
                {
                    item.Height = 90;
                    item.Layout += (s, e) => area.SetBounds(10, 8, item.Width - 20, item.Height - 16);
                }
                AddRow(rows, item);
            }

            bool first = true;
            foreach (var button in actions)
            {
                button.Height = 40;
                button.Dock = DockStyle.Top;
                button.Margin = new Padding(0, first ? 18 : 8, 0, 0);
                first = false;
                AddRow(rows, button);
            }

            // Hàng trống cuối cùng nhận phần chiều cao thừa, để nút không bị kéo to
            AddRow(rows, new Panel { Height = 0, Margin = new Padding(0) });

            var side = new RoundedPanel { Dock = DockStyle.Right, Width = 320, Padding = new Padding(16, 8, 16, 12) };
            side.Controls.Add(rows);

            var gap = new Panel { Dock = DockStyle.Right, Width = 12 };

            // Control Fill thêm trước, control Right/Top thêm sau
            form.Controls.Add(gridCard);
            form.Controls.Add(gap);
            form.Controls.Add(side);
            form.Controls.Add(top);
            form.ResumeLayout(true);
        }

        private static void AddRow(TableLayoutPanel panel, Control control)
        {
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.Controls.Add(control);
        }
    }

    // Khung trắng bo góc có viền
    public class RoundedPanel : Panel
    {
        private Color _borderColor = UiTheme.Line;

        public int Radius { get; set; } = 10;

        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        public RoundedPanel()
        {
            BackColor = Color.White;
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent?.BackColor ?? UiTheme.Page);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = UiTheme.RoundedPath(new Rectangle(0, 0, Width - 1, Height - 1), Radius);
            using var fill = new SolidBrush(BackColor);
            using var border = new Pen(BorderColor);
            e.Graphics.FillPath(fill, path);
            e.Graphics.DrawPath(border, path);
        }
    }

    public enum ButtonKind { Primary, Soft, Danger, Nav, SideOutline }

    // Nút bo góc tự vẽ; Selected dùng cho mục menu đang mở
    public class RoundedButton : Button
    {
        private bool _hover;
        private bool _selected;

        public ButtonKind Kind { get; set; } = ButtonKind.Primary;
        public int Radius { get; set; } = 9;
        public string IconGlyph { get; set; } = string.Empty; // ký tự trong font Segoe MDL2 Assets

        public bool Selected
        {
            get => _selected;
            set { _selected = value; Invalidate(); }
        }

        public RoundedButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            Font = UiTheme.Font(10F, FontStyle.Bold);
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; base.OnMouseEnter(e); Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; base.OnMouseLeave(e); Invalidate(); }
        protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var (fill, text, border) = Kind switch
            {
                ButtonKind.Soft => (_hover ? UiTheme.SoftHover : UiTheme.Soft, UiTheme.PrimaryDark, Color.Empty),
                ButtonKind.Danger => (_hover ? UiTheme.DangerTint : Color.White, UiTheme.Danger, UiTheme.Danger),
                ButtonKind.Nav => Selected
                    ? (UiTheme.Honey, UiTheme.HoneyText, Color.Empty)
                    : (_hover ? UiTheme.SideHover : UiTheme.Primary, Color.White, Color.Empty),
                ButtonKind.SideOutline => (_hover ? UiTheme.SideHover : UiTheme.Primary, Color.White, UiTheme.SideMuted),
                _ => (_hover ? UiTheme.PrimaryHover : UiTheme.Primary, Color.White, Color.Empty)
            };
            if (!Enabled) (fill, text, border) = (UiTheme.Disabled, UiTheme.DisabledText, Color.Empty);

            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? UiTheme.Page);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = UiTheme.RoundedPath(bounds, Radius))
            using (var brush = new SolidBrush(fill))
            {
                g.FillPath(brush, path);
                if (border != Color.Empty)
                {
                    using var pen = new Pen(border);
                    g.DrawPath(pen, path);
                }
            }

            const TextFormatFlags middle = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
            if (Kind == ButtonKind.Nav)
            {
                using var iconFont = new Font("Segoe MDL2 Assets", 11F);
                TextRenderer.DrawText(g, IconGlyph, iconFont, new Rectangle(LogicalToDeviceUnits(12), 0, LogicalToDeviceUnits(24), Height), text, middle);
                TextRenderer.DrawText(g, Text, Font, new Rectangle(LogicalToDeviceUnits(44), 0, Width - LogicalToDeviceUnits(50), Height), text, middle);
            }
            else
            {
                TextRenderer.DrawText(g, Text, Font, ClientRectangle, text, middle | TextFormatFlags.HorizontalCenter);
            }

            if (Focused && ShowFocusCues)
            {
                using var focus = UiTheme.RoundedPath(Rectangle.Inflate(bounds, -3, -3), Math.Max(2, Radius - 3));
                using var pen = new Pen(text) { DashStyle = DashStyle.Dot };
                g.DrawPath(pen, focus);
            }
        }
    }
}
