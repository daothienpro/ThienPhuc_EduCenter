using System;
using System.Data; // Bắt buộc phải có để dùng DataTable
using ThienPhuc_EduCenter.DTO;
using ThienPhuc_EduCenter.DAL;

namespace ThienPhuc_EduCenter.BLL
{
    public class ChiTietDangKyBLL
    {
        ChiTietDangKyDAL dal = new ChiTietDangKyDAL();
        LopHocDAL lopHocDal = new LopHocDAL(); // Gọi DAL của Lớp Học sang để xài ké

        public string GhiDanhHocVien(ChiTietDangKy ctdk)
        {
            if (string.IsNullOrWhiteSpace(ctdk.MaChiTietDK)) return "Mã đăng ký không được để trống!";
            if (string.IsNullOrWhiteSpace(ctdk.MaHocVien)) return "Chưa chọn học viên!";
            if (string.IsNullOrWhiteSpace(ctdk.MaLop)) return "Chưa chọn lớp học!";

            // 1. Chặn đăng ký trùng lớp
            if (dal.KiemTraDaGhiDanh(ctdk.MaHocVien, ctdk.MaLop))
            {
                return "Lỗi: Học viên này đã được xếp vào lớp học này từ trước!";
            }

            // 2. CHẶN LỚP ĐÃ ĐẦY (So sánh sĩ số)
            DataTable dtLop = lopHocDal.LayThongTinLop(ctdk.MaLop);
            if (dtLop.Rows.Count > 0)
            {
                int hienTai = Convert.ToInt32(dtLop.Rows[0]["SiSoHienTai"]);
                int toiDa = Convert.ToInt32(dtLop.Rows[0]["SiSoToiDa"]);

                if (hienTai >= toiDa)
                {
                    return "Từ chối ghi danh! Lớp đã đủ sĩ số tối đa.";
                }
            }
            else
            {
                return "Lỗi: Không tìm thấy thông tin lớp học này trong hệ thống!";
            }

            // 3. Tiến hành Lưu và Tăng sĩ số
            try
            {
                bool ketQua = dal.ThemDangKy(ctdk);
                if (ketQua)
                {
                    // Tăng sĩ số hiện tại lên +1 ở Database
                    lopHocDal.TangSiSoHienTai(ctdk.MaLop);
                    return "Ghi danh thành công!";
                }
                return "Lỗi lưu dữ liệu xếp lớp!";
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                if (ex.Number == 2627) return "Lỗi: Mã ghi danh này đã tồn tại!";
                return "Lỗi Database: " + ex.Message;
            }
        }
    }
}