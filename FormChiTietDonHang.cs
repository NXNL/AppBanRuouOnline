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
    public partial class FormChiTietDonHang : Form
    {
        private KhachHang loggedInUser;
        private DBHelper db = new DBHelper();
        public FormChiTietDonHang(KhachHang user)   
        {
            InitializeComponent();
            this.loggedInUser = user;
            this.Text = "Lịch sử Đơn hàng của " + user.HoTen;
            LoadOrderHeaders();
            dgvOrderHeaders.CellClick += dgvOrderHeaders_CellClick;
        }
        private void LoadOrderHeaders()
        {
            try
            {
                List<OrderHeader> headers = db.GetOrderHeadersByCustomerId(loggedInUser.KhachHangID);
                dgvOrderHeaders.DataSource = headers;
                dgvOrderHeaders.Columns["DonHangID"].HeaderText = "Mã ĐH";
                dgvOrderHeaders.Columns["NgayDat"].HeaderText = "Ngày Đặt";
                dgvOrderHeaders.Columns["TongTien"].HeaderText = "Tổng Tiền";
                dgvOrderHeaders.Columns["TongTien"].DefaultCellStyle.Format = "N0";
                if (headers.Count > 0)
                {
                    dgvOrderHeaders.Rows[0].Selected = true;
                    DisplayOrderDetails(headers[0].DonHangID);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lịch sử đơn hàng: " + ex.Message);
            }
        }
        private void dgvOrderHeaders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int donHangID = (int)dgvOrderHeaders.Rows[e.RowIndex].Cells["DonHangID"].Value;
                decimal tongTien = (decimal)dgvOrderHeaders.Rows[e.RowIndex].Cells["TongTien"].Value;
                DateTime ngayDat = (DateTime)dgvOrderHeaders.Rows[e.RowIndex].Cells["NgayDat"].Value;
                DisplayOrderDetails(donHangID);

                lblOrderInfo.Text = $"Chi tiết Đơn hàng #{donHangID} -Ngày:{ngayDat:dd/MM/yyyy} \n -Tổng:{tongTien:N0}VNĐ";
            }
        }
        private void DisplayOrderDetails(int donHangID)
        {
            try
            {
                List<OrderDetail> details = db.GetOrderDetailsByOrderId(donHangID);
                dgvOrderDetails.DataSource = details;
                dgvOrderDetails.Columns["DonHangID"].Visible = false;
                dgvOrderDetails.Columns["TenSanPham"].HeaderText = "Sản phẩm";
                dgvOrderDetails.Columns["SoLuong"].HeaderText = "SL";
                dgvOrderDetails.Columns["DonGia"].HeaderText = "Đơn giá";
                dgvOrderDetails.Columns["ThanhTien"].HeaderText = "Thành tiền";
                dgvOrderDetails.Columns["DonGia"].DefaultCellStyle.Format = "N0";
                dgvOrderDetails.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";

            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết đơn hàng: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
