using System;
using System.Data;
using ThienPhuc_EduCenter.DTO;
using ThienPhuc_EduCenter.DAL;

namespace ThienPhuc_EduCenter.BLL
{
    public class HocVienBLL
    {
        HocVienDAL dal = new HocVienDAL();

        // Khai báo thêm 2 class này để phối hợp logic check nợ
        ChiTietDangKyDAL ctdkDal = new ChiTietDangKyDAL();
        PhieuThuBLL ptBll = new PhieuThuBLL();

        public DataTable LayDanhSach()
        {
            return dal.LayDanhSachHocVien();
        }

        public string KiemTraVaoThemHocVien(HocVien hv)
        {
            if (string.IsNullOrWhiteSpace(hv.MaHocVien)) return "Mã học viên không được trống!";
            if (string.IsNullOrWhiteSpace(hv.HoTen)) return "Tên học viên không được trống!";
            if (string.IsNullOrWhiteSpace(hv.SoDienThoai) || hv.SoDienThoai.Length < 10)
                return "Số điện thoại phải từ 10 số trở lên!";

            bool ketQua = dal.ThemHocVien(hv);
            return ketQua ? "Thêm thành công!" : "Lỗi hệ thống khi lưu Database!";
        }

        public string KiemTraVaSuaHocVien(HocVien hv)
        {
            if (string.IsNullOrWhiteSpace(hv.HoTen)) return "Tên không được trống!";
            if (string.IsNullOrWhiteSpace(hv.SoDienThoai) || hv.SoDienThoai.Length < 10)
                return "Số điện thoại phải từ 10 số trở lên!";

            bool ketQua = dal.SuaHocVien(hv);
            return ketQua ? "Sửa thành công!" : "Lỗi khi cập nhật!";
        }

        public string XoaHocVien(string maHocVien)
        {
            // Bước 1: Lấy danh sách tất cả các lớp mà học viên này đang học
            DataTable dtLop = ctdkDal.LayCacLopCuaHocVien(maHocVien);

            // Bước 2: Duyệt từng lớp, ném vào PhieuThuBLL để check công nợ
            foreach (DataRow row in dtLop.Rows)
            {
                string maLop = row["MaLop"].ToString() ?? "";
                decimal noCong = ptBll.TinhCongNo(maHocVien, maLop);

                if (noCong > 0)
                {
                    return $"Từ chối xóa! Học viên đang còn nợ {noCong:N0} VNĐ ở lớp {maLop}.";
                }
            }

            // Bước 3: Nếu vòng lặp trót lọt (không nợ đồng nào), tiến hành xóa
            return dal.XoaHocVien(maHocVien) ? "Xóa học viên thành công!" : "Không tìm thấy mã học viên để xóa!";
        }
    }
}