using BTL.DB;
using BTL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTL
{
    public partial class FormAdmin : Form
    {
        private KhachHang loggedInUser;
        private DBHelper db = new DBHelper();
        private const string IMAGE_UPLOAD_FOLDER = "HinhAnh";
        private string currentImagePath = string.Empty; // Để lưu đường dẫn ảnh tạm thời
        public FormAdmin(KhachHang user)
        {
            InitializeComponent();
            this.loggedInUser = user;

            LoadProductTab();
            LoadOrderTab();
            LoadCustomerTab();
        }
        private void LoadImageToPictureBox(string fileName)
        {
            pbProductImage.Image = null;
            currentImagePath = string.Empty;

            if (string.IsNullOrEmpty(fileName)) return;

            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, IMAGE_UPLOAD_FOLDER, fileName);

            if (File.Exists(fullPath))
            {
                try
                {
                    using (var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read))
                    {
                        pbProductImage.Image = Image.FromStream(stream);
                        currentImagePath = fileName;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tải ảnh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                pbProductImage.Image = SystemIcons.Warning.ToBitmap();
            }
        }
        private void LoadProductTab()
        {
            dgvProducts.ReadOnly = true;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            txtSanPhamID.ReadOnly = true;

            dgvProducts.SelectionChanged += dgvProducts_SelectionChanged;
            btnClear.Click += btnClear_Click;
            btnAdd.Click += btnAdd_Click;
            btnSave.Click += btnSave_Click;
            btnDelete.Click += btnDelete_Click;
            btnBrowseImage.Click += btnBrowseImage_Click;

            LoadCategoriesToComboBox();
            LoadProductsToDGV();

            btnClear_Click(null, null);
        }
        private void LoadCategoriesToComboBox()
        {
            var categories = db.GetCategories();
            cboLoaiRuou.DataSource = categories;
            cboLoaiRuou.DisplayMember = "TenLoai";
            cboLoaiRuou.ValueMember = "LoaiID";
        }
        private void LoadProductsToDGV()
        {
            try
            {
                List<SanPham> products = db.GetProductList();
                dgvProducts.DataSource = products;

                dgvProducts.ReadOnly = true;
                dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // Lấp đầy

                dgvProducts.Columns["SanPhamID"].HeaderText = "Mã SP";
                dgvProducts.Columns["TenSanPham"].HeaderText = "Tên Sản Phẩm";
                dgvProducts.Columns["LoaiID"].HeaderText = "Mã Loại";
                dgvProducts.Columns["NongDo"].HeaderText = "Nồng độ (%)";
                dgvProducts.Columns["Gia"].HeaderText = "Giá Bán";
                dgvProducts.Columns["Gia"].DefaultCellStyle.Format = "N0";
                dgvProducts.Columns["SoLuong"].HeaderText = "Tồn Kho";
                dgvProducts.Columns["HinhAnh"].Visible = false;
                dgvProducts.Columns["MoTa"].Visible = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu sản phẩm: " + ex.Message);
            }
        }
        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.SelectedRows.Count == 0 || dgvProducts.CurrentRow == null)
            {
                btnClear_Click(null, null);
                return;
            }

            DataGridViewRow selectedRow = dgvProducts.CurrentRow;

            if (selectedRow.Cells["SanPhamID"].Value == null || selectedRow.Cells["SanPhamID"].Value == DBNull.Value)
            {
                btnClear_Click(null, null);
                return;
            }

            try
            {
                txtSanPhamID.Text = selectedRow.Cells["SanPhamID"].Value.ToString();
                txtTenSanPham.Text = selectedRow.Cells["TenSanPham"].Value.ToString();

                txtNongDo.Text = selectedRow.Cells["NongDo"].Value.ToString();
                txtGia.Text = selectedRow.Cells["Gia"].Value.ToString();
                txtSoLuong.Text = selectedRow.Cells["SoLuong"].Value.ToString();

                txtHinhAnh.Text = selectedRow.Cells["HinhAnh"].Value?.ToString() ?? string.Empty;
                txtMoTa.Text = selectedRow.Cells["MoTa"].Value?.ToString() ?? string.Empty;

                int loaiId = (int)selectedRow.Cells["LoaiID"].Value;
                cboLoaiRuou.SelectedValue = loaiId;

                LoadImageToPictureBox(txtHinhAnh.Text);

                btnSave.Enabled = true;
                btnDelete.Enabled = true;
                btnAdd.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đọc dữ liệu: " + ex.Message);
            }
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất không?",
                "Xác nhận Đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                this.Hide();
                Form1 loginForm = new Form1();
                loginForm.Show();
                this.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormDoiMatKhau changePassForm = new FormDoiMatKhau(loggedInUser);
            changePassForm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSanPhamID.Text = "0";
            txtTenSanPham.Clear();
            txtNongDo.Clear();
            txtGia.Clear();
            txtSoLuong.Clear();
            txtHinhAnh.Clear();
            txtMoTa.Clear();
            cboLoaiRuou.SelectedIndex = -1;
            pbProductImage.Image = null;

            dgvProducts.ClearSelection();

            btnSave.Enabled = false;
            btnDelete.Enabled = false;
            btnAdd.Enabled = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            btnClear_Click(sender, e);
            btnSave.Enabled = true;
            btnAdd.Enabled = false;
            txtTenSanPham.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSanPhamID.Text, out int spId) || !decimal.TryParse(txtGia.Text, out decimal gia) || !int.TryParse(txtSoLuong.Text, out int sl) || !float.TryParse(txtNongDo.Text, out float nongDo))
            {
                MessageBox.Show("Dữ liệu không hợp lệ (Giá, SL, Nồng độ phải là số).", "Lỗi");
                return;
            }

            if (cboLoaiRuou.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Loại rượu.", "Lỗi");
                return;
            }

            SanPham sp = new SanPham
            {
                SanPhamID = spId,
                TenSanPham = txtTenSanPham.Text,
                LoaiID = (int)cboLoaiRuou.SelectedValue,
                NongDo = nongDo,
                Gia = gia,
                SoLuong = sl,
                HinhAnh = txtHinhAnh.Text,
                MoTa = txtMoTa.Text
            };

            if (db.SaveProduct(sp))
            {
                MessageBox.Show(spId == 0 ? "Thêm sản phẩm thành công!" : "Cập nhật sản phẩm thành công!", "Thành công");
                LoadProductsToDGV();

                btnClear_Click(null, null);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtSanPhamID.Text == "0" || dgvProducts.SelectedRows.Count == 0) return;

            DialogResult confirm = MessageBox.Show($"Bạn có chắc chắn muốn xóa sản phẩm ID: {txtSanPhamID.Text} ({txtTenSanPham.Text}) không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                int selectedId = int.Parse(txtSanPhamID.Text);

                if (db.DeleteProduct(selectedId))
                {
                    MessageBox.Show("Xóa sản phẩm thành công!", "Thành công");
                    LoadProductsToDGV();
                    btnClear_Click(null, null);
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnBrowseImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp|All Files|*.*";
            openFileDialog.Title = "Chọn ảnh sản phẩm";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string selectedFilePath = openFileDialog.FileName;
                    string fileName = Path.GetFileName(selectedFilePath);
                    string destinationPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, IMAGE_UPLOAD_FOLDER, fileName);
                    if (File.Exists(destinationPath))
                    {
                        File.Delete(destinationPath);
                    }
                    File.Copy(selectedFilePath, destinationPath, true);

                    txtHinhAnh.Text = fileName;
                    LoadImageToPictureBox(fileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi chọn hoặc lưu ảnh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadOrderTab()
        {
            dgvOrderHeaders.SelectionChanged += dgvOrderHeaders_SelectionChanged;
            btnDeleteOrder.Click += btnDeleteOrder_Click;
            LoadAllOrdersToDGV();
        }
        private void LoadAllOrdersToDGV()
        {
            try
            {
                List<OrderHeaderAdmin> headers = db.GetAdminOrderHeaders();
                dgvOrderHeaders.DataSource = headers;

                dgvOrderHeaders.ReadOnly = true;
                dgvOrderHeaders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvOrderHeaders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                dgvOrderHeaders.Columns["DonHangID"].HeaderText = "Mã ĐH";
                dgvOrderHeaders.Columns["HoTenKhachHang"].HeaderText = "Khách hàng";
                dgvOrderHeaders.Columns["NgayDat"].HeaderText = "Ngày đặt";
                dgvOrderHeaders.Columns["TongTien"].HeaderText = "Tổng tiền";
                dgvOrderHeaders.Columns["TongTien"].DefaultCellStyle.Format = "N0";

                if (headers.Count > 0)
                {
                    dgvOrderHeaders.Rows[0].Selected = true;
                }
                else
                {
                    dgvOrderDetails.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải đơn hàng: " + ex.Message);
            }
        }
        private void dgvOrderHeaders_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvOrderHeaders.SelectedRows.Count == 0 || dgvOrderHeaders.CurrentRow == null)
            {
                dgvOrderDetails.DataSource = null;
                return;
            }

            DataGridViewRow selectedRow = dgvOrderHeaders.CurrentRow;
            int donHangID = (int)selectedRow.Cells["DonHangID"].Value;

            List<OrderDetail> details = db.GetOrderDetailsByOrderId(donHangID);
            dgvOrderDetails.DataSource = details;

            dgvOrderDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderDetails.Columns["DonHangID"].Visible = false;
            dgvOrderDetails.Columns["TenSanPham"].HeaderText = "Sản phẩm";
            dgvOrderDetails.Columns["SoLuong"].HeaderText = "Số lượng";
            dgvOrderDetails.Columns["DonGia"].HeaderText = "Đơn giá";
            btnDeleteOrder.Enabled = true;
        }

        private void btnDeleteOrder_Click(object sender, EventArgs e)
        {
            if (dgvOrderHeaders.SelectedRows.Count == 0) return;

            int donHangID = (int)dgvOrderHeaders.CurrentRow.Cells["DonHangID"].Value;

            DialogResult confirm = MessageBox.Show($"Bạn có chắc chắn muốn xóa Đơn hàng ID: {donHangID} và tất cả chi tiết không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                if (db.DeleteOrder(donHangID))
                {
                    MessageBox.Show("Xóa đơn hàng thành công!", "Thành công");
                    dgvOrderHeaders.SelectionChanged -= dgvOrderHeaders_SelectionChanged;

                    LoadAllOrdersToDGV();

                    dgvOrderHeaders.SelectionChanged += dgvOrderHeaders_SelectionChanged;
                }
            }
        }


        private void LoadCustomerTab()
        {
            cboPhanQuyen.Items.AddRange(new string[] { "Admin", "Customer" });
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.ReadOnly = true;
            dgvCustomers.SelectionChanged += dgvCustomers_SelectionChanged;
            //btnSaveCustomer.Click += btnSaveCustomer_Click;
            btnDeleteCustomer.Click += btnDeleteCustomer_Click;
            btnClearCustomer.Click += btnClearCustomer_Click;
            LoadCustomersToDGV();
            btnClearCustomer_Click(null, null);
        }
        private void LoadCustomersToDGV()
        {
            List<KhachHang> customers = db.GetAllCustomers();
            dgvCustomers.DataSource = customers;

            dgvCustomers.Columns["KhachHangID"].HeaderText = "Mã KH";
            dgvCustomers.Columns["TaiKhoan"].HeaderText = "Tài khoản";
            dgvCustomers.Columns["MatKhau"].HeaderText = "Mật khẩu";
            dgvCustomers.Columns["PhanQuyen"].HeaderText = "Phân quyền";
        }
        private void dgvCustomers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCustomers.SelectedRows.Count == 0 || dgvCustomers.CurrentRow == null)
            {
                btnClearCustomer_Click(null, null);
                return;
            }

            DataGridViewRow selectedRow = dgvCustomers.CurrentRow;

            try
            {
                txtCustomerID.Text = selectedRow.Cells["KhachHangID"].Value.ToString();
                txtHoTen.Text = selectedRow.Cells["HoTen"].Value.ToString();
                txtSdt.Text = selectedRow.Cells["Sdt"].Value.ToString();
                txtDiaChi.Text = selectedRow.Cells["DiaChi"].Value.ToString();
                txtTaiKhoan.Text = selectedRow.Cells["TaiKhoan"].Value.ToString();
                txtMatKhau.Text = selectedRow.Cells["MatKhau"].Value.ToString();

                dtpNgaySinh.Value = (DateTime)selectedRow.Cells["NgaySinh"].Value;

                cboPhanQuyen.SelectedItem = selectedRow.Cells["PhanQuyen"].Value.ToString();

                btnSaveCustomer.Enabled = true;
                btnDeleteCustomer.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đọc dữ liệu khách hàng: " + ex.Message);
                btnClearCustomer_Click(null, null);
            }
        }

        private void btnClearCustomer_Click(object sender, EventArgs e)
        {
            txtCustomerID.Clear();
            txtHoTen.Clear();
            txtSdt.Clear();
            txtDiaChi.Clear();
            txtTaiKhoan.Clear();
            txtMatKhau.Clear();
            dtpNgaySinh.Value = DateTime.Now;
            cboPhanQuyen.SelectedIndex = -1;

            dgvCustomers.ClearSelection();
            btnSaveCustomer.Enabled = false;
            btnDeleteCustomer.Enabled = false;
        }

        private void btnSaveCustomer_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerID.Text, out int khID) || cboPhanQuyen.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn một khách hàng và phân quyền hợp lệ để cập nhật.", "Lỗi");
                return;
            }
            KhachHang kh = new KhachHang
            {
                KhachHangID = khID,
                HoTen = txtHoTen.Text,
                Sdt = txtSdt.Text,
                DiaChi = txtDiaChi.Text,
                TaiKhoan = txtTaiKhoan.Text,
                MatKhau = txtMatKhau.Text,
                NgaySinh = dtpNgaySinh.Value,
                PhanQuyen = cboPhanQuyen.SelectedItem.ToString()
            };

            if (db.SaveCustomer(kh))
            {
                MessageBox.Show("Cập nhật thông tin khách hàng thành công!", "Thành công");
                LoadCustomersToDGV();
                btnClearCustomer_Click(null, null);
            }
        }
        private void btnDeleteCustomer_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerID.Text, out int khID)) return;

            DialogResult confirm = MessageBox.Show($"Bạn có chắc chắn muốn xóa khách hàng ID: {khID} ({txtHoTen.Text}) không? (Lưu ý: Nếu có ràng buộc khóa ngoại, việc xóa có thể thất bại nếu chưa xóa các đơn hàng liên quan)",
                                                   "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                if (db.DeleteCustomer(khID))
                {
                    MessageBox.Show("Xóa khách hàng thành công!", "Thành công");
                    LoadCustomersToDGV();
                    btnClearCustomer_Click(null, null);
                }
            }
        }
    }
}
