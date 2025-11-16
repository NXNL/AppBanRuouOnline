using BTL.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace BTL.DB
{
    internal class DBHelper
    {
        private string connectionString = $@"Data Source = (LocalDB)\MSSQLLocalDB;AttachDbFilename={Application.StartupPath}QLBanRuou.mdf;Integrated Security = True;";
        //@"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QLBanRuou;Integrated Security = True;";
        //Data Source = (localdb)\MSSQLLocalDB;Initial Catalog = QLBanRuou; Integrated Security = True
        //$@"Data Source = (LocalDB)\MSSQLLocalDB;AttachDbFilename=E:\.net\BTL\bin\Debug\QLBanRuou.mdf;Integrated Security = True;";
        public KhachHang GetKhachHang(string taiKhoan, string matKhau)
        {
            KhachHang kh = null;
            string query = "SELECT KhachHangID, HoTen, TaiKhoan, MatKhau, NgaySinh, PhanQuyen FROM KhachHang WHERE TaiKhoan = @tk AND MatKhau = @mk";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@tk", taiKhoan);
                cmd.Parameters.AddWithValue("@mk", matKhau);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        kh = new KhachHang
                        {
                            KhachHangID = reader.GetInt32(0),
                            HoTen = reader.GetString(1),
                            TaiKhoan = reader.GetString(2),
                            MatKhau = reader.GetString(3),
                            NgaySinh = reader.GetDateTime(4),
                            PhanQuyen = reader.GetString(5)
                        };
                    }
                }
            }
            return kh;
        }
        public bool InsertKhachHang(KhachHang khachHang)
        {
            string query = "INSERT INTO KhachHang (HoTen, Sdt, DiaChi, TaiKhoan, MatKhau, NgaySinh, PhanQuyen) " +
                           "VALUES (@hoTen, @sdt, @diaChi, @taiKhoan, @matKhau, @ngaySinh, @phanQuyen)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@hoTen", khachHang.HoTen);
                cmd.Parameters.AddWithValue("@sdt", khachHang.Sdt);
                cmd.Parameters.AddWithValue("@diaChi", khachHang.DiaChi);
                cmd.Parameters.AddWithValue("@taiKhoan", khachHang.TaiKhoan);
                cmd.Parameters.AddWithValue("@matKhau", khachHang.MatKhau);
                cmd.Parameters.AddWithValue("@ngaySinh", khachHang.NgaySinh);
                cmd.Parameters.AddWithValue("@phanQuyen", "Customer");

                try
                {
                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi Database: " + ex.Message, "Lỗi");
                    return false;
                }
            }
        }
        public bool CheckTaiKhoanExists(string taiKhoan)
        {
            string query = "SELECT COUNT(*) FROM KhachHang WHERE TaiKhoan = @tk";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@tk", taiKhoan);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        public List<SanPham> GetProductList()
        {
            List<SanPham> productList = new List<SanPham>();

            string query = "SELECT SanPhamID, TenSanPham, NongDo, Gia, SoLuong, HinhAnh, MoTa, LoaiID FROM SanPham";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        SanPham sp = new SanPham
                        {
                            SanPhamID = reader.GetInt32(0),
                            TenSanPham = reader.GetString(1),
                            //NongDo = reader.GetFloat(2),
                            NongDo = (float)reader.GetDouble(2),
                            Gia = reader.GetDecimal(3),
                            SoLuong = reader.GetInt32(4),
                            HinhAnh = reader.IsDBNull(5) ? string.Empty : reader.GetString(5)
                        };
                        productList.Add(sp);
                    }
                }
            }
            return productList;
        }
        public SanPham GetProductById(int id)
        {
            SanPham sp = null;
            string query = "SELECT SanPhamID, TenSanPham, NongDo, Gia, SoLuong FROM SanPham WHERE SanPhamID = @id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        sp = new SanPham
                        {
                            SanPhamID = reader.GetInt32(0),
                            TenSanPham = reader.GetString(1),
                            NongDo = (float)reader.GetDouble(2),
                            Gia = reader.GetDecimal(3),
                            SoLuong = reader.GetInt32(4)
                        };
                    }
                }
            }
            return sp;
        }
        public int InsertDonHang(int khachHangID, decimal tongTien)
        {
            string query = "INSERT INTO DonHang (KhachHangID, NgayDat, TongTien) " +
                           "VALUES (@khId, GETDATE(), @tongTien); " +
                           "SELECT SCOPE_IDENTITY();";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@khId", khachHangID);
                cmd.Parameters.AddWithValue("@tongTien", tongTien);
                conn.Open();

                object result = cmd.ExecuteScalar();
                return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : -1;
            }
        }
        public void InsertChiTietDonHang(int donHangId, List<CartItem> items)
        {
            string query = "INSERT INTO CTDonHang (DonHangID, SanPhamID, SoLuong, DonGia) VALUES (@dhId, @spId, @sl, @giaBan)";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                foreach (var item in items)
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@dhId", donHangId);
                        cmd.Parameters.AddWithValue("@spId", item.SanPhamID);
                        cmd.Parameters.AddWithValue("@sl", item.SoLuong);
                        cmd.Parameters.AddWithValue("@giaBan", item.GiaBan);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
        public void UpdateProductInventory(int sanPhamID, int soLuongDaBan)
        {
            string query = "UPDATE SanPham SET SoLuong = SoLuong - @slDaBan WHERE SanPhamID = @spId";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@slDaBan", soLuongDaBan);
                cmd.Parameters.AddWithValue("@spId", sanPhamID);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public string ChangePassword(int khachHangID, string oldPass, string newPass)
        {
            string checkQuery = "SELECT MatKhau FROM KhachHang WHERE KhachHangID = @id";
            string updateQuery = "UPDATE KhachHang SET MatKhau = @newPass WHERE KhachHangID = @id AND MatKhau = @oldPass";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@id", khachHangID);
                        string currentPass = checkCmd.ExecuteScalar()?.ToString();

                        if (currentPass != oldPass)
                        {
                            return "Mật khẩu cũ không đúng. Vui lòng kiểm tra lại.";
                        }
                    }
                    using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@newPass", newPass);
                        updateCmd.Parameters.AddWithValue("@id", khachHangID);
                        updateCmd.Parameters.AddWithValue("@oldPass", oldPass);

                        int rowsAffected = updateCmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            return "SUCCESS";
                        }
                        else
                        {
                            return "Không thể cập nhật mật khẩu. Vui lòng thử lại.";
                        }
                    }
                }
                catch (Exception ex)
                {
                    return "Lỗi database: " + ex.Message;
                }
            }
        }
        public List<OrderHeader> GetOrderHeadersByCustomerId(int khachHangID)
        {
            List<OrderHeader> list = new List<OrderHeader>();
            string query = "SELECT DonHangID, NgayDat, TongTien FROM DonHang WHERE KhachHangID = @khId ORDER BY NgayDat DESC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@khId", khachHangID);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new OrderHeader
                        {
                            DonHangID = reader.GetInt32(0),
                            NgayDat = reader.GetDateTime(1),
                            TongTien = reader.GetDecimal(2)
                        });
                    }
                }
            }
            return list;
        }
        public List<OrderDetail> GetOrderDetailsByOrderId(int donHangID)
        {
            List<OrderDetail> list = new List<OrderDetail>();
            string query = @"
                                SELECT CT.SoLuong, CT.DonGia, SP.TenSanPham
                                FROM CTDonHang CT
                                INNER JOIN SanPham SP ON CT.SanPhamID = SP.SanPhamID
                                WHERE CT.DonHangID = @dhId";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@dhId", donHangID);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new OrderDetail
                        {
                            TenSanPham = reader.GetString(2),
                            SoLuong = reader.GetInt32(0),
                            DonGia = reader.GetDecimal(1),
                            DonHangID = donHangID
                        });
                    }
                }
            }
            return list;
        }
        public class LoaiRuou
        {
            public int LoaiID { get; set; }
            public string TenLoai { get; set; }
        }

        public List<LoaiRuou> GetCategories()
        {
            List<LoaiRuou> categories = new List<LoaiRuou>();
            string query = "SELECT LoaiID, TenLoai FROM LoaiRuou";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categories.Add(new LoaiRuou
                        {
                            LoaiID = reader.GetInt32(0),
                            TenLoai = reader.GetString(1)
                        });
                    }
                }
            }
            return categories;
        }
        public bool SaveProduct(SanPham sp)
        {
            string query;
            if (sp.SanPhamID == 0)
            {
                query = @"INSERT INTO SanPham (TenSanPham, LoaiID, NongDo, Gia, SoLuong, HinhAnh, MoTa) 
                  VALUES (@ten, @loaiId, @nongDo, @gia, @sl, @hinhAnh, @moTa)";
            }
            else
            {
                query = @"UPDATE SanPham SET TenSanPham = @ten, LoaiID = @loaiId, NongDo = @nongDo, 
                  Gia = @gia, SoLuong = @sl, HinhAnh = @hinhAnh, MoTa = @moTa 
                  WHERE SanPhamID = @id";
            }
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ten", sp.TenSanPham);
                cmd.Parameters.AddWithValue("@loaiId", sp.LoaiID);
                cmd.Parameters.AddWithValue("@nongDo", sp.NongDo);
                cmd.Parameters.AddWithValue("@gia", sp.Gia);
                cmd.Parameters.AddWithValue("@sl", sp.SoLuong);
                cmd.Parameters.AddWithValue("@hinhAnh", sp.HinhAnh ?? (object)DBNull.Value); // Xử lý null
                cmd.Parameters.AddWithValue("@moTa", sp.MoTa ?? (object)DBNull.Value);

                if (sp.SanPhamID != 0)
                {
                    cmd.Parameters.AddWithValue("@id", sp.SanPhamID);
                }

                try
                {
                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi Database khi lưu sản phẩm: " + ex.Message);
                    return false;
                }
            }
        }
        public bool DeleteProduct(int sanPhamID)
        {
            string query = "DELETE FROM SanPham WHERE SanPhamID = @id";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", sanPhamID);
                try
                {
                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi Database: Sản phẩm này có thể đang tồn tại trong Chi tiết Đơn hàng hoặc Giỏ hàng và không thể xóa.", "Lỗi Xóa");
                    return false;
                }
            }
        }
        public List<OrderHeaderAdmin> GetAdminOrderHeaders()
        {
            List<OrderHeaderAdmin> list = new List<OrderHeaderAdmin>();
            string query = @"SELECT 
                                    DH.DonHangID, 
                                    KH.HoTen, 
                                    DH.NgayDat, 
                                    DH.TongTien
                            FROM DonHang DH
                            INNER JOIN KhachHang KH ON DH.KhachHangID = KH.KhachHangID
                            ORDER BY DH.NgayDat DESC";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new OrderHeaderAdmin
                        {
                            DonHangID = reader.GetInt32(0),
                            HoTenKhachHang = reader.GetString(1),
                            NgayDat = reader.GetDateTime(2),
                            TongTien = reader.GetDecimal(3)
                        });
                    }
                }
            }
            return list;
        }
        public bool DeleteOrder(int donHangID)
        {
            string deleteDetailsQuery = "DELETE FROM CTDonHang WHERE DonHangID = @id";
            string deleteHeaderQuery = "DELETE FROM DonHang WHERE DonHangID = @id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction(); // Bắt đầu giao dịch
                try
                {
                    using (SqlCommand cmdDetails = new SqlCommand(deleteDetailsQuery, conn, transaction))
                    {
                        cmdDetails.Parameters.AddWithValue("@id", donHangID);
                        cmdDetails.ExecuteNonQuery();
                    }
                    using (SqlCommand cmdHeader = new SqlCommand(deleteHeaderQuery, conn, transaction))
                    {
                        cmdHeader.Parameters.AddWithValue("@id", donHangID);
                        cmdHeader.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Lỗi Database khi xóa đơn hàng: " + ex.Message, "Lỗi Xóa");
                    return false;
                }
            }
        }
        public List<KhachHang> GetAllCustomers()
        {
            List<KhachHang> list = new List<KhachHang>();

            string query = @"SELECT KhachHangID, HoTen, Sdt, DiaChi, TaiKhoan, MatKhau, NgaySinh, PhanQuyen 
                                FROM KhachHang
                                ORDER BY KhachHangID ASC";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new KhachHang
                        {
                            KhachHangID = reader.GetInt32(0),
                            HoTen = reader.GetString(1),
                            Sdt = reader.GetString(2),
                            DiaChi = reader.GetString(3),
                            TaiKhoan = reader.GetString(4),
                            MatKhau = reader.GetString(5),
                            NgaySinh = reader.GetDateTime(6),
                            PhanQuyen = reader.GetString(7)
                            
                        });
                    }
                }
            }
            return list;
        }
        public bool DeleteCustomer(int khachHangID)
        {
            string query = "DELETE FROM KhachHang WHERE KhachHangID = @id";
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", khachHangID);
                try
                {
                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa khách hàng: " + ex.Message);
                    return false;
                }
            }
        }
        public bool SaveCustomer(KhachHang kh)
        {
            string query = @"UPDATE KhachHang SET 
                            HoTen = @hoten, 
                            Sdt = @sdt, 
                            DiaChi = @diachi, 
                            MatKhau = @matkhau,
                            NgaySinh = @ngaysinh,
                            PhanQuyen = @phanquyen
                        WHERE KhachHangID = @id";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@hoten", kh.HoTen);
                cmd.Parameters.AddWithValue("@sdt", kh.Sdt);
                cmd.Parameters.AddWithValue("@diachi", kh.DiaChi);
                cmd.Parameters.AddWithValue("@matkhau", kh.MatKhau);
                cmd.Parameters.AddWithValue("@ngaysinh", kh.NgaySinh);
                cmd.Parameters.AddWithValue("@phanquyen", kh.PhanQuyen);
                cmd.Parameters.AddWithValue("@id", kh.KhachHangID);

                try
                {
                    conn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi cập nhật khách hàng: " + ex.Message);
                    return false;
                }
            }
        }





    }
}
