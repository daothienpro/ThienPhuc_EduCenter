using System;
using ThienPhuc_EduCenter.DTO;
using ThienPhuc_EduCenter.DAL;

namespace ThienPhuc_EduCenter.BLL
{
    public class ChiTietDangKyBLL
    {
        ChiTietDangKyDAL dal = new ChiTietDangKyDAL();

        public string GhiDanhHocVien(ChiTietDangKy ctdk)
        {
            if (string.IsNullOrWhiteSpace(ctdk.MaChiTietDK)) return "Mã đăng ký không được để trống!";
            if (string.IsNullOrWhiteSpace(ctdk.MaHocVien)) return "Chưa chọn học viên!";
            if (string.IsNullOrWhiteSpace(ctdk.MaLop)) return "Chưa chọn lớp học!";

            //Chặn đăng ký trùng
            if (dal.KiemTraDaGhiDanh(ctdk.MaHocVien, ctdk.MaLop))
            {
                return "Lỗi: Học viên này đã được xếp vào lớp học này từ trước!";
            }

            return dal.ThemDangKy(ctdk) ? "Ghi danh thành công!" : "Lỗi lưu dữ liệu xếp lớp!";
        }
    }
}