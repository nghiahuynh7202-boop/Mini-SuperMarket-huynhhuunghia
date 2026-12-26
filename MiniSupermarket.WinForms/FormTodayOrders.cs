using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    // Trang thu ngân: các đơn hàng đã bán trong ngày hôm nay và chi tiết từng đơn
    public partial class FormTodayOrders : Form
    {
        private readonly DataGridView dgvOrders = new();
        private readonly DataGridView dgvItems = new();
        private readonly Label lblSummary = new() { AutoSize = true };
        private readonly Label lblUpdated = new() { AutoSize = true };
        private readonly Label lblItemsTitle = new();
        private readonly Label lblOrderInfo = new();
        private readonly Label lblOrderTotal = new();

        public FormTodayOrders()
        {
            InitializeComponent();
            BuildUI();
            UiTheme.ScaleForDpi(this);
            Load += async (s, e) => await LoadOrdersAsync();
        }

        // =====================================================
        // 1. DỰNG GIAO DIỆN BẰNG CODE
        // =====================================================
        private void BuildUI()
        {
            BackColor = UiTheme.Page;
            Padding = new Padding(12);
            Font = UiTheme.Font(10F);

            // ---- Thanh trên: nút tải lại ----
            var btnReload = new RoundedButton { Text = "Tải lại", Size = new Size(90, 34), Kind = ButtonKind.Soft, Margin = new Padding(0, 0, 12, 0) };
            btnReload.Click += async (s, e) => await LoadOrdersAsync();
            lblUpdated.ForeColor = UiTheme.Muted;
            lblUpdated.Margin = new Padding(0, 9, 0, 0);

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, WrapContents = false };
            bar.Controls.AddRange(new Control[] { btnReload, lblUpdated });

            // ---- Dòng tổng kết trong ngày ----
            lblSummary.Font = UiTheme.Font(16F, FontStyle.Bold);
            lblSummary.ForeColor = UiTheme.PrimaryDark;
            lblSummary.Location = new Point(2, 2);
            var summaryRow = new Panel { Dock = DockStyle.Top, Height = 42 };
            summaryRow.Controls.Add(lblSummary);

            // ---- Hai bảng: danh sách đơn | chi tiết đơn ----
            var tables = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            tables.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            tables.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            tables.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Bảng đơn hàng
            PrepareGrid(dgvOrders);
            AddColumn(dgvOrders, "Time", "Giờ", 45);
            AddColumn(dgvOrders, "OrderCode", "Mã đơn", 125);
            AddColumn(dgvOrders, "CustomerName", "Khách hàng", 110);
            AddColumn(dgvOrders, "TotalItems", "Số món", 55, true);
            AddColumn(dgvOrders, "FinalAmount", "Thành tiền (đ)", 90, true);
            dgvOrders.SelectionChanged += (s, e) => ShowSelectedOrder();

            var ordersCard = new RoundedPanel { Dock = DockStyle.Fill, Padding = new Padding(8), Margin = new Padding(0, 0, 8, 0) };
            ordersCard.Controls.Add(dgvOrders);
            ordersCard.Controls.Add(new Label
            {
                Text = "Đơn hàng đã bán hôm nay",
                Dock = DockStyle.Top,
                Height = 32,
                Font = UiTheme.Font(10.5F, FontStyle.Bold),
                ForeColor = UiTheme.Ink
            });
            tables.Controls.Add(ordersCard, 0, 0);

            // Bảng chi tiết đơn đang chọn
            PrepareGrid(dgvItems);
            AddColumn(dgvItems, "ProductName", "Sản phẩm", 190);
            AddColumn(dgvItems, "Quantity", "SL", 40, true);
            AddColumn(dgvItems, "UnitPrice", "Đơn giá", 75, true);
            AddColumn(dgvItems, "LineTotal", "Thành tiền", 85, true);

            lblItemsTitle.Dock = DockStyle.Top;
            lblItemsTitle.Height = 32;
            lblItemsTitle.Font = UiTheme.Font(10.5F, FontStyle.Bold);
            lblItemsTitle.ForeColor = UiTheme.Ink;

            lblOrderInfo.Dock = DockStyle.Top;
            lblOrderInfo.Height = 28;
            lblOrderInfo.ForeColor = UiTheme.Muted;

            lblOrderTotal.Dock = DockStyle.Bottom;
            lblOrderTotal.Height = 40;
            lblOrderTotal.TextAlign = ContentAlignment.MiddleRight;
            lblOrderTotal.Font = UiTheme.Font(12F, FontStyle.Bold);
            lblOrderTotal.ForeColor = UiTheme.PrimaryDark;

            var itemsCard = new RoundedPanel { Dock = DockStyle.Fill, Padding = new Padding(8), Margin = new Padding(0) };
            // Control Fill thêm trước, Bottom/Top thêm sau (control thêm sau cùng nằm sát mép trên nhất)
            itemsCard.Controls.Add(dgvItems);
            itemsCard.Controls.Add(lblOrderTotal);
            itemsCard.Controls.Add(lblOrderInfo);
            itemsCard.Controls.Add(lblItemsTitle);
            tables.Controls.Add(itemsCard, 1, 0);

            Controls.Add(tables);
            Controls.Add(summaryRow);
            Controls.Add(bar);
        }

        private static void PrepareGrid(DataGridView grid)
        {
            UiTheme.StyleGrid(grid);
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.MultiSelect = false;
            grid.AutoGenerateColumns = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private static void AddColumn(DataGridView grid, string property, string header, float weight, bool number = false)
        {
            var column = new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = header, FillWeight = weight };
            if (number)
            {
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                column.DefaultCellStyle.Format = "N0";
                column.DefaultCellStyle.FormatProvider = UiTheme.Vietnamese;
            }
            grid.Columns.Add(column);
        }

        // =====================================================
        // 2. NẠP DỮ LIỆU: GET orders/today (thu ngân chỉ nhận về đơn do chính mình lập)
        // =====================================================
        private async Task LoadOrdersAsync()
        {
            try
            {
                var orders = await ApiClientService.Client.GetFromJsonAsync<List<OrderRow>>("orders/today")
                             ?? new List<OrderRow>();

                dgvOrders.DataSource = orders;

                lblSummary.Text = orders.Count == 0
                    ? $"Hôm nay ({DateTime.Today:dd/MM/yyyy}) bạn chưa bán đơn nào."
                    : $"Hôm nay {DateTime.Today:dd/MM/yyyy}: {UiTheme.Money(orders.Sum(o => o.FinalAmount))} đ  ({orders.Count} đơn, {orders.Sum(o => o.TotalItems)} món)";
                lblUpdated.Text = $"Cập nhật lúc {DateTime.Now:HH:mm:ss}";

                ShowSelectedOrder();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được đơn hàng trong ngày: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Hiện chi tiết đơn đang chọn (dữ liệu đã có sẵn trong danh sách nên không cần gọi API thêm)
        private void ShowSelectedOrder()
        {
            if (dgvOrders.CurrentRow?.DataBoundItem is not OrderRow order)
            {
                lblItemsTitle.Text = "Chi tiết đơn hàng";
                lblOrderInfo.Text = string.Empty;
                lblOrderTotal.Text = string.Empty;
                dgvItems.DataSource = null;
                return;
            }

            lblItemsTitle.Text = $"Chi tiết đơn {order.OrderCode}";
            lblOrderInfo.Text = $"Khách: {order.CustomerName}   |   Lúc {order.CreatedDate:HH:mm:ss}   |   +{order.RewardPoints} điểm";
            lblOrderTotal.Text = $"Tổng đơn: {UiTheme.Money(order.FinalAmount)} đ";
            dgvItems.DataSource = order.Items;
        }

        // Dữ liệu JSON trả về từ GET /api/orders/today
        private record OrderRow(int OrderId, string OrderCode, DateTime CreatedDate, string CustomerName,
            string CashierUsername, int TotalItems, decimal FinalAmount, int RewardPoints, List<OrderItemRow> Items)
        {
            public string Time => CreatedDate.ToString("HH:mm");
        }

        private record OrderItemRow(int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);
    }
}