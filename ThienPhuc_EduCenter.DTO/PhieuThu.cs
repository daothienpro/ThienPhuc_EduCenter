using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThienPhuc_EduCenter.DTO
{
    public class PhieuThu
    {
        public string MaPhieuThu { get; set; }
        public string MaHocVien { get; set; }
        public string MaLop { get; set; }
        public decimal SoTienThu { get; set; }
        public DateTime NgayThu { get; set; }
        public string HinhThucThanhToan { get; set; } // "Tiền mặt", "Chuyển khoản"
        public string NguoiThu { get; set; } // Tên admin/nhân viên lập phiếu
    }
}
