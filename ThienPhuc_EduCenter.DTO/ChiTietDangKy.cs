using System;

namespace ThienPhuc_EduCenter.DTO
{
    public class ChiTietDangKy
    {
        public string MaChiTietDK { get; set; } = "";
        public string MaHocVien { get; set; } = "";
        public string MaLop { get; set; } = "";
        public DateTime? NgayBatDau { get; set; }
        public DateTime? NgayKetThuc { get; set; }
        public string TrangThaiHocTap { get; set; } = "";
    }
}