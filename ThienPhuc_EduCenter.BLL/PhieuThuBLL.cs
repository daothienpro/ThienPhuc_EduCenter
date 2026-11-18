using System;
using System.Data;
using ThienPhuc_EduCenter.DTO;
using ThienPhuc_EduCenter.DAL;

namespace ThienPhuc_EduCenter.BLL
{
    public class PhieuThuBLL
    {
        PhieuThuDAL dal = new PhieuThuDAL();
        LopHocDAL lopDal = new LopHocDAL();
        ChiTietDangKyDAL ctdkDal = new ChiTietDangKyDAL();

        public decimal TinhCongNo(string maHocVien, string maLop)
        {
            decimal hocPhiGoc = lopDal.LayHocPhiCuaLop(maLop);
            decimal tongDaDong = dal.TinhTongTienDaDong(maHocVien, maLop);

            return hocPhiGoc - tongDaDong;
        }

        public string LapPhieuThu(PhieuThu pt)
        {
            if (string.IsNullOrWhiteSpace(pt.MaPhieuThu))
                return "Mã phiếu thu không được để trống!";

            if (!ctdkDal.KiemTraDangKy(pt.MaHocVien, pt.MaLop))
                return "Lỗi: Học viên này chưa được ghi danh vào lớp học trên!";

            if (pt.SoTienDaDong <= 0)
                return "Số tiền thu phải lớn hơn 0!";

            decimal noHienTai = TinhCongNo(pt.MaHocVien, pt.MaLop);
            if (pt.SoTienDaDong > noHienTai)
            {
                return $"Thu lố tiền! Học viên này chỉ còn nợ {noHienTai:N0} VNĐ.";
            }

            try
            {
                decimal hocPhiGoc = lopDal.LayHocPhiCuaLop(pt.MaLop);
                pt.HocPhiPhaiDong = hocPhiGoc;
                pt.SoTienConThieu = noHienTai - pt.SoTienDaDong;
                pt.NgayThanhToan ??= DateTime.Now;
                pt.TrangThai = (pt.SoTienConThieu == 0) ? "Đã hoàn thành" : "Đóng một phần";

                return dal.LuuPhieuThu(pt) ? "Thu tiền thành công!" : "Lỗi lưu phiếu thu!";
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                if (ex.Number == 2627) return $"Lỗi: Mã phiếu thu '{pt.MaPhieuThu}' đã tồn tại!";
                if (ex.Number == 547) return "Lỗi: Mã học viên hoặc mã lớp không tồn tại trong hệ thống!";
                return "Lỗi Database: " + ex.Message;
            }
        }

        public DataTable LayDanhSach()
        {
            return dal.LayDanhSachPhieuThu();
        }
    }
}