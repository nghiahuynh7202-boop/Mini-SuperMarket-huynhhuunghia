namespace MiniSupermarket.WinForms
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new Label();
            btnOpenCategory = new Button();
            btnOpenCustomer = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(12, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(360, 35);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "MINI SUPERMARKET";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnOpenCategory
            // 
            btnOpenCategory.Location = new Point(60, 75);
            btnOpenCategory.Name = "btnOpenCategory";
            btnOpenCategory.Size = new Size(260, 50);
            btnOpenCategory.TabIndex = 1;
            btnOpenCategory.Text = "Quản lý Nhóm hàng";
            btnOpenCategory.UseVisualStyleBackColor = true;
            btnOpenCategory.Click += btnOpenCategory_Click;
            // 
            // btnOpenCustomer
            // 
            btnOpenCustomer.Location = new Point(60, 140);
            btnOpenCustomer.Name = "btnOpenCustomer";
            btnOpenCustomer.Size = new Size(260, 50);
            btnOpenCustomer.TabIndex = 2;
            btnOpenCustomer.Text = "Quản lý Khách hàng";
            btnOpenCustomer.UseVisualStyleBackColor = true;
            btnOpenCustomer.Click += btnOpenCustomer_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 221);
            Controls.Add(btnOpenCustomer);
            Controls.Add(btnOpenCategory);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MiniSupermarket - Trang chủ";
            ResumeLayout(false);
        }

        #endregion

        private Label lblTitle;
        private Button btnOpenCategory;
        private Button btnOpenCustomer;
    }
}