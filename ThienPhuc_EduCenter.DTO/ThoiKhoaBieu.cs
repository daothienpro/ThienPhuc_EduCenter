using System;

namespace ThienPhuc_EduCenter.DTO
{
    public class ThoiKhoaBieu
    {
        public string MaTKB { get; set; } = "";
        public string MaLop { get; set; } = "";
        public string GiaoVien { get; set; } = "";
        public string PhongHoc { get; set; } = "";
        public string ThuTrongTuan { get; set; } = "";
        public TimeSpan GioBatDau { get; set; }
        public TimeSpan GioKetThuc { get; set; }
        public DateTime? NgayBatDau { get; set; }
        public DateTime? NgayKetThuc { get; set; }
        public string TrangThai { get; set; } = "";
    }
}