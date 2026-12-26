using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormMainShell : Form
    {
        // Form con đang được hiển thị trong panelMainContent
        private Form? _activeForm = null;

        // Trang bán hàng được giữ lại khi chuyển trang để không mất giỏ hàng đang bán dở
        private FormPOS? _posForm;

        private readonly Panel panelMainContent = new() { Dock = DockStyle.Fill, BackColor = UiTheme.Page };
        private readonly FlowLayoutPanel panelNav = new()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = UiTheme.Primary
        };
        private readonly Label lblTitle = new()
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(16, 0, 0, 0)
        };
        private readonly Label lblUserName = new() { Dock = DockStyle.Top, Height = 22, ForeColor = Color.White };
        private readonly Label lblUserRole = new() { Dock = DockStyle.Top, Height = 26, ForeColor = UiTheme.SideMuted };

        private readonly Label lblGroupSales = MakeGroupLabel("Bán hàng");
        private readonly Label lblGroupStock = MakeGroupLabel("Kho hàng");
        private readonly Label lblGroupAdmin = MakeGroupLabel("Quản trị");

        private readonly RoundedButton btnPOS = MakeNavButton("Quầy thu ngân", "\uE7BF");
        private readonly RoundedButton btnCustomer = MakeNavButton("Khách hàng", "\uE77B");
        private readonly RoundedButton btnProductView = MakeNavButton("Danh sách sản phẩm", "\uE71D");
        private readonly RoundedButton btnTodayOrders = MakeNavButton("Đơn bán hôm nay", "\uE81C");
        private readonly RoundedButton btnCategory = MakeNavButton("Danh mục", "\uE8B7");
        private readonly RoundedButton btnProduct = MakeNavButton("Sản phẩm", "\uE7B8");
        private readonly RoundedButton btnReports = MakeNavButton("Báo cáo doanh thu", "\uE9D2");
        private readonly RoundedButton btnUserManage = MakeNavButton("Tài khoản", "\uE72E");

        public FormMainShell()
        {
            InitializeComponent();
            BuildUI();
            UiTheme.ScaleForDpi(this);
            Load += (s, e) => FitToScreen();
            FormClosed += (s, e) => _posForm?.Dispose(); // kể cả khi đang bị gỡ khỏi khung
        }

        // Màn hình nhỏ hoặc phóng to 125%: không để cửa sổ tràn ra ngoài
        private void FitToScreen()
        {
            var area = Screen.FromControl(this).WorkingArea;
            MinimumSize = new Size(Math.Min(LogicalToDeviceUnits(1000), area.Width), Math.Min(LogicalToDeviceUnits(600), area.Height));
            if (Width > area.Width || Height > area.Height) WindowState = FormWindowState.Maximized;
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F9 && _activeForm is FormPOS pos)
            {
                pos.Checkout();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private static Label MakeGroupLabel(string text) => new()
        {
            Text = text,
            Width = 220,
            Height = 30,
            Padding = new Padding(14, 0, 0, 4),
            TextAlign = ContentAlignment.BottomLeft,
            ForeColor = UiTheme.SideMuted,
            Font = UiTheme.Font(9F, FontStyle.Bold),
            Margin = new Padding(0, 6, 0, 2)
        };

        private static RoundedButton MakeNavButton(string text, string glyph) => new()
        {
            Text = text,
            IconGlyph = glyph,
            Kind = ButtonKind.Nav,
            Width = 200,
            Height = 40,
            Margin = new Padding(10, 2, 10, 2)
        };

        private void BuildUI()
        {
            // ---- Sidebar ----
            var sidebar = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = UiTheme.Primary };

            var logo = new Label
            {
                Text = "MiniMart POS",
                Dock = DockStyle.Top,
                Height = 60,
                ForeColor = Color.White,
                Font = UiTheme.Font(14F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0)
            };

            btnPOS.Click += btnPOS_Click;
            btnCustomer.Click += btnCustomer_Click;
            btnProductView.Click += btnProductView_Click;
            btnTodayOrders.Click += btnTodayOrders_Click;
            btnCategory.Click += btnCategory_Click;
            btnProduct.Click += btnProduct_Click;
            btnReports.Click += btnReports_Click;
            btnUserManage.Click += btnUserManage_Click;
            panelNav.Controls.AddRange(new Control[]
            {
                lblGroupSales, btnPOS, btnProductView, btnTodayOrders, btnCustomer,
                lblGroupStock, btnCategory, btnProduct,
                lblGroupAdmin, btnReports, btnUserManage
            });

            var footer = new Panel { Dock = DockStyle.Bottom, Height = 108, Padding = new Padding(14, 10, 14, 12) };
            var btnLogout = new RoundedButton { Text = "Đăng xuất", Kind = ButtonKind.SideOutline, Dock = DockStyle.Bottom, Height = 34 };
            btnLogout.Click += btnLogout_Click;
            lblUserName.Font = UiTheme.Font(10F, FontStyle.Bold);
            footer.Controls.Add(btnLogout);
            footer.Controls.Add(lblUserRole);
            footer.Controls.Add(lblUserName);

            sidebar.Controls.Add(panelNav);
            sidebar.Controls.Add(footer);
            sidebar.Controls.Add(logo);

            // ---- Thanh tiêu đề ----
            var header = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.White };
            lblTitle.Font = UiTheme.Font(14F, FontStyle.Bold);
            lblTitle.ForeColor = UiTheme.Ink;
            var lblDate = new Label
            {
                Dock = DockStyle.Right,
                Width = 260,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 16, 0),
                ForeColor = UiTheme.Muted,
                Text = DateTime.Now.ToString("dddd, dd/MM/yyyy", UiTheme.Vietnamese)
            };
            header.Controls.Add(lblTitle);
            header.Controls.Add(lblDate);

            // Control Fill thêm trước, control Top/Left thêm sau
            Controls.Add(panelMainContent);
            Controls.Add(header);
            Controls.Add(sidebar);
        }

        // ================= LOAD =================
        private void FormMainShell_Load(object? sender, EventArgs e)
        {
            lblUserName.Text = SessionManager.CurrentUsername;
            lblUserRole.Text = (SessionManager.CurrentRole ?? string.Empty).ToUpper() switch
            {
                "ADMIN" => "Quản trị viên",
                "CASHIER" => "Thu ngân",
                "WAREHOUSE" => "Thủ kho",
                var other => other
            };

            ApplyRolePermissions(SessionManager.CurrentRole);
            OpenDefaultScreenByRole(SessionManager.CurrentRole);
        }

        // ================= NHÚNG FORM CON =================
        private void OpenChildForm(Form childForm, string screenTitle, RoundedButton senderButton)
        {
            // Trang bán hàng chỉ bị gỡ ra, các trang khác đóng để lần sau tải lại dữ liệu mới
            if (_activeForm != _posForm) _activeForm?.Close();

            HighlightActiveButton(senderButton);

            _activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panelMainContent.Controls.Clear();
            panelMainContent.Controls.Add(childForm);
            panelMainContent.Tag = childForm;

            lblTitle.Text = screenTitle;
            childForm.BringToFront();
            childForm.Show();
        }

        private FormPOS PosForm() => _posForm ??= new FormPOS();

        private void HighlightActiveButton(RoundedButton activeButton)
        {
            foreach (var button in panelNav.Controls.OfType<RoundedButton>())
                button.Selected = button == activeButton;
        }

        // ================= PHÂN QUYỀN LỚP 1: ẨN/HIỆN NÚT =================
        private void ApplyRolePermissions(string? role)
        {
            switch ((role ?? string.Empty).ToUpper())
            {
                case "ADMIN":
                    btnPOS.Visible = true;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    btnCustomer.Visible = true;
                    btnReports.Visible = true;
                    btnUserManage.Visible = true;
                    btnProductView.Visible = false; // Admin đã có trang Sản phẩm đầy đủ
                    btnTodayOrders.Visible = false; // Admin xem đơn trong Báo cáo doanh thu
                    break;

                case "CASHIER":
                    btnPOS.Visible = true;
                    btnCustomer.Visible = true;
                    btnProductView.Visible = true;
                    btnTodayOrders.Visible = true;
                    btnCategory.Visible = false;
                    btnProduct.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    break;

                case "WAREHOUSE":
                    btnPOS.Visible = false;
                    btnCustomer.Visible = false;
                    btnProductView.Visible = false;
                    btnTodayOrders.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    break;

                default:
                    MessageBox.Show("Tài khoản chưa được cấp quyền hạn hợp lệ!", "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.Close();
                    break;
            }

            // Ẩn tiêu đề nhóm menu khi vai trò không có mục nào trong nhóm
            string upper = (role ?? string.Empty).ToUpper();
            lblGroupSales.Visible = upper is "ADMIN" or "CASHIER";
            lblGroupStock.Visible = upper is "ADMIN" or "WAREHOUSE";
            lblGroupAdmin.Visible = upper is "ADMIN";
        }

        private void OpenDefaultScreenByRole(string? role)
        {
            switch ((role ?? string.Empty).ToUpper())
            {
                case "ADMIN":
                    OpenChildForm(new FormCategoryManagement(), "Danh mục nhóm hàng", btnCategory);
                    break;
                case "WAREHOUSE":
                    OpenChildForm(new FormProductManagement(), "Sản phẩm và kho hàng", btnProduct);
                    break;
                case "CASHIER":
                    OpenChildForm(PosForm(), "Quầy thu ngân", btnPOS);
                    break;
            }
        }

        // ================= PHÂN QUYỀN LỚP 2: CHẶN Ở CẤP ACTION =================
        private static bool HasRole(params string[] roles)
        {
            foreach (var r in roles)
                if (string.Equals(SessionManager.CurrentRole, r, StringComparison.OrdinalIgnoreCase))
                    return true;
            return false;
        }

        private static void Deny()
        {
            MessageBox.Show("Bạn không có quyền truy cập chức năng này!", "Từ chối",
                MessageBoxButtons.OK, MessageBoxIcon.Stop);
        }

        // ================= SỰ KIỆN CÁC NÚT SIDEBAR =================
        private void btnPOS_Click(object? sender, EventArgs e)
        {
            if (!HasRole("Admin", "Cashier")) { Deny(); return; }
            OpenChildForm(PosForm(), "Quầy thu ngân", btnPOS);
        }

        private void btnProductView_Click(object? sender, EventArgs e)
        {
            if (!HasRole("Cashier")) { Deny(); return; }
            OpenChildForm(new FormProductList(), "Danh sách sản phẩm", btnProductView);
        }

        private void btnTodayOrders_Click(object? sender, EventArgs e)
        {
            if (!HasRole("Cashier")) { Deny(); return; }
            OpenChildForm(new FormTodayOrders(), "Đơn bán trong ngày", btnTodayOrders);
        }

        private void btnCategory_Click(object? sender, EventArgs e)
        {
            if (!HasRole("Admin", "Warehouse")) { Deny(); return; }
            OpenChildForm(new FormCategoryManagement(), "Danh mục nhóm hàng", btnCategory);
        }

        private void btnProduct_Click(object? sender, EventArgs e)
        {
            if (!HasRole("Admin", "Warehouse")) { Deny(); return; }
            OpenChildForm(new FormProductManagement(), "Sản phẩm và kho hàng", btnProduct);
        }

        private void btnCustomer_Click(object? sender, EventArgs e)
        {
            if (!HasRole("Admin", "Cashier")) { Deny(); return; }
            OpenChildForm(new FormCustomerManagement(), "Khách hàng và tích điểm", btnCustomer);
        }

        private void btnReports_Click(object? sender, EventArgs e)
        {
            if (!HasRole("Admin"))
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormQuickReport(), "Báo cáo doanh thu", btnReports);
        }

        private void btnUserManage_Click(object? sender, EventArgs e)
        {
            if (!HasRole("Admin")) { Deny(); return; }
            OpenChildForm(new FormUserManagement(), "Tài khoản và phân quyền", btnUserManage);
        }

        // ================= ĐĂNG XUẤT =================
        private void btnLogout_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất phiên làm việc?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                SessionManager.JwtToken = string.Empty;
                SessionManager.CurrentUsername = string.Empty;
                SessionManager.CurrentRole = string.Empty;

                this.Hide();
                new FormLogin().ShowDialog();
                this.Close();
            }
        }
    }
}