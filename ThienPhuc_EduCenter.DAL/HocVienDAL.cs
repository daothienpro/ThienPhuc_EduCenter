using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient; // Thư viện SQL Server chuẩn cho .NET
using ThienPhuc_EduCenter.DTO;

namespace ThienPhuc_EduCenter.DAL
{
    public class HocVienDAL
    {
        public bool ThemHocVien(DTO.HocVien hv) { return true; }
        public bool DangKyLop(string maHocVien, string maLop) { return true; }
        public bool KiemTraHocVienDaTrongLop(string maHocVien, string maLop) { return false; } // Giả sử chưa học
    }
}