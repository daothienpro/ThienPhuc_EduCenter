using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThienPhuc_EduCenter.DTO
{
    public class HocVien
    {
        public string MaHocVien { get; set; }
        public string TenHocVien { get; set; }
        public DateTime NgaySinh { get; set; }
        public string SoDienThoai { get; set; }
        public string DiaChi { get; set; }
        // Trạng thái: "Đang học", "Bảo lưu", "Đã nghỉ"
        public string TrangThai { get; set; }
    }
}
