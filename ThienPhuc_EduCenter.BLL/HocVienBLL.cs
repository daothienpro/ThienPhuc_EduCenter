using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ThienPhuc_EduCenter.DTO;
using ThienPhuc_EduCenter.DAL;
using System.Collections.Generic;

namespace ThienPhuc_EduCenter.BLL
{
    public class HocVienBLL
    {
        HocVienDAL dal = new HocVienDAL();
        LopHocBLL lopBLL = new LopHocBLL(); // Gọi BLL của Lớp học để check chéo

        public string KiemTraVaoThemHocVien(HocVien hv)
        {
            if (string.IsNullOrWhiteSpace(hv.TenHocVien)) return "Tên không được bỏ trống!";
            if (string.IsNullOrWhiteSpace(hv.SoDienThoai) || hv.SoDienThoai.Length < 10)
                return "Số điện thoại không hợp lệ!";

            return dal.ThemHocVien(hv) ? "Thêm học viên thành công!" : "Lỗi Database!";
        }

        public string XepLop(string maHocVien, string maLop)
        {
            // 1. Kiểm tra lớp còn chỗ không (Cross-BLL validation)
            if (!lopBLL.ChoPhepThemHocVien(maLop))
            {
                return "Lớp này đã đủ sĩ số tối đa, không thể thêm!";
            }

            // 2. Kiểm tra xem học viên đã nằm trong lớp này chưa
            if (dal.KiemTraHocVienDaTrongLop(maHocVien, maLop))
            {
                return "Học viên này đã được xếp vào lớp từ trước!";
            }

            // 3. Hợp lệ thì gọi DAL lưu xuống bảng ChiTietDangKy
            return dal.DangKyLop(maHocVien, maLop) ? "Xếp lớp thành công!" : "Lỗi hệ thống!";
        }
    }
}