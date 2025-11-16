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
    public partial class UCDangNhap : UserControl
    {
        public event EventHandler ChuyenSangDangKy;
        public delegate void LoginSuccessHandler(object sender, LoginSuccessEventArgs e);
        public event LoginSuccessHandler LoginSuccess;
        public UCDangNhap()
        {
            InitializeComponent();
        }
        private int TinhTuoi(DateTime ngaySinh)
        {
            DateTime today = DateTime.Today;
            int tuoi = today.Year - ngaySinh.Year;

            if (ngaySinh.Date > today.AddYears(-tuoi))
            {
                tuoi--;
            }
            return tuoi;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string taiKhoan = textBox1.Text;
            string matKhau = textBox2.Text;

            if (string.IsNullOrEmpty(taiKhoan) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tài khoản và Mật khẩu.", "Lỗi đăng nhập");
                return;
            }

            DBHelper db = new DBHelper();
            KhachHang khachHang = db.GetKhachHang(taiKhoan, matKhau);

            if (khachHang != null)
            {
                int tuoi = TinhTuoi(khachHang.NgaySinh);

                if (tuoi >= 18)
                {
                    MessageBox.Show($"Đăng nhập thành công! Chào mừng {khachHang.HoTen}.");
                    LoginSuccessEventArgs args = new LoginSuccessEventArgs(khachHang);
                    LoginSuccess?.Invoke(this, args);
                }
                else
                {
                    MessageBox.Show("Tài khoản của bạn chưa đủ 18 tuổi (theo dữ liệu ngày sinh). Bạn không thể mua đồ uống có cồn.",
                                    "Cảnh báo Pháp lý", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
            else
            {
                MessageBox.Show("Tài khoản hoặc Mật khẩu không đúng.", "Lỗi đăng nhập");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ChuyenSangDangKy?.Invoke(this, EventArgs.Empty);
        }
    }
}
