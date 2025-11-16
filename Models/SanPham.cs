using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL.Models
{
    public class SanPham
    {
        public int SanPhamID { get; set; }
        public string TenSanPham { get; set; }
        public int LoaiID { get; set; }
        public float NongDo { get; set; }
        public decimal Gia { get; set; }
        public int SoLuong { get; set; }
        public string HinhAnh { get; set; }
        public string MoTa { get; set; }
    }
}
