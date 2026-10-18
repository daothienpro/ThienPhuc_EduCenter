using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using ThienPhuc_EduCenter.DTO;
using ThienPhuc_EduCenter.DAL;

namespace ThienPhuc_EduCenter.BLL
{
    public class LopHocBLL
    {
        LopHocDAL dal = new LopHocDAL();

        public string KiemTraVaTaoLop(LopHoc lop)
        {
            if (string.IsNullOrWhiteSpace(lop.TenLop))
                return "Tên lớp không được để trống!";

            if (lop.SiSoToiDa <= 0)
                return "Sĩ số tối đa phải lớn hơn 0!";

            if (lop.MucHocPhi < 0)
                return "Học phí không được âm!";

            if (lop.NgayKhaiGiang < System.DateTime.Now.Date)
                return "Ngày khai giảng không được nhỏ hơn ngày hiện tại!";

            bool ketQua = dal.TaoLopHoc(lop);
            return ketQua ? "Tạo lớp thành công!" : "Lỗi hệ thống khi lưu Database!";
        }

        // Logic check sĩ số để BLL Học Viên gọi
        public bool ChoPhepThemHocVien(string maLop)
        {
            int siSoHienTai = dal.DemSoHocVienTrongLop(maLop);
            int siSoToiDa = dal.LaySiSoToiDa(maLop);

            return siSoHienTai < siSoToiDa;
        }
    }
}