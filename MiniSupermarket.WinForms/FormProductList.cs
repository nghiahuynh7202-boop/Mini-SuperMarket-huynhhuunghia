using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    // Trang thu ngân: tra cứu danh sách sản phẩm, giá và tồn kho (chỉ xem, không thêm/sửa/xóa)
    public partial class FormProductList : Form
    {
        // Tồn kho từ mức này trở xuống được tô màu cảnh báo "Sắp hết"
        private const int LowStockLimit = 10;

        private List<ProductDto> _all = new();
        private Dictionary<int, string> _categoryNames = new();

        private readonly TextBox txtSearch = new() { PlaceholderText = "Tìm theo tên hoặc mã vạch..." };
        private readonly ComboBox cboCategory = new() { Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly DataGridView dgvProducts = new();
        private readonly Label lblSummary = new() { AutoSize = true };

        public FormProductList()
        {
            InitializeComponent();
            BuildUI();
            UiTheme.ScaleForDpi(this);
            Load += async (s, e) => await LoadDataAsync();
        }

        // =====================================================
        // 1. DỰNG GIAO DIỆN BẰNG CODE
        // =====================================================
        private void BuildUI()
        {
            BackColor = UiTheme.Page;
            Padding = new Padding(12);
            Font = UiTheme.Font(10F);

            // ---- Thanh tìm kiếm ----
            var searchBox = UiTheme.Box(txtSearch);
            searchBox.Width = 300;
            searchBox.Margin = new Padding(0, 0, 8, 0);
            cboCategory.Margin = new Padding(0, 6, 8, 0);

            var btnSearch = new RoundedButton { Text = "Tìm", Size = new Size(90, 36), Margin = new Padding(0, 0, 8, 0) };
            var btnReload = new RoundedButton { Text = "Tải lại", Size = new Size(90, 36), Kind = ButtonKind.Soft, Margin = new Padding(0) };
            btnSearch.Click += (s, e) => ApplyFilter();
            btnReload.Click += async (s, e) =>
            {
                txtSearch.Clear();
                await LoadDataAsync();
            };
            txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    ApplyFilter();
                }
            };
            cboCategory.SelectedIndexChanged += (s, e) => ApplyFilter();

            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50, WrapContents = false };
            toolbar.Controls.AddRange(new Control[] { searchBox, cboCategory, btnSearch, btnReload });

            // ---- Dòng tóm tắt ----
            lblSummary.Font = UiTheme.Font(11F, FontStyle.Bold);
            lblSummary.ForeColor = UiTheme.PrimaryDark;
            lblSummary.Location = new Point(2, 4);
            var summaryRow = new Panel { Dock = DockStyle.Top, Height = 34 };
            summaryRow.Controls.Add(lblSummary);

            // ---- Bảng sản phẩm ----
            UiTheme.StyleGrid(dgvProducts);
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.MultiSelect = false;
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            AddColumn("Barcode", "Mã vạch", 100);
            AddColumn("ProductName", "Tên sản phẩm", 230);
            AddColumn("CategoryId", "Nhóm hàng", 110);
            AddColumn("Price", "Đơn giá", 80, DataGridViewContentAlignment.MiddleRight);
            AddColumn("StockQuantity", "Tồn kho", 60, DataGridViewContentAlignment.MiddleRight);
            AddColumn("Status", "Tình trạng", 80, DataGridViewContentAlignment.MiddleCenter, "StockQuantity");
            dgvProducts.CellFormatting += dgvProducts_CellFormatting;

            var gridCard = new RoundedPanel { Dock = DockStyle.Fill, Padding = new Padding(6) };
            gridCard.Controls.Add(dgvProducts);

            // Control Fill thêm trước, control Top thêm sau
            Controls.Add(gridCard);
            Controls.Add(summaryRow);
            Controls.Add(toolbar);
        }

        private void AddColumn(string name, string header, float weight,
            DataGridViewContentAlignment alignment = DataGridViewContentAlignment.MiddleLeft,
            string? dataProperty = null)
        {
            var column = new DataGridViewTextBoxColumn
            {
                Name = name,
                DataPropertyName = dataProperty ?? name,
                HeaderText = header,
                FillWeight = weight
            };
            column.DefaultCellStyle.Alignment = alignment;
            dgvProducts.Columns.Add(column);
        }

        // Hiện giá có dấu phân cách, tên nhóm hàng thay cho mã số và màu cảnh báo tồn kho
        private void dgvProducts_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.CellStyle == null) return;

            switch (dgvProducts.Columns[e.ColumnIndex].Name)
            {
                case "Price" when e.Value is decimal price:
                    e.Value = UiTheme.Money(price) + " đ";
                    e.FormattingApplied = true;
                    break;

                case "CategoryId" when e.Value is int id:
                    e.Value = _categoryNames.TryGetValue(id, out var name) ? name : id.ToString();
                    e.FormattingApplied = true;
                    break;

                case "StockQuantity" when e.Value is int stock:
                    if (stock <= LowStockLimit) e.CellStyle.ForeColor = UiTheme.Danger;
                    break;

                case "Status" when e.Value is int stock:
                    e.Value = stock <= 0 ? "Hết hàng" : stock <= LowStockLimit ? "Sắp hết" : "Còn hàng";
                    e.CellStyle.ForeColor = stock <= 0 ? UiTheme.Danger
                        : stock <= LowStockLimit ? Color.FromArgb(160, 100, 0)
                        : Color.FromArgb(22, 120, 60);
                    e.FormattingApplied = true;
                    break;
            }
        }

        // =====================================================
        // 2. NẠP DỮ LIỆU TỪ API (GET categories, GET products: mọi vai trò đều xem được)
        // =====================================================
        private async Task LoadDataAsync()
        {
            try
            {
                var categories = await ApiClientService.Client
                    .GetFromJsonAsync<List<CategoryDto>>("categories") ?? new List<CategoryDto>();
                _categoryNames = categories.ToDictionary(c => c.CategoryId, c => c.CategoryName);

                var filterList = new List<CategoryDto>
                {
                    new CategoryDto { CategoryId = 0, CategoryName = "-- Tất cả nhóm hàng --" }
                };
                filterList.AddRange(categories);

                // Đặt DisplayMember/ValueMember trước DataSource để SelectedValue trả về đúng kiểu int
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryId";
                cboCategory.DataSource = filterList;

                _all = await ApiClientService.Client
                    .GetFromJsonAsync<List<ProductDto>>("products") ?? new List<ProductDto>();
                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách sản phẩm: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Lọc theo tên/mã vạch và nhóm hàng (lọc ngay trên dữ liệu đã tải)
        private void ApplyFilter()
        {
            IEnumerable<ProductDto> query = _all;

            string keyword = txtSearch.Text.Trim();
            if (keyword.Length > 0)
                query = query.Where(p => p.Barcode.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                    || p.ProductName.Contains(keyword, StringComparison.CurrentCultureIgnoreCase));

            if (cboCategory.SelectedValue is int categoryId && categoryId > 0)
                query = query.Where(p => p.CategoryId == categoryId);

            var list = query.OrderBy(p => p.ProductName).ToList();
            dgvProducts.DataSource = list;

            int low = list.Count(p => p.StockQuantity <= LowStockLimit);
            lblSummary.Text = low > 0
                ? $"{list.Count} sản phẩm   •   {low} sản phẩm sắp hết hoặc hết hàng"
                : $"{list.Count} sản phẩm";
        }
    }
}