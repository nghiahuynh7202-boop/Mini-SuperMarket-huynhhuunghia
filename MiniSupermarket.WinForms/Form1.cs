namespace MiniSupermarket.WinForms
{
    // Màn hình chính: chọn phân hệ cần quản lý
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Mở form quản lý Nhóm hàng
        private void btnOpenCategory_Click(object sender, EventArgs e)
        {
            using var frm = new FormCategoryManagement();
            frm.ShowDialog(this);
        }

        // Mở form quản lý Khách hàng
        private void btnOpenCustomer_Click(object sender, EventArgs e)
        {
            using var frm = new FormCustomerManagement();
            frm.ShowDialog(this);
        }
    }
}