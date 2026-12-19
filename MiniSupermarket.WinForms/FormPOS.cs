using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormPOS : Form
    {
        // Giỏ hàng hiện tại
        private readonly List<CartItemDto> _cart = new();

        // ===== Khu vực trái: giỏ hàng =====
        private TextBox txtBarcode = null!;
        private DataGridView dgvCart = null!;

        // ===== Khu vực phải: khách hàng & thanh toán =====
        private TextBox txtCustomerPhone = null!;
        private Label lblCustomerName = null!;
        private Label lblTotalAmount = null!;
        private TextBox txtCashReceived = null!;
        private Label lblChange = null!;
        private Button btnCheckout = null!;
        private Button btnClearCart = null!;

        public FormPOS()
        {
            InitializeComponent();
            BuildUI();
            SetupCartGrid();
        }

        // =====================================================
        // 1. DỰNG GIAO DIỆN BẰNG CODE
        // =====================================================
        private void BuildUI()
        {
            this.BackColor = Color.FromArgb(244, 245, 247);

            // Phím tắt F9 = Thanh toán
            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.F9)
                {
                    btnCheckout.PerformClick();
                    e.Handled = true;
                }
            };

            // Bố cục 2 cột: 65% - 35%
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(10)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // ---------- CỘT TRÁI ----------
            var left = new Panel { Dock = DockStyle.Fill };

            txtBarcode = new TextBox
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 14F),
                PlaceholderText = "Quét mã vạch rồi nhấn Enter..."
            };
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            dgvCart = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                Font = new Font("Segoe UI", 10F)
            };

            // Control Fill phải được thêm TRƯỚC control Top
            left.Controls.Add(dgvCart);
            left.Controls.Add(txtBarcode);
            layout.Controls.Add(left, 0, 0);

            // ---------- CỘT PHẢI ----------
            var right = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                Padding = new Padding(15, 0, 0, 0)
            };
            right.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            txtCustomerPhone = new TextBox
            {
                Font = new Font("Segoe UI", 11F),
                PlaceholderText = "SĐT khách hàng thân thiết"
            };
            txtCustomerPhone.Leave += async (s, e) => await LookupCustomerAsync();

            lblCustomerName = new Label
            {
                Text = "Khách vãng lai",
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Italic)
            };

            lblTotalAmount = new Label
            {
                Text = "0 đ",
                AutoSize = true,
                Font = new Font("Segoe UI", 26F, FontStyle.Bold),
                ForeColor = Color.FromArgb(192, 57, 43)
            };

            txtCashReceived = new TextBox
            {
                Font = new Font("Segoe UI", 12F),
                PlaceholderText = "Tiền khách đưa"
            };
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;

            lblChange = new Label
            {
                Text = "0 đ",
                AutoSize = true,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold)
            };

            btnCheckout = new Button
            {
                Text = "THANH TOÁN (F9)",
                Height = 55,
                BackColor = Color.FromArgb(22, 120, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.Click += btnCheckout_Click;

            btnClearCart = new Button
            {
                Text = "HỦY GIỎ HÀNG",
                Height = 45,
                BackColor = Color.FromArgb(192, 57, 43),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnClearCart.FlatAppearance.BorderSize = 0;
            btnClearCart.Click += btnClearCart_Click;

            AddRow(right, new Label { Text = "Số điện thoại khách hàng:", AutoSize = true });
            AddRow(right, txtCustomerPhone);
            AddRow(right, lblCustomerName);
            AddRow(right, new Label { Text = "TỔNG TIỀN:", AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) });
            AddRow(right, lblTotalAmount);
            AddRow(right, new Label { Text = "Tiền khách đưa:", AutoSize = true });
            AddRow(right, txtCashReceived);
            AddRow(right, new Label { Text = "Tiền thừa trả khách:", AutoSize = true });
            AddRow(right, lblChange);
            AddRow(right, btnCheckout);
            AddRow(right, btnClearCart);

            layout.Controls.Add(right, 1, 0);
            this.Controls.Add(layout);
        }

        private static void AddRow(TableLayoutPanel panel, Control control)
        {
            control.Margin = new Padding(0, 6, 0, 6);
            control.Dock = DockStyle.Fill;
            panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            panel.Controls.Add(control);
        }

        private void SetupCartGrid()
        {
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductId", HeaderText = "Mã SP", Width = 80 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên Sản Phẩm", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UnitPrice", HeaderText = "Đơn Giá", Width = 110, DefaultCellStyle = { Format = "N0" } });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "SL", Width = 70 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalPrice", HeaderText = "Thành Tiền", Width = 120, DefaultCellStyle = { Format = "N0" } });
        }

        // =====================================================
        // 2. QUÉT MÃ VẠCH (nhấn Enter)
        // =====================================================
        private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                e.SuppressKeyPress = true; // tránh tiếng "bíp" của Windows
                string barcode = txtBarcode.Text.Trim();
                txtBarcode.Clear();
                await AddProductToCartByBarcodeAsync(barcode);
            }
        }

        private async Task AddProductToCartByBarcodeAsync(string barcode)
        {
            try
            {
                // Gọi API tra cứu sản phẩm theo Barcode
                var product = await ApiClientService.Client.GetFromJsonAsync<ProductDto>($"products/barcode/{barcode}");
                if (product == null)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!", "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var existingItem = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
                if (existingItem != null)
                {
                    existingItem.Quantity++;
                }
                else
                {
                    _cart.Add(new CartItemDto
                    {
                        ProductId = product.ProductId,
                        ProductName = product.ProductName,
                        UnitPrice = product.Price,
                        Quantity = 1
                    });
                }
                UpdateCartDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // 3. TRA CỨU KHÁCH HÀNG THEO SĐT (tùy chọn)
        // =====================================================
        private async Task LookupCustomerAsync()
        {
            string phone = txtCustomerPhone.Text.Trim();
            if (phone.Length == 0)
            {
                lblCustomerName.Text = "Khách vãng lai";
                return;
            }

            try
            {
                var customer = await ApiClientService.Client
                    .GetFromJsonAsync<Dictionary<string, object>>($"customers/phone/{phone}");

                if (customer != null && customer.TryGetValue("fullName", out var name))
                    lblCustomerName.Text = name?.ToString() ?? "Khách hàng";
                else
                    lblCustomerName.Text = "Khách vãng lai";
            }
            catch
            {
                // API chưa có hoặc không tìm thấy: coi như khách vãng lai
                lblCustomerName.Text = "Khách vãng lai";
            }
        }

        // =====================================================
        // 4. HIỂN THỊ GIỎ HÀNG & TÍNH TIỀN
        // =====================================================
        private void UpdateCartDisplay()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = _cart.ToList(); // ToList() để lưới nạp lại dữ liệu mới
            decimal total = _cart.Sum(x => x.TotalPrice);
            lblTotalAmount.Text = $"{total:N0} đ";
            CalculateChange();
        }

        private void txtCashReceived_TextChanged(object? sender, EventArgs e)
        {
            CalculateChange();
        }

        private void CalculateChange()
        {
            decimal total = _cart.Sum(x => x.TotalPrice);
            if (decimal.TryParse(txtCashReceived.Text, out decimal cashReceived))
            {
                decimal change = cashReceived - total;
                lblChange.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền!";
                lblChange.ForeColor = change >= 0 ? Color.Black : Color.Red;
            }
            else
            {
                lblChange.Text = "0 đ";
                lblChange.ForeColor = Color.Black;
            }
        }

        // =====================================================
        // 5. THANH TOÁN & HỦY GIỎ HÀNG
        // =====================================================
        private async void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var orderRequest = new
            {
                CashierUsername = SessionManager.CurrentUsername,
                CustomerPhone = txtCustomerPhone.Text.Trim(),
                Items = _cart.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice }).ToList()
            };

            try
            {
                var response = await ApiClientService.Client.PostAsJsonAsync("orders/checkout", orderRequest);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thanh toán thành công và đã in hóa đơn!", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _cart.Clear();
                    UpdateCartDisplay();
                    txtCashReceived.Clear();
                    txtCustomerPhone.Clear();
                    lblCustomerName.Text = "Khách vãng lai";
                    txtBarcode.Focus();
                }
                else
                {
                    MessageBox.Show("Thanh toán thất bại từ máy chủ!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearCart_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0) return;

            var confirm = MessageBox.Show("Bạn có chắc muốn hủy toàn bộ giỏ hàng?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                _cart.Clear();
                UpdateCartDisplay();
                txtBarcode.Focus();
            }
        }
    }
}