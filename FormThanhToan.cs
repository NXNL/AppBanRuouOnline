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
using System.Drawing;

namespace BTL
{
    public partial class FormThanhToan : Form
    {
        private KhachHang loggedInUser;
        private Dictionary<int, int> cartItems;
        private List<CartItem> orderSummaryList;
        private DBHelper db = new DBHelper();
        public FormThanhToan(KhachHang user, Dictionary<int, int> cart)
        {
            InitializeComponent();
            this.loggedInUser = user;
            this.cartItems = cart;

            LoadOrderSummary();
            ApplyLegalRestriction();
        }
        private void LoadOrderSummary()
        {
            orderSummaryList = new List<CartItem>();
            decimal total = 0;
            foreach (var item in cartItems)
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
                    orderSummaryList.Add(cartItem);
                    total += cartItem.ThanhTien;
                }
            }

            dgvOrderSummary.DataSource = orderSummaryList;
            lblTotalAmount.Text = $"TỔNG TIỀN THANH TOÁN: {total:N0} VNĐ";

            dgvOrderSummary.Columns["SanPhamID"].Visible = false;
            dgvOrderSummary.Columns["NongDo"].HeaderText = "Nồng độ";
            dgvOrderSummary.Columns["GiaBan"].HeaderText = "Đơn giá";
            dgvOrderSummary.Columns["SoLuong"].HeaderText = "SL";
            dgvOrderSummary.Columns["ThanhTien"].HeaderText = "Thành tiền";
            dgvOrderSummary.Columns["ThanhTien"].ReadOnly = true;
        }
        private void ApplyLegalRestriction()
        {
            rbCOD.Enabled = false;
            rbOnlinePayment.Checked = true;
            rbOnlinePayment.Enabled = false;
            lblWarningPayment.Text = "⛔️ Theo Nghị định về quản lý đồ uống có cồn, giao dịch mua bán online (trực tuyến) không được áp dụng phương thức thanh toán khi giao hàng (COD). Vui lòng thanh toán trực tuyến.";
            lblWarningPayment.ForeColor = Color.Red;
        }

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (orderSummaryList == null || !orderSummaryList.Any())
            {
                MessageBox.Show("Giỏ hàng rỗng, không thể đặt hàng.", "Lỗi");
                return;
            }
            try
            {
                decimal totalAmount = orderSummaryList.Sum(item => item.ThanhTien);
                int donHangId = db.InsertDonHang(loggedInUser.KhachHangID, totalAmount);

                if (donHangId > 0)
                {
                    db.InsertChiTietDonHang(donHangId, orderSummaryList);
                    foreach (var item in orderSummaryList)
                    {
                        db.UpdateProductInventory(item.SanPhamID, item.SoLuong);
                    }
                    MessageBox.Show("ĐẶT HÀNG THÀNH CÔNG (Đã thanh toán trực tuyến)!\nMã đơn hàng: " + donHangId,
                                    "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    cartItems.Clear();
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Lỗi: Không thể tạo đơn hàng. Vui lòng thử lại.", "Lỗi Database");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi trong quá trình thanh toán: " + ex.Message, "Lỗi");
            }
        }
    }
}
