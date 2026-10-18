using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

namespace ThienPhuc_EduCenter.DAL
{
    public class ThoiKhoaBieuDAL
    {
        public bool ThemTKB(DTO.ThoiKhoaBieu tkb) { return true; }
        public List<DTO.ThoiKhoaBieu> LayLichTheoPhongVaGiaoVien(string phong, string gv, string thu)
        {
            // Trả về danh sách rỗng (Chưa có lịch nào bị trùng)
            return new List<DTO.ThoiKhoaBieu>();
        }
    }
}