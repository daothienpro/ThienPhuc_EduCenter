using System;

namespace ThienPhuc_EduCenter.DTO
{
    public class PhieuThu
    {
        public string MaPhieuThu { get; set; } = "";
        public string MaHocVien { get; set; } = "";
        public string MaLop { get; set; } = "";
        public string KyHoc { get; set; } = "";
        public decimal HocPhiPhaiDong { get; set; }
        public decimal SoTienDaDong { get; set; }
        public decimal SoTienConThieu { get; set; }
        public DateTime? NgayThanhToan { get; set; }
        public string PhuongThucThanhToan { get; set; } = "";
        public string TrangThai { get; set; } = "";
    }
}