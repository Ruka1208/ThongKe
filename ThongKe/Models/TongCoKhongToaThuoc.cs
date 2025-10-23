using System.Collections.Generic;

namespace ThongKe.Models
{
    public class TongCoKhongToaThuoc
    {
        public string TenPhongKham { get; set; }
        public List<BacSiToaThuoc> DanhSach { get; set; }
        public int TongCoToaThuoc { get; set; }
        public int TongKhongCoToaThuoc { get; set; }
    }
}
