using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormProductManagement : Form
    {
        private List<ProductDto> _allProducts = new();

        // ===== Thanh trên =====
        private TextBox txtSearchBarcode = null!;
        private ComboBox cboFilterCategory = null!;
        private Button btnSearch = null!;

        // ===== Lưới trung tâm =====
        private DataGridView dgvProducts = null!;

        // ===== Khu vực chi tiết bên phải =====
        private TextBox txtId = null!, txtBarcode = null!, txtProductName = null!;
        private NumericUpDown nudPrice = null!, nudStock = null!;
        private ComboBox cboCategory = null!;
        private Button btnLoad = null!, btnAdd = null!, btnUpdate = null!, btnDelete = null!;

        public FormProductManagement()
        {
            InitializeComponent();
            BuildUI();
            this.Load += FormProductManagement_Load;
        }

        // =====================================================
        // 1. DỰNG GIAO DIỆN BẰNG CODE (trái 68% - phải 32%)
        // =====================================================
        private void BuildUI()
        {
            this.BackColor = Color.FromArgb(244, 245, 247);

            // ---- Thanh trên: tìm kiếm & lọc ----
            var top = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 50,
                Padding = new Padding(10, 10, 0, 0)
            };
            txtSearchBarcode = new TextBox { Width = 220, PlaceholderText = "Tìm theo mã vạch..." };
            cboFilterCategory = new ComboBox { Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            btnSearch = MakeButton("🔍 Tìm", Color.FromArgb(41, 100, 180));
            btnSearch.Click += btnSearch_Click;
            top.Controls.AddRange(new Control[] { txtSearchBarcode, cboFilterCategory, btnSearch });

            // ---- Khung 2 cột: lưới (68%) | chi tiết (32%) ----
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(10)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            dgvProducts = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvProducts.CellClick += dgvProducts_CellClick;
            layout.Controls.Add(dgvProducts, 0, 0);

            // ---- Khu vực chi tiết bên phải ----
            var right = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                Padding = new Padding(15, 0, 0, 0),
                AutoScroll = true
            };

            txtId = new TextBox { ReadOnly = true };
            txtBarcode = new TextBox();
            txtProductName = new TextBox();
            nudPrice = new NumericUpDown { Maximum = 1_000_000_000, DecimalPlaces = 0, ThousandsSeparator = true };
            nudStock = new NumericUpDown { Maximum = 1_000_000 };
            cboCategory = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };

            AddField(right, "ID:", txtId);
            AddField(right, "Mã vạch:", txtBarcode);
            AddField(right, "Tên sản phẩm:", txtProductName);
            AddField(right, "Đơn giá:", nudPrice);
            AddField(right, "Tồn kho:", nudStock);
            AddField(right, "Nhóm hàng:", cboCategory);

            btnLoad = MakeButton("Tải lại", Color.Gray);
            btnAdd = MakeButton("Thêm", Color.FromArgb(22, 120, 60));
            btnUpdate = MakeButton("Cập nhật", Color.FromArgb(41, 100, 180));
            btnDelete = MakeButton("Xóa", Color.FromArgb(192, 57, 43));
            btnLoad.Click += btnLoad_Click;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;

            foreach (var b in new[] { btnLoad, btnAdd, btnUpdate, btnDelete })
            {
                b.Dock = DockStyle.Fill;
                b.Margin = new Padding(0, 4, 0, 4);
                right.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                right.Controls.Add(b);
            }

            layout.Controls.Add(right, 1, 0);

            // Control Fill thêm TRƯỚC, control Top thêm SAU
            this.Controls.Add(layout);
            this.Controls.Add(top);
        }

        private static Button MakeButton(string text, Color color)
        {
            var b = new Button
            {
                Text = text,
                Height = 36,
                Width = 90,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private static void AddField(TableLayoutPanel panel, string label, Control input)
        {
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.Controls.Add(new Label { Text = label, AutoSize = true, Margin = new Padding(0, 6, 0, 0) });
            input.Dock = DockStyle.Fill;
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.Controls.Add(input);
        }

        // =====================================================
        // 2. NẠP DỮ LIỆU
        // =====================================================
        private async void FormProductManagement_Load(object? sender, EventArgs e)
        {
            await LoadCategoriesToComboAsync();
            await LoadProductsAsync();
        }

        private async Task LoadCategoriesToComboAsync()
        {
            try
            {
                var categories = await ApiClientService.Client
                    .GetFromJsonAsync<List<CategoryDto>>("categories") ?? new List<CategoryDto>();

                // Combo lọc: thêm mục "Tất cả" ở đầu (dùng danh sách riêng)
                var filterList = new List<CategoryDto>
                {
                    new CategoryDto { CategoryId = 0, CategoryName = "-- Tất cả nhóm hàng --" }
                };
                filterList.AddRange(categories);
                cboFilterCategory.DataSource = filterList;
                cboFilterCategory.DisplayMember = "CategoryName";
                cboFilterCategory.ValueMember = "CategoryId";

                // Combo chọn nhóm hàng cho form chi tiết (danh sách riêng để 2 combo không đồng bộ nhau)
                cboCategory.DataSource = new List<CategoryDto>(categories);
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh mục: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                _allProducts = await ApiClientService.Client
                    .GetFromJsonAsync<List<ProductDto>>("products") ?? new List<ProductDto>();
                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp sản phẩm: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Lọc theo mã vạch và nhóm hàng (lọc ngay trên dữ liệu đã tải)
        private void ApplyFilter()
        {
            IEnumerable<ProductDto> query = _allProducts;

            string keyword = txtSearchBarcode.Text.Trim();
            if (keyword.Length > 0)
                query = query.Where(p => p.Barcode.Contains(keyword, StringComparison.OrdinalIgnoreCase));

            if (cboFilterCategory.SelectedValue is int categoryId && categoryId > 0)
                query = query.Where(p => p.CategoryId == categoryId);

            dgvProducts.DataSource = query.ToList();
            SetColumnHeaders();
        }

        private void SetColumnHeaders()
        {
            if (dgvProducts.Columns.Count == 0) return;
            SetHeader("ProductId", "Mã SP");
            SetHeader("Barcode", "Mã vạch");
            SetHeader("ProductName", "Tên sản phẩm");
            SetHeader("Price", "Đơn giá");
            SetHeader("StockQuantity", "Tồn kho");
            SetHeader("CategoryId", "Mã nhóm");
        }

        private void SetHeader(string column, string header)
        {
            if (dgvProducts.Columns.Contains(column))
                dgvProducts.Columns[column]!.HeaderText = header;
        }

        // =====================================================
        // 3. SỰ KIỆN
        // =====================================================
        private void btnSearch_Click(object? sender, EventArgs e) => ApplyFilter();

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtSearchBarcode.Clear();
            if (cboFilterCategory.Items.Count > 0) cboFilterCategory.SelectedIndex = 0;
            await LoadProductsAsync();
        }

        private void dgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvProducts.Rows[e.RowIndex];
            txtId.Text = row.Cells["ProductId"].Value?.ToString();
            txtBarcode.Text = row.Cells["Barcode"].Value?.ToString();
            txtProductName.Text = row.Cells["ProductName"].Value?.ToString();
            nudPrice.Value = Math.Clamp(Convert.ToDecimal(row.Cells["Price"].Value ?? 0), nudPrice.Minimum, nudPrice.Maximum);
            nudStock.Value = Math.Clamp(Convert.ToInt32(row.Cells["StockQuantity"].Value ?? 0), (int)nudStock.Minimum, (int)nudStock.Maximum);

            if (row.Cells["CategoryId"].Value is int cid && cid > 0)
                cboCategory.SelectedValue = cid;
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text) || cboCategory.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng nhập tên sản phẩm và chọn nhóm hàng!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newProd = new
            {
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                Price = nudPrice.Value,
                StockQuantity = (int)nudStock.Value,
                CategoryId = (int)cboCategory.SelectedValue
            };

            try
            {
                var res = await ApiClientService.Client.PostAsJsonAsync("products", newProd);
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm mới sản phẩm thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Thêm mới thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text) || cboCategory.SelectedValue == null) return;
            int id = int.Parse(txtId.Text);

            var updateProd = new
            {
                ProductId = id,
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                Price = nudPrice.Value,
                StockQuantity = (int)nudStock.Value,
                CategoryId = (int)cboCategory.SelectedValue
            };

            try
            {
                var res = await ApiClientService.Client.PutAsJsonAsync($"products/{id}", updateProd);
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text)) return;
            int id = int.Parse(txtId.Text);

            if (MessageBox.Show($"Xác nhận xóa sản phẩm ID = {id}?", "Xác nhận",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    var res = await ApiClientService.Client.DeleteAsync($"products/{id}");
                    if (res.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Đã xóa sản phẩm!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadProductsAsync();
                        ClearInputs();
                    }
                    else
                    {
                        MessageBox.Show("Xóa thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearInputs()
        {
            txtId.Clear();
            txtBarcode.Clear();
            txtProductName.Clear();
            nudPrice.Value = 0;
            nudStock.Value = 0;
        }
    }
}