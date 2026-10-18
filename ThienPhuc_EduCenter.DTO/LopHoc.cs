using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThienPhuc_EduCenter.DTO
{
    public class LopHoc
    {
        public string MaLop { get; set; }
        public string TenLop { get; set; }
        public int SiSoToiDa { get; set; }
        public decimal MucHocPhi { get; set; }
        public DateTime NgayKhaiGiang { get; set; }
        public DateTime? NgayKetThuc { get; set; } // Dấu ? nghĩa là có thể null (chưa kết thúc)
        // Trạng thái: "Sắp mở", "Đang dạy", "Đã đóng"
        public string TrangThai { get; set; }
    }
}
