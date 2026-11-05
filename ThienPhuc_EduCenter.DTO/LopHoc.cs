using System;

namespace ThienPhuc_EduCenter.DTO
{
    public class LopHoc
    {
        public string MaLop { get; set; } = "";
        public string TenLop { get; set; } = "";
        public string MonHoc { get; set; } = "";
        public string KhoiHoc { get; set; } = "";
        public string GiaoVien { get; set; } = "";
        public decimal MucHocPhi { get; set; }
        public int SiSoToiDa { get; set; }
        public int SiSoHienTai { get; set; }
        public DateTime NgayKhaiGiang { get; set; }
        // Có dấu ? vì ngày kết thúc có thể chưa có (Null) dưới Database
        public DateTime? NgayKetThuc { get; set; }
        public string PhongHoc { get; set; } = "";
        public string TrangThai { get; set; } = "";
    }
}