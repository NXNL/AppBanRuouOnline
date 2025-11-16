using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL.Models
{
    public class OrderHeader
    {
        public int DonHangID { get; set; }
        public DateTime NgayDat { get; set; }
        public decimal TongTien { get; set; }
        //public string TrangThai { get; set; }
    }
}
