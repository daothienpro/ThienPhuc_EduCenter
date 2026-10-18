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
                if (tkbMoi.GioBatDau < tkbCu.GioKetThuc && tkbMoi.GioKetThuc > tkbCu.GioBatDau)
                {
                    return $"Lỗi trùng lịch! Giáo viên/Phòng đang vướng lớp {tkbCu.MaLop} (Từ {tkbCu.GioBatDau} đến {tkbCu.GioKetThuc}).";
                }
            }

            // Nếu vòng lặp chạy xong mà không bị return (không trùng), tiến hành lưu
            return dal.ThemTKB(tkbMoi) ? "Lưu thời khóa biểu thành công!" : "Lỗi lưu DB!";
        }
    }
}