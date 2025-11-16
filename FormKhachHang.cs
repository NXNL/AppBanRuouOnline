using BTL.DB;
using BTL.Models;
using Microsoft.VisualBasic.ApplicationServices;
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
    public partial class FormKhachHang : Form
    {
        private KhachHang loggedInUser;
        private Dictionary<int, int> cartItems = new Dictionary<int, int>();
        private List<SanPham> allProducts;

        //private const string IMAGE_BASE_PATH = "E:\\.net\\BTL\\HinhAnh";
        private const string IMAGE_BASE_PATH = "HinhAnh/"; 
        public FormKhachHang(KhachHang user)
        {
            InitializeComponent();
            this.loggedInUser = user;
            SetupFormTitle();
            LoadProductData();
        }
        public FormKhachHang()
        {
            InitializeComponent();
            SetupFormTitle();
            LoadProductData();
        }
        private void SetupFormTitle()
        {
            this.Text = "Cửa hàng Đồ uống có cồn - " + loggedInUser.HoTen;
            lblUserInfo.Text = $"Xin chào: {loggedInUser.HoTen}";
            lblWarning.Text = "⚠️ LƯU Ý: Uống rượu, bia có thể gây tai nạn giao thông. Uống có trách nhiệm.";
            lblWarning.ForeColor = Color.Red;
            lblWarning.Font = new Font(lblWarning.Font, FontStyle.Bold);
        }
        private void LoadProductData()
        {
            flpProductContainer.Controls.Clear();

            try
            {
                DBHelper db = new DBHelper();
                List<SanPham> products = db.GetProductList();
                allProducts = db.GetProductList();

                foreach (var sp in products)
                {
                    Panel productPanel = CreateProductPanel(sp);
                    flpProductContainer.Controls.Add(productPanel);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu sản phẩm: " + ex.Message);
            }
        }
        private Panel CreateProductPanel(SanPham sp)
        {
            Panel panel = new Panel
            {
                Width = 200,
                Height = 350,
                BorderStyle = BorderStyle.FixedSingle,
                Tag = sp.SanPhamID
            };
            PictureBox pb = new PictureBox
            {
                Width = 180,
                Height = 180,
                Location = new Point(10, 10),
                SizeMode = PictureBoxSizeMode.StretchImage
                //SizeMode = PictureBoxSizeMode.Zoom
            };
            try
            {
                string imagePath = Path.Combine(IMAGE_BASE_PATH, sp.HinhAnh);
                if (File.Exists(imagePath))
                {
                    pb.Image = Image.FromFile(imagePath);
                }
                else
                {
                    pb.Image = new Bitmap(180, 180);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi tải ảnh {sp.HinhAnh}: {ex.Message}");
            }
            Label lblName = new Label
            {
                Text = sp.TenSanPham,
                Location = new Point(10, 200),
                Width = 180,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };
            Label lblNongDo = new Label
            {
                Text = $"Nồng độ: {sp.NongDo}%",
                Location = new Point(10, 225),
                Width = 180,
                ForeColor = Color.DarkRed
            };
            Label lblPrice = new Label
            {
                Text = $"Giá: {sp.Gia:N0} VNĐ",
                Location = new Point(10, 250),
                Width = 180
            };
            Label lblSoLuong = new Label
            {
                Text = $"Tồn kho: {sp.SoLuong}",
                Location = new Point(10, 275),
                Width = 180,
                ForeColor = Color.Black,
                Font = new Font("Arial", 10, FontStyle.Italic)
            };
            Button btnAdd = new Button
            {
                Text = "Thêm vào Giỏ",
                Width = 180,
                Height = 30,
                Location = new Point(10, 310),
                Tag = sp.SanPhamID
            };
            btnAdd.Click += (sender, e) =>
            {
                HandleAddToCart(sp.SanPhamID, sp.TenSanPham);
            };
            panel.Controls.Add(pb);
            panel.Controls.Add(lblName);
            panel.Controls.Add(lblNongDo);
            panel.Controls.Add(lblPrice);
            panel.Controls.Add(lblSoLuong);
            panel.Controls.Add(btnAdd);

            return panel;
        }
        private void HandleAddToCart(int productId, string productName)
        {
            SanPham productInfo = allProducts.FirstOrDefault(p => p.SanPhamID == productId);
            if (productInfo == null) return;
            int inventoryQuantity = productInfo.SoLuong;
            int currentQuantityInCart = cartItems.ContainsKey(productId) ? cartItems[productId] : 0;
            if (currentQuantityInCart >= inventoryQuantity)
            {
                MessageBox.Show($"Sản phẩm '{productName}' chỉ còn {inventoryQuantity} sản phẩm trong kho.\nBạn không thể thêm nữa.",
                                "Hết hàng/Đạt giới hạn tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cartItems.ContainsKey(productId))
            {
                cartItems[productId]++;
            }
            else
            {
                cartItems.Add(productId, 1);
            }

            MessageBox.Show("Đã thêm 1 x " + productName + " vào giỏ hàng!");
            btnToCart.Text = $"Giỏ hàng ({cartItems.Count})";
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất không? Giỏ hàng sẽ không được lưu.",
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

        private void btnToCart_Click(object sender, EventArgs e)
        {
            if (cartItems.Count == 0)
            {
                MessageBox.Show("Giỏ hàng của bạn đang trống.", "Thông báo");
                return;
            }
            FormGioHang cartForm = new FormGioHang(loggedInUser, cartItems);
            cartForm.ShowDialog();
            btnToCart.Text = $"Giỏ hàng ({cartItems.Count})";
            LoadProductData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormDoiMatKhau changePassForm = new FormDoiMatKhau(loggedInUser);
            changePassForm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormChiTietDonHang historyForm = new FormChiTietDonHang(loggedInUser);
            historyForm.ShowDialog();
        }
    }
}
