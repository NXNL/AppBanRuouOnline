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
    public partial class FormGioHang : Form
    {
        private Dictionary<int, int> currentCart;
        private KhachHang loggedInUser;
        private List<CartItem> cartList = new List<CartItem>();
        public FormGioHang(KhachHang user, Dictionary<int, int> cart)
        {
            InitializeComponent();
            this.loggedInUser = user;
            this.currentCart = cart;
            LoadCartData();
        }
        private void LoadCartData()
        {
            DBHelper db = new DBHelper();
            cartList.Clear();
            decimal total = 0;

            foreach (var item in currentCart)
            {
                SanPham sp = db.GetProductById(item.Key);

                if (sp != null)
                {
                    CartItem cartItem = new CartItem
                    {
                        SanPhamID = sp.SanPhamID,
                        TenSanPham = sp.TenSanPham,
                        NongDo = sp.NongDo,
                        GiaBan = sp.Gia,
                        SoLuong = item.Value
                    };
                    cartList.Add(cartItem);
                    total += cartItem.ThanhTien;
                }
            }

            dgvCart.DataSource = null;
            dgvCart.DataSource = cartList;
            lblTongTien.Text = $"Tổng tiền: {total:N0} VNĐ";
            SetupDataGridView();
        }
        private void SetupDataGridView()
        {
            dgvCart.Columns["SanPhamID"].Visible = false;
            dgvCart.Columns["NongDo"].HeaderText = "Nồng độ Cồn (%)";
            dgvCart.Columns["GiaBan"].HeaderText = "Giá";
            dgvCart.Columns["SoLuong"].HeaderText = "SL";
            dgvCart.Columns["ThanhTien"].HeaderText = "Thành tiền";
            dgvCart.Columns["ThanhTien"].ReadOnly = true;

            if (dgvCart.Columns["DeleteCol"] == null)
            {
                DataGridViewButtonColumn deleteButton = new DataGridViewButtonColumn();
                deleteButton.HeaderText = "Thao tác";
                deleteButton.Text = "Xóa";
                deleteButton.Name = "DeleteCol";
                deleteButton.UseColumnTextForButtonValue = true;
                dgvCart.Columns.Add(deleteButton);
            }
            dgvCart.Columns["DeleteCol"].DisplayIndex = dgvCart.Columns.Count - 1;
        }

        private void btnTiepTucMuaSam_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < cartList.Count; i++)
            {
                int newQuantity = Convert.ToInt32(dgvCart.Rows[i].Cells["SoLuong"].Value);
                int productId = cartList[i].SanPhamID;

                if (newQuantity <= 0)
                {
                    currentCart.Remove(productId);
                }
                else
                {
                    currentCart[productId] = newQuantity;
                }
            }
            LoadCartData();
            MessageBox.Show("Giỏ hàng đã được cập nhật!");
        }
        private void dgvCart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= cartList.Count) return;

            if (dgvCart.Columns[e.ColumnIndex].Name == "DeleteCol")
            {
                int productId = cartList[e.RowIndex].SanPhamID;
                currentCart.Remove(productId);
                MessageBox.Show($"Đã xóa {cartList[e.RowIndex].TenSanPham} khỏi giỏ hàng.");
                LoadCartData();
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            FormThanhToan formThanhToan = new FormThanhToan(loggedInUser, currentCart);
            DialogResult result = formThanhToan.ShowDialog();
            if (result == DialogResult.OK)
            {
                this.Close();
            }
        }
    }
}
