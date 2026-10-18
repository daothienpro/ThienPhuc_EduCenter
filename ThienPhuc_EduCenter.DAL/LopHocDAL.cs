using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThienPhuc_EduCenter.DAL
{
    public class LopHocDAL
    {
        public bool TaoLopHoc(DTO.LopHoc lop) { return true; }
        public int DemSoHocVienTrongLop(string maLop) { return 10; } // Giả sử lớp đang có 10 người
        public int LaySiSoToiDa(string maLop) { return 20; } // Giả sử sĩ số max là 20
        public decimal LayHocPhiCuaLop(string maLop) { return 500000; }
    }
}