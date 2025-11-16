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
    public partial class FormDoiMatKhau : Form
    {
        private KhachHang loggedInUser;
        private DBHelper db = new DBHelper();
        public FormDoiMatKhau(KhachHang user)
        {
            InitializeComponent();
            this.loggedInUser = user;
            this.Text = "Đổi mật khẩu cho " + user.HoTen;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnConfirmChange_Click(object sender, EventArgs e)
        {
            string oldPass = txtOldPass.Text;
            string newPass = txtNewPass.Text;
            string confirmPass = txtConfirmPass.Text;
            if (string.IsNullOrEmpty(oldPass) || string.IsNullOrEmpty(newPass) || string.IsNullOrEmpty(confirmPass))
            {
                lblMessage.Text = "Vui lòng điền đầy đủ các trường.";
                return;
            }

            if (newPass != confirmPass)
            {
                lblMessage.Text = "Mật khẩu mới và xác nhận mật khẩu không khớp.";
                return;
            }

            if (newPass.Length < 1)
            {
                lblMessage.Text = "Mật khẩu mới phải có ít nhất 1 ký tự.";
                return;
            }

            string result = db.ChangePassword(loggedInUser.KhachHangID, oldPass, newPass);

            if (result == "SUCCESS")
            {
                lblMessage.Text = "Đổi mật khẩu thành công!";
                lblMessage.ForeColor = System.Drawing.Color.Green;
                loggedInUser.MatKhau = newPass;
                MessageBox.Show("Mật khẩu đã được thay đổi thành công.", "Thành công");
                this.Close();
            }
            else
            {
                lblMessage.Text = result;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}
