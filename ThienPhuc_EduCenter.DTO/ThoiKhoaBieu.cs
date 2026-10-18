using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThienPhuc_EduCenter.DTO
{
    public class ThoiKhoaBieu
    {
        public int MaTKB { get; set; } // ID tự tăng
        public string MaLop { get; set; }
        public string PhongHoc { get; set; }
        public string GiaoVien { get; set; }
        public string ThuTrongTuan { get; set; } // "Thứ 2", "Thứ 3"...
        public TimeSpan GioBatDau { get; set; }
        public TimeSpan GioKetThuc { get; set; }
    }
}
