using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL.Models
{
    public class CartItem
    {
        public int SanPhamID { get; set; }
        public string TenSanPham { get; set; }
        public float NongDo { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuong { get; set; }
        public decimal ThanhTien
        {
            get { return GiaBan * SoLuong; }
        }
    }
}
