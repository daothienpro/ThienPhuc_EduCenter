using System;
using System.Collections.Generic;
using System.Data;
using ThienPhuc_EduCenter.DAL;
using ThienPhuc_EduCenter.DTO;

namespace ThienPhuc_EduCenter.BLL
{
    public class ThoiKhoaBieuBLL
    {
        ThoiKhoaBieuDAL dal = new ThoiKhoaBieuDAL();

        public string TaoLichHoc(ThoiKhoaBieu tkbMoi)
        {
            if (string.IsNullOrWhiteSpace(tkbMoi.MaTKB))
                return "Mã thời khóa biểu không được để trống!";

            if (tkbMoi.GioBatDau >= tkbMoi.GioKetThuc)
                return "Giờ kết thúc phải lớn hơn giờ bắt đầu!";

            List<ThoiKhoaBieu> dsLichCu = dal.LayLichTheoPhongVaGiaoVien(tkbMoi.PhongHoc, tkbMoi.GiaoVien, tkbMoi.ThuTrongTuan);

            foreach (var tkbCu in dsLichCu)
            {
                bool trungGio = tkbMoi.GioBatDau < tkbCu.GioKetThuc && tkbMoi.GioKetThuc > tkbCu.GioBatDau;

                DateTime endMoi = tkbMoi.NgayKetThuc ?? DateTime.MaxValue;
                DateTime endCu = tkbCu.NgayKetThuc ?? DateTime.MaxValue;
                DateTime startMoi = tkbMoi.NgayBatDau ?? DateTime.MinValue;
                DateTime startCu = tkbCu.NgayBatDau ?? DateTime.MinValue;

                bool trungNgay = startMoi <= endCu && endMoi >= startCu;

                if (trungGio && trungNgay)
                {
                    string loi = tkbMoi.PhongHoc == tkbCu.PhongHoc ? "Phòng học" : "Giáo viên";
                    return $"Lỗi trùng lịch! {loi} đang vướng lớp {tkbCu.MaLop} (Từ {tkbCu.GioBatDau} đến {tkbCu.GioKetThuc}).";
                }
            }

            try
            {
                return dal.ThemTKB(tkbMoi) ? "Lưu thời khóa biểu thành công!" : "Lỗi lưu DB!";
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                if (ex.Number == 2627) return $"Lỗi: Mã thời khóa biểu '{tkbMoi.MaTKB}' đã tồn tại!";
                if (ex.Number == 547) return $"Lỗi: Mã lớp '{tkbMoi.MaLop}' không tồn tại!";
                return "Lỗi Database: " + ex.Message;
            }
        }

        public DataTable LayDanhSach()
        {
            return dal.LayDanhSachTKB();
        }

        public string XoaTKB(string maTKB)
        {
            if (string.IsNullOrWhiteSpace(maTKB))
                return "Vui lòng chọn lịch học cần xóa!";

            try
            {
                return dal.XoaTKB(maTKB) ? "Xóa thời khóa biểu thành công!" : "Không tìm thấy mã thời khóa biểu để xóa!";
            }
            catch (Exception ex)
            {
                return "Lỗi hệ thống: " + ex.Message;
            }
        }
    }
}