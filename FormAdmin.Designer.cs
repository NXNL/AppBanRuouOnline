namespace BTL
{
    partial class FormAdmin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            TabControl tablecontrol1;
            tpProducts = new TabPage();
            btnBrowseImage = new Button();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnClear = new Button();
            btnDelete = new Button();
            btnSave = new Button();
            btnAdd = new Button();
            pbProductImage = new PictureBox();
            txtMoTa = new TextBox();
            txtHinhAnh = new TextBox();
            txtSoLuong = new TextBox();
            txtGia = new TextBox();
            txtNongDo = new TextBox();
            cboLoaiRuou = new ComboBox();
            txtTenSanPham = new TextBox();
            txtSanPhamID = new TextBox();
            dgvProducts = new DataGridView();
            tpOrders = new TabPage();
            btnDeleteOrder = new Button();
            dgvOrderDetails = new DataGridView();
            dgvOrderHeaders = new DataGridView();
            tabPage3 = new TabPage();
            btnClearCustomer = new Button();
            btnDeleteCustomer = new Button();
            btnSaveCustomer = new Button();
            cboPhanQuyen = new ComboBox();
            dtpNgaySinh = new DateTimePicker();
            txtMatKhau = new TextBox();
            txtTaiKhoan = new TextBox();
            txtDiaChi = new TextBox();
            txtSdt = new TextBox();
            txtHoTen = new TextBox();
            label16 = new Label();
            label15 = new Label();
            label14 = new Label();
            label13 = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            txtCustomerID = new TextBox();
            dgvCustomers = new DataGridView();
            btnLogOut = new Button();
            button1 = new Button();
            tablecontrol1 = new TabControl();
            tablecontrol1.SuspendLayout();
            tpProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbProductImage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            tpOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderHeaders).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            SuspendLayout();
            // 
            // tablecontrol1
            // 
            tablecontrol1.Controls.Add(tpProducts);
            tablecontrol1.Controls.Add(tpOrders);
            tablecontrol1.Controls.Add(tabPage3);
            tablecontrol1.Location = new Point(124, 12);
            tablecontrol1.Name = "tablecontrol1";
            tablecontrol1.SelectedIndex = 0;
            tablecontrol1.Size = new Size(728, 460);
            tablecontrol1.TabIndex = 2;
            // 
            // tpProducts
            // 
            tpProducts.BackColor = Color.FromArgb(255, 192, 192);
            tpProducts.Controls.Add(btnBrowseImage);
            tpProducts.Controls.Add(label8);
            tpProducts.Controls.Add(label7);
            tpProducts.Controls.Add(label6);
            tpProducts.Controls.Add(label5);
            tpProducts.Controls.Add(label4);
            tpProducts.Controls.Add(label3);
            tpProducts.Controls.Add(label2);
            tpProducts.Controls.Add(label1);
            tpProducts.Controls.Add(btnClear);
            tpProducts.Controls.Add(btnDelete);
            tpProducts.Controls.Add(btnSave);
            tpProducts.Controls.Add(btnAdd);
            tpProducts.Controls.Add(pbProductImage);
            tpProducts.Controls.Add(txtMoTa);
            tpProducts.Controls.Add(txtHinhAnh);
            tpProducts.Controls.Add(txtSoLuong);
            tpProducts.Controls.Add(txtGia);
            tpProducts.Controls.Add(txtNongDo);
            tpProducts.Controls.Add(cboLoaiRuou);
            tpProducts.Controls.Add(txtTenSanPham);
            tpProducts.Controls.Add(txtSanPhamID);
            tpProducts.Controls.Add(dgvProducts);
            tpProducts.Location = new Point(4, 24);
            tpProducts.Name = "tpProducts";
            tpProducts.Padding = new Padding(3);
            tpProducts.Size = new Size(720, 432);
            tpProducts.TabIndex = 0;
            tpProducts.Text = "Quản lý sản phẩm";
            // 
            // btnBrowseImage
            // 
            btnBrowseImage.Location = new Point(249, 403);
            btnBrowseImage.Name = "btnBrowseImage";
            btnBrowseImage.Size = new Size(75, 23);
            btnBrowseImage.TabIndex = 23;
            btnBrowseImage.Text = "Thêm ảnh";
            btnBrowseImage.UseVisualStyleBackColor = true;
            btnBrowseImage.Click += btnBrowseImage_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 213);
            label8.Name = "label8";
            label8.Size = new Size(38, 15);
            label8.TabIndex = 22;
            label8.Text = "Mô tả";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 184);
            label7.Name = "label7";
            label7.Size = new Size(48, 15);
            label7.TabIndex = 21;
            label7.Text = "Tên ảnh";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 155);
            label6.Name = "label6";
            label6.Size = new Size(54, 15);
            label6.TabIndex = 20;
            label6.Text = "Số lượng";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 126);
            label5.Name = "label5";
            label5.Size = new Size(24, 15);
            label5.TabIndex = 19;
            label5.Text = "Giá";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 97);
            label4.Name = "label4";
            label4.Size = new Size(54, 15);
            label4.TabIndex = 18;
            label4.Text = "Nồng độ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 67);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 17;
            label3.Text = "Loại rượu";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 38);
            label2.Name = "label2";
            label2.Size = new Size(80, 15);
            label2.TabIndex = 16;
            label2.Text = "Tên sản phẩm";
            label2.Click += label2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 9);
            label1.Name = "label1";
            label1.Size = new Size(79, 15);
            label1.TabIndex = 15;
            label1.Text = "Mã sản phẩm";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(631, 376);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 28);
            btnClear.TabIndex = 14;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(550, 376);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 28);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(469, 376);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 28);
            btnSave.TabIndex = 12;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(388, 376);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(75, 28);
            btnAdd.TabIndex = 11;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // pbProductImage
            // 
            pbProductImage.BackgroundImageLayout = ImageLayout.Stretch;
            pbProductImage.Location = new Point(6, 239);
            pbProductImage.Name = "pbProductImage";
            pbProductImage.Size = new Size(237, 187);
            pbProductImage.SizeMode = PictureBoxSizeMode.Zoom;
            pbProductImage.TabIndex = 10;
            pbProductImage.TabStop = false;
            // 
            // txtMoTa
            // 
            txtMoTa.Location = new Point(104, 210);
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(100, 23);
            txtMoTa.TabIndex = 9;
            // 
            // txtHinhAnh
            // 
            txtHinhAnh.Location = new Point(104, 181);
            txtHinhAnh.Name = "txtHinhAnh";
            txtHinhAnh.Size = new Size(100, 23);
            txtHinhAnh.TabIndex = 8;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(104, 152);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(100, 23);
            txtSoLuong.TabIndex = 7;
            // 
            // txtGia
            // 
            txtGia.Location = new Point(104, 123);
            txtGia.Name = "txtGia";
            txtGia.Size = new Size(100, 23);
            txtGia.TabIndex = 6;
            // 
            // txtNongDo
            // 
            txtNongDo.Location = new Point(104, 94);
            txtNongDo.Name = "txtNongDo";
            txtNongDo.Size = new Size(100, 23);
            txtNongDo.TabIndex = 5;
            // 
            // cboLoaiRuou
            // 
            cboLoaiRuou.FormattingEnabled = true;
            cboLoaiRuou.Location = new Point(104, 64);
            cboLoaiRuou.Name = "cboLoaiRuou";
            cboLoaiRuou.Size = new Size(121, 23);
            cboLoaiRuou.TabIndex = 4;
            // 
            // txtTenSanPham
            // 
            txtTenSanPham.Location = new Point(104, 35);
            txtTenSanPham.Name = "txtTenSanPham";
            txtTenSanPham.Size = new Size(100, 23);
            txtTenSanPham.TabIndex = 3;
            // 
            // txtSanPhamID
            // 
            txtSanPhamID.Location = new Point(104, 6);
            txtSanPhamID.Name = "txtSanPhamID";
            txtSanPhamID.Size = new Size(100, 23);
            txtSanPhamID.TabIndex = 2;
            // 
            // dgvProducts
            // 
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(249, 0);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.RowTemplate.Height = 25;
            dgvProducts.Size = new Size(465, 341);
            dgvProducts.TabIndex = 1;
            dgvProducts.SelectionChanged += dgvProducts_SelectionChanged;
            // 
            // tpOrders
            // 
            tpOrders.BackColor = Color.FromArgb(255, 192, 192);
            tpOrders.Controls.Add(btnDeleteOrder);
            tpOrders.Controls.Add(dgvOrderDetails);
            tpOrders.Controls.Add(dgvOrderHeaders);
            tpOrders.Location = new Point(4, 24);
            tpOrders.Name = "tpOrders";
            tpOrders.Padding = new Padding(3);
            tpOrders.Size = new Size(720, 432);
            tpOrders.TabIndex = 1;
            tpOrders.Text = "Quản lý đơn hàng";
            // 
            // btnDeleteOrder
            // 
            btnDeleteOrder.Location = new Point(6, 369);
            btnDeleteOrder.Name = "btnDeleteOrder";
            btnDeleteOrder.Size = new Size(75, 23);
            btnDeleteOrder.TabIndex = 2;
            btnDeleteOrder.Text = "Delete";
            btnDeleteOrder.UseVisualStyleBackColor = true;
            btnDeleteOrder.Click += btnDeleteOrder_Click;
            // 
            // dgvOrderDetails
            // 
            dgvOrderDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderDetails.Location = new Point(110, 229);
            dgvOrderDetails.Name = "dgvOrderDetails";
            dgvOrderDetails.RowTemplate.Height = 25;
            dgvOrderDetails.Size = new Size(604, 197);
            dgvOrderDetails.TabIndex = 1;
            // 
            // dgvOrderHeaders
            // 
            dgvOrderHeaders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderHeaders.Location = new Point(110, 6);
            dgvOrderHeaders.Name = "dgvOrderHeaders";
            dgvOrderHeaders.RowTemplate.Height = 25;
            dgvOrderHeaders.Size = new Size(604, 217);
            dgvOrderHeaders.TabIndex = 0;
            dgvOrderHeaders.SelectionChanged += dgvOrderHeaders_SelectionChanged;
            // 
            // tabPage3
            // 
            tabPage3.BackColor = Color.FromArgb(255, 192, 192);
            tabPage3.Controls.Add(btnClearCustomer);
            tabPage3.Controls.Add(btnDeleteCustomer);
            tabPage3.Controls.Add(btnSaveCustomer);
            tabPage3.Controls.Add(cboPhanQuyen);
            tabPage3.Controls.Add(dtpNgaySinh);
            tabPage3.Controls.Add(txtMatKhau);
            tabPage3.Controls.Add(txtTaiKhoan);
            tabPage3.Controls.Add(txtDiaChi);
            tabPage3.Controls.Add(txtSdt);
            tabPage3.Controls.Add(txtHoTen);
            tabPage3.Controls.Add(label16);
            tabPage3.Controls.Add(label15);
            tabPage3.Controls.Add(label14);
            tabPage3.Controls.Add(label13);
            tabPage3.Controls.Add(label12);
            tabPage3.Controls.Add(label11);
            tabPage3.Controls.Add(label10);
            tabPage3.Controls.Add(label9);
            tabPage3.Controls.Add(txtCustomerID);
            tabPage3.Controls.Add(dgvCustomers);
            tabPage3.Location = new Point(4, 24);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(720, 432);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Quản lý khách hàng";
            // 
            // btnClearCustomer
            // 
            btnClearCustomer.Location = new Point(410, 350);
            btnClearCustomer.Name = "btnClearCustomer";
            btnClearCustomer.Size = new Size(75, 23);
            btnClearCustomer.TabIndex = 19;
            btnClearCustomer.Text = "Clear";
            btnClearCustomer.UseVisualStyleBackColor = true;
            btnClearCustomer.Click += btnClearCustomer_Click;
            // 
            // btnDeleteCustomer
            // 
            btnDeleteCustomer.Location = new Point(329, 350);
            btnDeleteCustomer.Name = "btnDeleteCustomer";
            btnDeleteCustomer.Size = new Size(75, 23);
            btnDeleteCustomer.TabIndex = 18;
            btnDeleteCustomer.Text = "Delete";
            btnDeleteCustomer.UseVisualStyleBackColor = true;
            btnDeleteCustomer.Click += btnDeleteCustomer_Click;
            // 
            // btnSaveCustomer
            // 
            btnSaveCustomer.Location = new Point(248, 350);
            btnSaveCustomer.Name = "btnSaveCustomer";
            btnSaveCustomer.Size = new Size(75, 23);
            btnSaveCustomer.TabIndex = 17;
            btnSaveCustomer.Text = "Save";
            btnSaveCustomer.UseVisualStyleBackColor = true;
            btnSaveCustomer.Click += btnSaveCustomer_Click;
            // 
            // cboPhanQuyen
            // 
            cboPhanQuyen.FormattingEnabled = true;
            cboPhanQuyen.Location = new Point(98, 209);
            cboPhanQuyen.Name = "cboPhanQuyen";
            cboPhanQuyen.Size = new Size(152, 23);
            cboPhanQuyen.TabIndex = 16;
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Location = new Point(98, 180);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(152, 23);
            dtpNgaySinh.TabIndex = 15;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(98, 151);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(152, 23);
            txtMatKhau.TabIndex = 14;
            // 
            // txtTaiKhoan
            // 
            txtTaiKhoan.Location = new Point(98, 122);
            txtTaiKhoan.Name = "txtTaiKhoan";
            txtTaiKhoan.Size = new Size(152, 23);
            txtTaiKhoan.TabIndex = 13;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(98, 93);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(152, 23);
            txtDiaChi.TabIndex = 12;
            // 
            // txtSdt
            // 
            txtSdt.Location = new Point(98, 64);
            txtSdt.Name = "txtSdt";
            txtSdt.Size = new Size(152, 23);
            txtSdt.TabIndex = 11;
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(98, 35);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(152, 23);
            txtHoTen.TabIndex = 10;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(6, 212);
            label16.Name = "label16";
            label16.Size = new Size(70, 15);
            label16.TabIndex = 9;
            label16.Text = "Phân quyền";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(6, 186);
            label15.Name = "label15";
            label15.Size = new Size(60, 15);
            label15.TabIndex = 8;
            label15.Text = "Ngày sinh";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(6, 154);
            label14.Name = "label14";
            label14.Size = new Size(57, 15);
            label14.TabIndex = 7;
            label14.Text = "Mật khẩu";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(6, 125);
            label13.Name = "label13";
            label13.Size = new Size(57, 15);
            label13.TabIndex = 6;
            label13.Text = "Tài khoản";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(6, 96);
            label12.Name = "label12";
            label12.Size = new Size(43, 15);
            label12.TabIndex = 5;
            label12.Text = "Địa chỉ";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(6, 67);
            label11.Name = "label11";
            label11.Size = new Size(27, 15);
            label11.TabIndex = 4;
            label11.Text = "SĐT";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(6, 38);
            label10.Name = "label10";
            label10.Size = new Size(43, 15);
            label10.TabIndex = 3;
            label10.Text = "Họ tên";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(6, 9);
            label9.Name = "label9";
            label9.Size = new Size(86, 15);
            label9.TabIndex = 2;
            label9.Text = "ID Khách Hàng";
            // 
            // txtCustomerID
            // 
            txtCustomerID.Location = new Point(98, 6);
            txtCustomerID.Name = "txtCustomerID";
            txtCustomerID.Size = new Size(152, 23);
            txtCustomerID.TabIndex = 1;
            // 
            // dgvCustomers
            // 
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Location = new Point(260, 6);
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.RowTemplate.Height = 25;
            dgvCustomers.Size = new Size(454, 288);
            dgvCustomers.TabIndex = 0;
            dgvCustomers.SelectionChanged += dgvCustomers_SelectionChanged;
            // 
            // btnLogOut
            // 
            btnLogOut.Location = new Point(12, 415);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(92, 23);
            btnLogOut.TabIndex = 0;
            btnLogOut.Text = "Đăng Xuất";
            btnLogOut.UseVisualStyleBackColor = true;
            btnLogOut.Click += btnLogOut_Click;
            // 
            // button1
            // 
            button1.Location = new Point(12, 386);
            button1.Name = "button1";
            button1.Size = new Size(92, 23);
            button1.TabIndex = 1;
            button1.Text = "Đổi Mật Khẩu";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // FormAdmin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.DangNhap1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(864, 484);
            Controls.Add(tablecontrol1);
            Controls.Add(button1);
            Controls.Add(btnLogOut);
            Name = "FormAdmin";
            Text = "FormAdmin";
            tablecontrol1.ResumeLayout(false);
            tpProducts.ResumeLayout(false);
            tpProducts.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbProductImage).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            tpOrders.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderHeaders).EndInit();
            tabPage3.ResumeLayout(false);
            tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnLogOut;
        private Button button1;
        private TabControl tablecontrol1;
        private TabPage tpProducts;
        private TabPage tpOrders;
        private TabPage tabPage3;
        private PictureBox pbProductImage;
        private TextBox txtMoTa;
        private TextBox txtHinhAnh;
        private TextBox txtSoLuong;
        private TextBox txtGia;
        private TextBox txtNongDo;
        private ComboBox cboLoaiRuou;
        private TextBox txtTenSanPham;
        private TextBox txtSanPhamID;
        private DataGridView dgvProducts;
        private Button btnClear;
        private Button btnDelete;
        private Button btnSave;
        private Button btnAdd;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label4;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Button btnBrowseImage;
        private DataGridView dgvOrderDetails;
        private DataGridView dgvOrderHeaders;
        private Button btnDeleteOrder;
        private TextBox txtDiaChi;
        private TextBox txtSdt;
        private TextBox txtHoTen;
        private Label label16;
        private Label label15;
        private Label label14;
        private Label label13;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private TextBox txtCustomerID;
        private DataGridView dgvCustomers;
        private Button btnClearCustomer;
        private Button btnDeleteCustomer;
        private Button btnSaveCustomer;
        private ComboBox cboPhanQuyen;
        private DateTimePicker dtpNgaySinh;
        private TextBox txtMatKhau;
        private TextBox txtTaiKhoan;
    }
}