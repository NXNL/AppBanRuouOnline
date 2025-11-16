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
    public partial class UCDangKy : UserControl
    {
        public delegate void DangKyThanhCongHandler(object sender, EventArgs e);
        public event DangKyThanhCongHandler DangKyThanhCong;
        public event EventHandler HuyDangKy;
        public UCDangKy()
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


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) ||
                string.IsNullOrEmpty(textBox2.Text) ||
                string.IsNullOrEmpty(textBox4.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin bắt buộc.", "Lỗi");
                return;
            }
            if (textBox2.Text != textBox3.Text)
            {
                MessageBox.Show("Mật khẩu và Xác nhận mật khẩu không khớp.", "Lỗi");
                return;
            }

            DateTime ngaySinh = dateTimePicker1.Value;
            int tuoi = TinhTuoi(ngaySinh);

            if (tuoi < 18)
            {
                MessageBox.Show("Theo quy định bán đồ uống có cồn online, bạn phải đủ 18 tuổi để đăng ký tài khoản.",
                                "Cảnh báo Pháp lý", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            DBHelper db = new DBHelper();
            if (db.CheckTaiKhoanExists(textBox1.Text))
            {
                MessageBox.Show("Tên tài khoản đã tồn tại. Vui lòng chọn tên khác.", "Lỗi");
                return;
            }
            KhachHang newKhachHang = new KhachHang
            {
                HoTen = textBox4.Text,
                Sdt = textBox5.Text,
                DiaChi = textBox6.Text,
                TaiKhoan = textBox1.Text,
                MatKhau = textBox2.Text,
                NgaySinh = ngaySinh
                // PhanQuyen mac dinh la Customer
            };

            if (db.InsertKhachHang(newKhachHang))
            {
                MessageBox.Show("Đăng ký thành công! Vui lòng đăng nhập để tiếp tục mua sắm.", "Thành công");
                DangKyThanhCong?.Invoke(this, EventArgs.Empty);
            }
            else
            {
                MessageBox.Show("Đăng ký thất bại. Vui lòng thử lại.", "Lỗi");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            HuyDangKy?.Invoke(this, EventArgs.Empty);
        }
    }
}
