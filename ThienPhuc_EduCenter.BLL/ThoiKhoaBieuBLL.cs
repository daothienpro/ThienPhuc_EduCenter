using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThienPhuc_EduCenter.DTO;
using ThienPhuc_EduCenter.DAL;

namespace ThienPhuc_EduCenter.BLL
{
    public class ThoiKhoaBieuBLL
    {
        ThoiKhoaBieuDAL dal = new ThoiKhoaBieuDAL();

        public string TaoLichHoc(ThoiKhoaBieu tkbMoi)
        {
            if (tkbMoi.GioBatDau >= tkbMoi.GioKetThuc)
                return "Giờ kết thúc phải lớn hơn giờ bắt đầu!";

            // Lấy tất cả các lịch học trong cùng một THỨ của cái PHÒNG và GIÁO VIÊN đó
            List<ThoiKhoaBieu> dsLichCu = dal.LayLichTheoPhongVaGiaoVien(tkbMoi.PhongHoc, tkbMoi.GiaoVien, tkbMoi.ThuTrongTuan);

            // Duyệt từng lịch cũ để check thuật toán giao thời gian
            foreach (var tkbCu in dsLichCu)
            {
                // 1. Check trùng giờ (đã đúng)
                bool trungGio = tkbMoi.GioBatDau < tkbCu.GioKetThuc && tkbMoi.GioKetThuc > tkbCu.GioBatDau;

                // 2. Check trùng ngày học (Nếu NgayKetThuc null thì coi như học mãi mãi)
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

            // Nếu vòng lặp chạy xong mà không bị return (không trùng), tiến hành lưu
            return dal.ThemTKB(tkbMoi) ? "Lưu thời khóa biểu thành công!" : "Lỗi lưu DB!";
        }
    }
}