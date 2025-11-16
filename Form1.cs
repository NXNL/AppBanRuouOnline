using BTL.DB;
using BTL.Models;

namespace BTL
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            HienThiUCDangNhap();
        }
        private void HienThiUCDangNhap()
        {
            panel1.Controls.Clear();
            UCDangNhap ucLogin = new UCDangNhap();
            ucLogin.LoginSuccess += UcLogin_LoginSuccess;
            ucLogin.ChuyenSangDangKy += UcLogin_ChuyenSangDangKy;
            ucLogin.Dock = DockStyle.Fill;
            panel1.Controls.Add(ucLogin);
        }
        private void UcLogin_ChuyenSangDangKy(object sender, EventArgs e)
        {
            HienThiUCDangKy();
        }
        private void UcLogin_LoginSuccess(object sender, LoginSuccessEventArgs e)
        {
            KhachHang user = e.LoggedInUser;
            if (user.PhanQuyen == "Admin" || user.PhanQuyen == "admin")
            {
                FormAdmin adminForm = new FormAdmin(user);
                adminForm.Show();
            }
            else if (user.PhanQuyen == "Customer")
            {
                FormKhachHang mainForm = new FormKhachHang(user);
                mainForm.Show();
            }

            this.Hide();
        }
        private void HienThiUCDangKy()
        {
            panel1.Controls.Clear();

            UCDangKy ucRegister = new UCDangKy();
            ucRegister.DangKyThanhCong += UCDangKy_DangKyThanhCong;
            ucRegister.HuyDangKy += UCDangKy_HuyDangKy;
            ucRegister.Dock = DockStyle.Fill;
            panel1.Controls.Add(ucRegister);
        }
        private void UCDangKy_DangKyThanhCong(object sender, EventArgs e)
        {
            HienThiUCDangNhap();
            if (sender is UCDangKy uc)
            {
                uc.Dispose();
            }
        }
        private void UCDangKy_HuyDangKy(object sender, EventArgs e)
        {
            HienThiUCDangNhap();
            if (sender is UCDangKy uc)
            {
                uc.Dispose();
            }
        }



        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }


        private void button2_Click(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
