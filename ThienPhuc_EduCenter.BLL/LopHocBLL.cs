using System.Data;
using ThienPhuc_EduCenter.DTO;
using ThienPhuc_EduCenter.DAL;

namespace ThienPhuc_EduCenter.BLL
{
    public class LopHocBLL
    {
        LopHocDAL dal = new LopHocDAL();

        // Lấy danh sách lớp
        public DataTable LayDanhSach()
        {
            return dal.LayDanhSachLopHoc();
        }

        // Kiểm tra logic trước khi Thêm lớp
        public string KiemTraVaThemLop(LopHoc lop)
        {
            if (string.IsNullOrWhiteSpace(lop.MaLop)) return "Mã lớp không được để trống!";
            if (string.IsNullOrWhiteSpace(lop.TenLop)) return "Tên lớp không được để trống!";
            if (lop.MucHocPhi <= 0) return "Mức học phí phải lớn hơn 0!";
            if (lop.SiSoToiDa <= 0) return "Sĩ số tối đa phải lớn hơn 0!";

            bool ketQua = dal.ThemLopHoc(lop);
            return ketQua ? "Thêm lớp học thành công!" : "Lỗi khi lưu lớp học xuống Database!";
        }

        // Kiểm tra logic trước khi Sửa lớp
        public string KiemTraVaSuaLop(LopHoc lop)
        {
            if (string.IsNullOrWhiteSpace(lop.TenLop)) return "Tên lớp không được để trống!";
            if (lop.MucHocPhi <= 0) return "Mức học phí phải lớn hơn 0!";
            if (lop.SiSoToiDa <= 0) return "Sĩ số tối đa phải lớn hơn 0!";

            bool ketQua = dal.SualopHoc(lop);
            return ketQua ? "Cập nhật lớp thành công!" : "Lỗi khi cập nhật lớp học!";
        }

        // Xóa lớp
        public string XoaLopHoc(string maLop)
        {
            return dal.XoaLopHoc(maLop) ? "Xóa lớp thành công!" : "Không tìm thấy mã lớp để xóa!";
        }
    }
}