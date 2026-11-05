using System;

namespace ThienPhuc_EduCenter.DTO
{
    public class HocVien
    {
        public string MaHocVien { get; set; } = "";
        public string HoTen { get; set; } = "";
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; } = "";
        public string SoDienThoai { get; set; } = "";
        public string DiaChi { get; set; } = "";
        public string TruongHoc { get; set; } = "";
        public string LopTaiTruong { get; set; } = "";
        public string HoTenPhuHuynh { get; set; } = "";
        public string SoDienThoaiPhuHuynh { get; set; } = "";
        public DateTime NgayNhapHoc { get; set; }
        public string TrangThai { get; set; } = "";
    }
}