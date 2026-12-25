using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    // Báo cáo doanh thu: đơn hàng từng ngày (API orders) và tổng hợp (3 API stored procedure của buổi 5)
    public partial class FormQuickReport : Form
    {
        private readonly DateTimePicker dtpFrom = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 130 };
        private readonly DateTimePicker dtpTo = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 130 };
        private readonly Label lblTotal = new() { AutoSize = true };
        private readonly DataGridView dgvCashiers = new();
        private readonly DataGridView dgvTop = new();

        // Màn hình "Đơn hàng theo ngày"
        private readonly DateTimePicker dtpDay = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 130 };
        private readonly Label lblDayTotal = new() { AutoSize = true };
        private readonly Label lblItemsTitle = new();
        private readonly DataGridView dgvOrders = new();
        private readonly DataGridView dgvItems = new();

        public FormQuickReport()
        {
            InitializeComponent();
            BuildUI();
            UiTheme.ScaleForDpi(this);
            Load += async (s, e) =>
            {
                await LoadDayAsync();
                await LoadRevenueAsync(null);
                await LoadTopAsync();
            };
        }

        private void BuildUI()
        {
            BackColor = UiTheme.Page;
            Padding = new Padding(12);
            Font = UiTheme.Font(10F);
            dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);

            var btnRange = new RoundedButton { Text = "Xem theo ngày", Width = 130, Height = 34 };
            var btnAll = new RoundedButton { Text = "Tất cả", Width = 90, Height = 34, Kind = ButtonKind.Soft };
            btnRange.Click += async (s, e) =>
            {
                if (dtpFrom.Value.Date > dtpTo.Value.Date)
                {
                    MessageBox.Show("Ngày bắt đầu phải trước ngày kết thúc.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                await LoadRevenueAsync($"fromDate={dtpFrom.Value:yyyy-MM-dd}&toDate={dtpTo.Value:yyyy-MM-dd}");
            };
            btnAll.Click += async (s, e) =>
            {
                await LoadRevenueAsync(null);
                await LoadTopAsync();
            };

            var top = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, WrapContents = false };
            top.Controls.AddRange(new Control[] { Caption("Từ"), dtpFrom, Caption("đến"), dtpTo, btnRange, btnAll });
            dtpFrom.Margin = dtpTo.Margin = new Padding(0, 5, 10, 0);
            btnRange.Margin = btnAll.Margin = new Padding(0, 0, 8, 0);

            lblTotal.Font = UiTheme.Font(18F, FontStyle.Bold);
            lblTotal.ForeColor = UiTheme.PrimaryDark;
            var totalRow = new Panel { Dock = DockStyle.Top, Height = 46 };
            totalRow.Controls.Add(lblTotal);

            var tables = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            tables.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tables.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tables.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tables.Controls.Add(Card("Doanh thu theo thu ngân", dgvCashiers), 0, 0);
            tables.Controls.Add(Card("5 sản phẩm bán chạy (mọi thời gian)", dgvTop), 1, 0);

            var summaryView = new Panel { Dock = DockStyle.Fill, Visible = false };
            summaryView.Controls.Add(tables);
            summaryView.Controls.Add(totalRow);
            summaryView.Controls.Add(top);
            var dayView = BuildDayView();

            var btnDay = new RoundedButton { Text = "Đơn hàng theo ngày", Width = 170, Height = 34 };
            var btnSummary = new RoundedButton { Text = "Tổng hợp doanh thu", Width = 170, Height = 34, Kind = ButtonKind.Soft };
            void ShowView(bool day)
            {
                dayView.Visible = day;
                summaryView.Visible = !day;
                btnDay.Kind = day ? ButtonKind.Primary : ButtonKind.Soft;
                btnSummary.Kind = day ? ButtonKind.Soft : ButtonKind.Primary;
                btnDay.Invalidate();
                btnSummary.Invalidate();
            }
            btnDay.Click += (s, e) => ShowView(true);
            btnSummary.Click += (s, e) => ShowView(false);
            var switcher = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, WrapContents = false };
            switcher.Controls.AddRange(new Control[] { btnDay, btnSummary });

            Controls.Add(dayView);
            Controls.Add(summaryView);
            Controls.Add(switcher);

            AddColumn(dgvCashiers, "CashierUsername", "Thu ngân", 120);
            AddColumn(dgvCashiers, "TotalOrders", "Số đơn", 60, true);
            AddColumn(dgvCashiers, "TotalRevenue", "Doanh thu", 100, true);
            AddColumn(dgvTop, "ProductName", "Sản phẩm", 220);
            AddColumn(dgvTop, "TotalQuantitySold", "Đã bán", 60, true);
            AddColumn(dgvTop, "TotalRevenue", "Doanh thu", 100, true);
        }

        private Panel BuildDayView()
        {
            var btnToday = new RoundedButton { Text = "Hôm nay", Width = 100, Height = 34, Kind = ButtonKind.Soft };
            var btnReload = new RoundedButton { Text = "Tải lại", Width = 90, Height = 34, Kind = ButtonKind.Soft };
            dtpDay.ValueChanged += async (s, e) => await LoadDayAsync();
            btnToday.Click += (s, e) => dtpDay.Value = DateTime.Today;
            btnReload.Click += async (s, e) => await LoadDayAsync();

            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, WrapContents = false };
            bar.Controls.AddRange(new Control[] { Caption("Ngày"), dtpDay, btnToday, btnReload });
            dtpDay.Margin = new Padding(0, 5, 10, 0);
            btnToday.Margin = btnReload.Margin = new Padding(0, 0, 8, 0);

            lblDayTotal.Font = UiTheme.Font(16F, FontStyle.Bold);
            lblDayTotal.ForeColor = UiTheme.PrimaryDark;
            var totalRow = new Panel { Dock = DockStyle.Top, Height = 42 };
            totalRow.Controls.Add(lblDayTotal);

            var tables = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            tables.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            tables.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tables.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tables.Controls.Add(Card("Đơn hàng trong ngày", dgvOrders), 0, 0);
            var itemsCard = Card("", dgvItems);
            lblItemsTitle.Dock = DockStyle.Top;
            lblItemsTitle.Height = 32;
            lblItemsTitle.Font = UiTheme.Font(10.5F, FontStyle.Bold);
            lblItemsTitle.ForeColor = UiTheme.Ink;
            itemsCard.Controls.RemoveAt(1); // thay tiêu đề cố định bằng nhãn đổi theo đơn đang chọn
            itemsCard.Controls.Add(lblItemsTitle);
            tables.Controls.Add(itemsCard, 1, 0);

            AddColumn(dgvOrders, "Time", "Giờ", 45);
            AddColumn(dgvOrders, "OrderCode", "Mã đơn", 120);
            AddColumn(dgvOrders, "CustomerName", "Khách hàng", 105);
            AddColumn(dgvOrders, "CashierUsername", "Thu ngân", 75);
            AddColumn(dgvOrders, "TotalItems", "Số món", 50, true);
            AddColumn(dgvOrders, "FinalAmount", "Thành tiền", 80, true);
            AddColumn(dgvItems, "ProductName", "Sản phẩm", 190);
            AddColumn(dgvItems, "Quantity", "SL", 35, true);
            AddColumn(dgvItems, "LineTotal", "Thành tiền", 80, true);
            dgvOrders.SelectionChanged += async (s, e) => await LoadItemsAsync();

            var view = new Panel { Dock = DockStyle.Fill };
            view.Controls.Add(tables);
            view.Controls.Add(totalRow);
            view.Controls.Add(bar);
            return view;
        }

        private async Task LoadDayAsync()
        {
            var day = dtpDay.Value.Date;
            try
            {
                var all = await ApiClientService.Client.GetFromJsonAsync<List<OrderRow>>("orders") ?? new();
                if (day != dtpDay.Value.Date) return; // người dùng đã chọn ngày khác

                var orders = all.Where(o => o.CreatedDate.Date == day).ToList();
                lblDayTotal.Text = orders.Count == 0
                    ? $"Ngày {day:dd/MM/yyyy} chưa có đơn hàng nào."
                    : $"Doanh thu ngày {day:dd/MM/yyyy}: {UiTheme.Money(orders.Sum(o => o.FinalAmount))} đ  ({orders.Count} đơn, {orders.Sum(o => o.TotalItems)} món)";
                dgvOrders.DataSource = orders;
                await LoadItemsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách đơn hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadItemsAsync()
        {
            if (dgvOrders.CurrentRow?.DataBoundItem is not OrderRow order)
            {
                lblItemsTitle.Text = "Chi tiết đơn";
                dgvItems.DataSource = null;
                return;
            }

            try
            {
                var detail = await ApiClientService.Client.GetFromJsonAsync<OrderDetailView>($"orders/{order.OrderId}");
                // Bỏ kết quả cũ nếu trong lúc chờ đã chọn đơn khác
                if ((dgvOrders.CurrentRow?.DataBoundItem as OrderRow)?.OrderId != order.OrderId) return;
                lblItemsTitle.Text = $"Chi tiết đơn {order.OrderCode}";
                dgvItems.DataSource = detail?.Items;
            }
            catch (Exception ex)
            {
                lblItemsTitle.Text = "Không tải được chi tiết: " + ex.Message;
                dgvItems.DataSource = null;
            }
        }

        private static Label Caption(string text) => new() { Text = text, AutoSize = true, Margin = new Padding(0, 9, 8, 0), ForeColor = UiTheme.Muted };

        private static RoundedPanel Card(string title, DataGridView grid)
        {
            UiTheme.StyleGrid(grid);
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AutoGenerateColumns = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            var card = new RoundedPanel { Dock = DockStyle.Fill, Padding = new Padding(8), Margin = new Padding(0, 0, 8, 0) };
            card.Controls.Add(grid);
            card.Controls.Add(new Label { Text = title, Dock = DockStyle.Top, Height = 32, Font = UiTheme.Font(10.5F, FontStyle.Bold), ForeColor = UiTheme.Ink });
            return card;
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

        // query = null: toàn bộ thời gian; ngược lại là khoảng ngày
        private async Task LoadRevenueAsync(string? query)
        {
            try
            {
                string url = query == null ? "reports/revenue-by-cashier" : "reports/revenue-by-date-range?" + query;
                var report = await ApiClientService.Client.GetFromJsonAsync<RevenueReport>(url);
                if (report == null) return;
                dgvCashiers.DataSource = report.Data;
                string period = query == null ? "toàn bộ thời gian" : $"từ {dtpFrom.Value:dd/MM} đến {dtpTo.Value:dd/MM}";
                lblTotal.Text = $"{UiTheme.Money(report.GrandTotalRevenue)} đ  ({period})";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được báo cáo doanh thu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadTopAsync()
        {
            try
            {
                var report = await ApiClientService.Client.GetFromJsonAsync<TopReport>("reports/top-selling-products");
                dgvTop.DataSource = report?.Data;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách bán chạy: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private record RevenueReport(decimal GrandTotalRevenue, List<CashierRow> Data);
        private record CashierRow(string CashierUsername, int TotalOrders, decimal TotalRevenue);
        private record TopReport(List<TopRow> Data);
        private record TopRow(string ProductName, int TotalQuantitySold, decimal TotalRevenue);
        private record OrderRow(int OrderId, string OrderCode, DateTime CreatedDate, string CustomerName,
            string CashierUsername, int TotalItems, decimal FinalAmount)
        {
            public string Time => CreatedDate.ToString("HH:mm");
        }
        private record OrderDetailView(List<OrderItemRow> Items);
        private record OrderItemRow(string ProductName, int Quantity, decimal LineTotal);
    }
}
