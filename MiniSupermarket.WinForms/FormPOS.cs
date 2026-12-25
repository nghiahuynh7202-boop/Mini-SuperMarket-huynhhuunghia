using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormPOS : Form
    {
        // Giỏ hàng hiện tại
        private readonly List<CartItemDto> _cart = new();
        private bool _paying;          // đang gửi đơn lên server
        private bool _formattingCash;  // tránh TextChanged gọi lặp khi tự định dạng số
        private int _pendingScans;     // số mã đang tra, chưa vào giỏ

        // ===== Khu vực trái: giỏ hàng =====
        private readonly TextBox txtBarcode = new() { PlaceholderText = "Quét mã vạch hoặc gõ mã rồi nhấn Enter" };
        private readonly DataGridView dgvCart = new();
        private readonly Label lblStatus = new();

        // ===== Khu vực phải: khách hàng & thanh toán =====
        private readonly TextBox txtCustomerPhone = new() { PlaceholderText = "Để trống nếu khách vãng lai", MaxLength = 15 };
        private readonly Label lblCustomerName = new();
        private readonly Label lblTotalAmount = new();
        private readonly Label lblItemCount = new();
        private readonly TextBox txtCashReceived = new() { PlaceholderText = "0", TextAlign = HorizontalAlignment.Right, MaxLength = 15 };
        private readonly Label lblChange = new();
        private readonly Label lblWhy = new();
        private readonly RoundedButton btnCheckout = new() { Text = "THANH TOÁN (F9)" };
        private readonly RoundedButton btnClearCart = new() { Text = "Hủy giỏ hàng", Kind = ButtonKind.Danger };

        public FormPOS()
        {
            InitializeComponent();
            BuildUI();
            SetupCartGrid();
            UpdateCartDisplay();
            Say("Sẵn sàng quét.");
            Load += (s, e) => FocusBarcode();
            VisibleChanged += async (s, e) =>
            {
                if (!Visible) return;
                FocusBarcode();
                await RefreshCartPricesAsync();
            };
            UiTheme.ScaleForDpi(this);
        }

        // F9 được FormMainShell chuyển vào khi con trỏ đang ở ngoài trang bán hàng
        public void Checkout() => btnCheckout.PerformClick();

        // Máy quét gõ như bàn phím nên con trỏ phải luôn quay về ô mã vạch
        private void FocusBarcode()
        {
            if (IsHandleCreated) BeginInvoke(new Action(() => txtBarcode.Focus()));
        }

        // Phím tắt F9 = Thanh toán
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.F9)
            {
                btnCheckout.PerformClick();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // =====================================================
        // 1. DỰNG GIAO DIỆN BẰNG CODE
        // =====================================================
        private void BuildUI()
        {
            BackColor = UiTheme.Page;
            Padding = new Padding(12);
            Font = UiTheme.Font(9.5F);

            // ---------- CỘT TRÁI ----------
            var scanBox = UiTheme.Box(txtBarcode, 13F);
            scanBox.Dock = DockStyle.Top;
            scanBox.Height = 46;
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            lblStatus.Dock = DockStyle.Top;
            lblStatus.Height = 36;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            lblStatus.Padding = new Padding(8, 0, 0, 0);

            dgvCart.Dock = DockStyle.Fill;
            var gridCard = new RoundedPanel { Dock = DockStyle.Fill, Padding = new Padding(6) };
            gridCard.Controls.Add(dgvCart);

            var left = new Panel { Dock = DockStyle.Fill };
            left.Controls.Add(gridCard);
            left.Controls.Add(lblStatus);
            left.Controls.Add(scanBox);

            // ---------- CỘT PHẢI ----------
            var right = new RoundedPanel { Dock = DockStyle.Right, Width = 340, Padding = new Padding(16, 14, 16, 14) };

            var phoneBox = UiTheme.Box(txtCustomerPhone, 11F);
            txtCustomerPhone.TextChanged += async (s, e) => await LookupCustomerAsync();

            lblTotalAmount.Font = UiTheme.Font(24F, FontStyle.Bold);
            lblTotalAmount.ForeColor = UiTheme.PrimaryDark;
            lblTotalAmount.TextAlign = ContentAlignment.MiddleRight;
            lblItemCount.ForeColor = UiTheme.Muted;
            lblItemCount.TextAlign = ContentAlignment.TopRight;

            var cashBox = UiTheme.Box(txtCashReceived, 14F);
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;

            var quick = new TableLayoutPanel { ColumnCount = 3, RowCount = 1 };
            var choices = new (string Text, decimal? Value)[] { ("Đủ tiền", null), ("500.000", 500_000), ("1.000.000", 1_000_000) };
            foreach (var (text, value) in choices)
            {
                quick.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
                var button = new RoundedButton { Text = text, Kind = ButtonKind.Soft, Dock = DockStyle.Fill, Margin = new Padding(0, 0, 4, 0), Font = UiTheme.Font(9F, FontStyle.Bold) };
                button.Click += (s, e) =>
                {
                    if (_cart.Count > 0) txtCashReceived.Text = UiTheme.Money(value ?? CartTotal());
                    FocusBarcode();
                };
                quick.Controls.Add(button);
            }

            lblChange.Font = UiTheme.Font(15F, FontStyle.Bold);
            lblChange.TextAlign = ContentAlignment.MiddleRight;

            // Xếp từ trên xuống
            var top = new (Control Control, int Height)[]
            {
                (Caption("Số điện thoại khách"), 22),
                (phoneBox, 40),
                (lblCustomerName, 46),
                (Caption("Tổng tiền"), 22),
                (lblTotalAmount, 52),
                (lblItemCount, 30),
                (Caption("Tiền khách đưa"), 22),
                (cashBox, 46),
                (new Panel(), 6),
                (quick, 34),
                (new Panel(), 10),
                (Caption("Tiền thừa trả khách"), 22),
                (lblChange, 34)
            };
            for (int i = top.Length - 1; i >= 0; i--) // Dock=Top: control thêm sau nằm trên
            {
                top[i].Control.Dock = DockStyle.Top;
                top[i].Control.Height = top[i].Height;
                right.Controls.Add(top[i].Control);
            }

            // Xếp sát đáy
            lblWhy.Dock = DockStyle.Bottom;
            lblWhy.Height = 26;
            lblWhy.ForeColor = UiTheme.Muted;
            lblWhy.TextAlign = ContentAlignment.MiddleCenter;
            btnCheckout.Dock = DockStyle.Bottom;
            btnCheckout.Height = 52;
            btnCheckout.Font = UiTheme.Font(12F, FontStyle.Bold);
            btnCheckout.Click += btnCheckout_Click;
            btnClearCart.Dock = DockStyle.Bottom;
            btnClearCart.Height = 36;
            btnClearCart.Click += btnClearCart_Click;
            right.Controls.Add(lblWhy);
            right.Controls.Add(btnCheckout);
            right.Controls.Add(new Panel { Dock = DockStyle.Bottom, Height = 8 });
            right.Controls.Add(btnClearCart);

            var gap = new Panel { Dock = DockStyle.Right, Width = 12 };
            Controls.Add(left);
            Controls.Add(gap);
            Controls.Add(right);
        }

        private static Label Caption(string text) => new() { Text = text, ForeColor = UiTheme.Muted, TextAlign = ContentAlignment.BottomLeft };

        private void SetupCartGrid()
        {
            UiTheme.StyleGrid(dgvCart);
            dgvCart.AutoGenerateColumns = false;
            dgvCart.AllowUserToAddRows = false;
            dgvCart.ReadOnly = true;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            var right = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleRight };
            var center = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter };

            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "Product", DataPropertyName = "ProductName", HeaderText = "Sản phẩm", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "Price", DataPropertyName = "UnitPrice", HeaderText = "Đơn giá", Width = LogicalToDeviceUnits(95), DefaultCellStyle = right });
            dgvCart.Columns.Add(MakeCellButton("Minus", "−", UiTheme.PrimaryDark));
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "Quantity", DataPropertyName = "Quantity", HeaderText = "SL", Width = LogicalToDeviceUnits(46), DefaultCellStyle = center });
            dgvCart.Columns.Add(MakeCellButton("Plus", "+", UiTheme.PrimaryDark));
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { Name = "Total", DataPropertyName = "TotalPrice", HeaderText = "Thành tiền", Width = LogicalToDeviceUnits(110), DefaultCellStyle = right });
            dgvCart.Columns.Add(MakeCellButton("Remove", "✕", UiTheme.Danger));
            foreach (var button in dgvCart.Columns.OfType<DataGridViewButtonColumn>()) button.Width = LogicalToDeviceUnits(44);
            foreach (DataGridViewColumn column in dgvCart.Columns) column.SortMode = DataGridViewColumnSortMode.NotSortable;

            dgvCart.CellFormatting += (s, e) =>
            {
                if (e.Value is decimal money)
                {
                    e.Value = UiTheme.Money(money);
                    e.FormattingApplied = true;
                }
            };
            dgvCart.CellContentClick += dgvCart_CellContentClick;
            dgvCart.Paint += (s, e) =>
            {
                if (_cart.Count == 0)
                    TextRenderer.DrawText(e.Graphics, "Giỏ hàng trống.\nQuét mã vạch để thêm món đầu tiên.",
                        Font, dgvCart.ClientRectangle, UiTheme.Muted,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
            };
        }

        private static DataGridViewButtonColumn MakeCellButton(string name, string text, Color color) => new()
        {
            Name = name,
            HeaderText = string.Empty,
            Text = text,
            UseColumnTextForButtonValue = true,
            FlatStyle = FlatStyle.Flat,
            Width = 44,
            DefaultCellStyle = { ForeColor = color, SelectionForeColor = color, Padding = new Padding(5) }
        };

        private void Say(string text, bool error = false)
        {
            lblStatus.Text = text;
            lblStatus.ForeColor = error ? UiTheme.Danger : UiTheme.PrimaryDark;
            lblStatus.BackColor = error ? UiTheme.DangerTint : UiTheme.Page;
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
            _pendingScans++;
            CalculateChange(); // khóa nút thanh toán cho đến khi món này vào giỏ
            try
            {
                // Gọi API tra cứu sản phẩm theo Barcode
                using var response = await ApiClientService.Client.GetAsync($"products/barcode/{Uri.EscapeDataString(barcode)}");
                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    Say($"Không có sản phẩm mã {barcode}. Kiểm tra lại rồi quét tiếp.", true);
                    return;
                }
                response.EnsureSuccessStatusCode();
                var product = await response.Content.ReadFromJsonAsync<ProductDto>();
                if (product == null) return;

                var item = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
                int wanted = (item?.Quantity ?? 0) + 1;
                if (wanted > product.StockQuantity)
                {
                    Say($"Kho chỉ còn {product.StockQuantity}: {product.ProductName}.", true);
                    return;
                }

                if (item == null)
                {
                    item = new CartItemDto { ProductId = product.ProductId, ProductName = product.ProductName };
                    _cart.Add(item);
                }
                item.Quantity = wanted;
                item.UnitPrice = product.Price;
                item.Stock = product.StockQuantity;

                UpdateCartDisplay(_cart.IndexOf(item));
                Say($"Đã thêm: {product.ProductName}");
            }
            catch (Exception ex)
            {
                Say("Lỗi kết nối máy chủ: " + ex.Message, true);
            }
            finally
            {
                _pendingScans--;
                CalculateChange();
            }
        }

        // Giỏ được giữ khi chuyển trang, nên giá và tồn kho có thể đã đổi: lấy lại khi quay về
        private async Task RefreshCartPricesAsync()
        {
            if (_paying || _cart.Count == 0) return;

            _pendingScans++;   // khóa thanh toán trong lúc cập nhật giá
            CalculateChange();
            try
            {
                var products = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>("products") ?? new();
                bool priceChanged = false;
                foreach (var item in _cart)
                {
                    var product = products.FirstOrDefault(p => p.ProductId == item.ProductId);
                    if (product == null) continue; // đã bị xóa: server sẽ báo khi thanh toán
                    priceChanged |= item.UnitPrice != product.Price;
                    item.UnitPrice = product.Price;
                    item.Stock = product.StockQuantity;
                }
                if (priceChanged)
                {
                    UpdateCartDisplay();
                    Say("Giá một số món vừa thay đổi. Báo lại tổng tiền cho khách.", true);
                }
            }
            catch (Exception ex)
            {
                Say("Chưa cập nhật được giá mới: " + ex.Message, true);
            }
            finally
            {
                _pendingScans--;
                CalculateChange();
            }
        }

        private void dgvCart_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (_paying || e.RowIndex < 0 || e.RowIndex >= _cart.Count) return;
            var item = _cart[e.RowIndex];
            int row = e.RowIndex;
            FocusBarcode();

            switch (dgvCart.Columns[e.ColumnIndex].Name)
            {
                case "Minus" when item.Quantity > 1:
                    item.Quantity--;
                    break;
                case "Plus" when item.Quantity < item.Stock:
                    item.Quantity++;
                    break;
                case "Plus":
                    Say($"Kho chỉ còn {item.Stock}: {item.ProductName}.", true);
                    return;
                case "Remove":
                    _cart.RemoveAt(e.RowIndex);
                    Say($"Đã bỏ: {item.ProductName}");
                    break;
                default:
                    return;
            }
            // Nạp lại lưới sau khi sự kiện click kết thúc
            BeginInvoke(new Action(() => UpdateCartDisplay(row)));
        }

        // =====================================================
        // 3. TRA CỨU KHÁCH HÀNG THEO SĐT (tùy chọn)
        // =====================================================
        private async Task LookupCustomerAsync()
        {
            string phone = txtCustomerPhone.Text.Trim();
            if (phone.Length < 10)
            {
                lblCustomerName.Text = "Khách vãng lai";
                return;
            }

            try
            {
                var found = await ApiClientService.Client
                    .GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={Uri.EscapeDataString(phone)}");
                if (phone != txtCustomerPhone.Text.Trim()) return; // người dùng đã gõ tiếp

                var customer = found?.FirstOrDefault(c => c.PhoneNumber == phone);
                lblCustomerName.Text = customer == null
                    ? "Khách vãng lai\nChưa có khách với số này"
                    : $"{customer.CustomerName}\nHạng {customer.MembershipRank}, {customer.RewardPoints} điểm";
            }
            catch (Exception)
            {
                // Không tra được thì vẫn bán được: server tự tìm khách theo SĐT khi thanh toán
                lblCustomerName.Text = "Chưa tra được tên khách";
            }
        }

        // =====================================================
        // 4. HIỂN THỊ GIỎ HÀNG & TÍNH TIỀN
        // =====================================================
        private decimal CartTotal() => _cart.Sum(x => x.TotalPrice);

        private decimal CashReceived() =>
            decimal.TryParse(new string(txtCashReceived.Text.Where(char.IsDigit).ToArray()), out var cash) ? cash : 0;

        // focusRow: dòng vừa thay đổi, giữ cho nó luôn nằm trong vùng nhìn thấy
        private void UpdateCartDisplay(int focusRow = -1)
        {
            int first = dgvCart.FirstDisplayedScrollingRowIndex;
            dgvCart.DataSource = null;
            dgvCart.DataSource = _cart.ToList(); // ToList() để lưới nạp lại dữ liệu mới
            dgvCart.ClearSelection();
            ScrollCart(first, Math.Min(focusRow, _cart.Count - 1));
            dgvCart.Invalidate();
            lblTotalAmount.Text = $"{UiTheme.Money(CartTotal())} đ";
            lblItemCount.Text = $"{_cart.Sum(x => x.Quantity)} món";
            if (lblCustomerName.Text.Length == 0) lblCustomerName.Text = "Khách vãng lai";
            CalculateChange();
        }

        private void ScrollCart(int first, int focusRow)
        {
            int visible = dgvCart.DisplayedRowCount(false);
            if (_cart.Count == 0 || visible == 0) return;

            first = Math.Clamp(first, 0, _cart.Count - 1);
            if (focusRow >= 0 && focusRow < first) first = focusRow;
            else if (focusRow >= first + visible) first = focusRow - visible + 1;
            dgvCart.FirstDisplayedScrollingRowIndex = first;
        }

        private void txtCashReceived_TextChanged(object? sender, EventArgs e)
        {
            if (_formattingCash) return;
            _formattingCash = true;
            decimal cash = CashReceived();
            txtCashReceived.Text = cash > 0 ? UiTheme.Money(cash) : string.Empty;
            txtCashReceived.SelectionStart = txtCashReceived.TextLength;
            _formattingCash = false;
            CalculateChange();
        }

        private void CalculateChange()
        {
            decimal total = CartTotal();
            decimal cash = CashReceived();
            bool hasItems = _cart.Count > 0;
            bool isShort = hasItems && cash > 0 && cash < total;

            lblChange.Text = isShort
                ? $"Còn thiếu {UiTheme.Money(total - cash)} đ"
                : $"{UiTheme.Money(hasItems && cash > 0 ? cash - total : 0)} đ";
            lblChange.ForeColor = isShort ? UiTheme.Danger : UiTheme.Ink;

            btnCheckout.Enabled = hasItems && cash >= total && !_paying && _pendingScans == 0;
            btnClearCart.Enabled = hasItems && !_paying;
            lblWhy.Text = btnCheckout.Enabled || _paying ? string.Empty
                : _pendingScans > 0 ? "Đang tra mã vạch..."
                : hasItems ? "Nhập đủ tiền khách đưa để thanh toán." : "Giỏ hàng đang trống.";
        }

        // =====================================================
        // 5. THANH TOÁN & HỦY GIỎ HÀNG
        // =====================================================
        private async void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (_paying || _pendingScans > 0 || _cart.Count == 0) return;

            var orderRequest = new
            {
                CashierUsername = SessionManager.CurrentUsername,
                CustomerPhone = txtCustomerPhone.Text.Trim(),
                Items = _cart.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice }).ToList()
            };
            decimal total = CartTotal();
            decimal cash = CashReceived();

            SetPaying(true);
            try
            {
                var response = await ApiClientService.Client.PostAsJsonAsync("orders/checkout", orderRequest);
                if (response.IsSuccessStatusCode)
                {
                    using var result = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                    decimal charged = result.RootElement.TryGetProperty("finalAmount", out var amount) ? amount.GetDecimal() : total;
                    ResetSale();
                    string note = charged == total ? string.Empty : " Giá đã đổi, kiểm tra lại tiền với khách.";
                    Say($"Đã thanh toán {UiTheme.Money(charged)} đ. Tiền thừa {UiTheme.Money(cash - charged)} đ.{note}", charged != total);
                }
                else
                {
                    Say("Thanh toán thất bại: " + await ReadMessageAsync(response), true);
                }
            }
            catch (Exception ex)
            {
                Say("Lỗi kết nối máy chủ: " + ex.Message, true);
            }
            finally
            {
                SetPaying(false);
                txtBarcode.Focus();
            }
        }

        // Lấy trường "message" mà API trả về khi báo lỗi
        private static async Task<string> ReadMessageAsync(System.Net.Http.HttpResponseMessage response)
        {
            try
            {
                using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                if (doc.RootElement.TryGetProperty("message", out var message))
                    return message.GetString() ?? string.Empty;
            }
            catch (JsonException)
            {
                // Phản hồi không phải JSON: dùng mã lỗi bên dưới
            }
            return $"máy chủ trả mã {(int)response.StatusCode}.";
        }

        private void SetPaying(bool paying)
        {
            _paying = paying;
            btnCheckout.Text = paying ? "Đang thanh toán..." : "THANH TOÁN (F9)";
            txtBarcode.Enabled = !paying;
            txtCustomerPhone.Enabled = !paying;
            txtCashReceived.Enabled = !paying;
            CalculateChange();
        }

        private void ResetSale()
        {
            _cart.Clear();
            txtCashReceived.Clear();
            txtCustomerPhone.Clear();
            UpdateCartDisplay();
        }

        private void btnClearCart_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0) return;

            var confirm = MessageBox.Show("Hủy toàn bộ giỏ hàng này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (confirm == DialogResult.Yes)
            {
                ResetSale();
                Say("Đã hủy giỏ hàng.");
                txtBarcode.Focus();
            }
        }
    }
}
