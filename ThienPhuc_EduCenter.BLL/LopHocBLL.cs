using System;
using System.Data;
using ThienPhuc_EduCenter.DTO;
using ThienPhuc_EduCenter.DAL;

namespace ThienPhuc_EduCenter.BLL
{
    public class LopHocBLL
    {
        LopHocDAL dal = new LopHocDAL();

        public DataTable LayDanhSach()
        {
            return dal.LayDanhSachLopHoc();
        }

        public string KiemTraVaThemLop(LopHoc lop)
        {
            if (string.IsNullOrWhiteSpace(lop.MaLop)) return "Mã lớp không được để trống!";
            if (string.IsNullOrWhiteSpace(lop.TenLop)) return "Tên lớp không được để trống!";
            if (lop.MucHocPhi <= 0) return "Mức học phí phải lớn hơn 0!";
            if (lop.SiSoToiDa <= 0) return "Sĩ số tối đa phải lớn hơn 0!";

            try
            {
                bool ketQua = dal.ThemLopHoc(lop);
                return ketQua ? "Thêm lớp học thành công!" : "Lỗi khi lưu lớp học xuống Database!";
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                if (ex.Number == 2627)
                {
                    return $"Lỗi: Mã lớp '{lop.MaLop}' đã tồn tại. Vui lòng nhập mã khác!";
                }
                return "Lỗi Database: " + ex.Message;
            }
        }

        public string KiemTraVaSuaLop(LopHoc lop)
        {
            if (string.IsNullOrWhiteSpace(lop.TenLop)) return "Tên lớp không được để trống!";
            if (lop.MucHocPhi <= 0) return "Mức học phí phải lớn hơn 0!";
            if (lop.SiSoToiDa <= 0) return "Sĩ số tối đa phải lớn hơn 0!";

            DataTable dtLop = dal.LayThongTinLop(lop.MaLop);
            if (dtLop.Rows.Count > 0)
            {
                int siSoThucTe = Convert.ToInt32(dtLop.Rows[0]["SiSoHienTai"]);
                if (lop.SiSoToiDa < siSoThucTe)
                    return $"Không thể giảm sĩ số tối đa xuống {lop.SiSoToiDa} vì lớp đang có {siSoThucTe} học viên!";
            }

            try
            {
                bool ketQua = dal.SualopHoc(lop);
                return ketQua ? "Cập nhật lớp thành công!" : "Lỗi khi cập nhật lớp học!";
            }
            catch (Exception ex)
            {
                return "Lỗi hệ thống: " + ex.Message;
            }
        }

        public string XoaLopHoc(string maLop)
        {
            try
            {
                return dal.XoaLopHoc(maLop) ? "Xóa lớp thành công!" : "Không tìm thấy mã lớp để xóa!";
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                if (ex.Number == 547)
                    return "Từ chối xóa! Lớp này đang có học viên ghi danh hoặc đã có lịch học.";
                return "Lỗi Database: " + ex.Message;
            }
        }
    }
}