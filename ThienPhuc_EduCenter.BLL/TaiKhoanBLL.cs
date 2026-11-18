using System;
using ThienPhuc_EduCenter.DAL;
using ThienPhuc_EduCenter.DTO;

namespace ThienPhuc_EduCenter.BLL
{
    public class TaiKhoanBLL
    {
        TaiKhoanDAL dal = new TaiKhoanDAL();

        // Biến lưu phiên đăng nhập toàn cục (null = chưa đăng nhập)
        public static TaiKhoan? TaiKhoanHienTai { get; private set; }

        // Mã khôi phục dùng cho chức năng Quên mật khẩu (không cần nhớ pass cũ)
        private const string MA_KHOI_PHUC_HE_THONG = "THIENPHUC2026";

        public TaiKhoan? DangNhap(string tenDangNhap, string matKhau, out string thongBao)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap))
            {
                thongBao = "Vui lòng nhập tên đăng nhập!";
                return null;
            }
            if (string.IsNullOrWhiteSpace(matKhau))
            {
                thongBao = "Vui lòng nhập mật khẩu!";
                return null;
            }

            try
            {
                TaiKhoan? tk = dal.LayTaiKhoan(tenDangNhap.Trim());

                if (tk == null || tk.MatKhau != matKhau)
                {
                    thongBao = "Tên đăng nhập hoặc mật khẩu không chính xác!";
                    return null;
                }

                if (!tk.TrangThai)
                {
                    thongBao = "Tài khoản này đã bị vô hiệu hóa!";
                    return null;
                }

                // Lưu phiên đăng nhập thành công
                TaiKhoanHienTai = tk;
                thongBao = "Đăng nhập thành công!";
                return tk;
            }
            catch (Exception ex)
            {
                thongBao = "Lỗi kết nối hệ thống: " + ex.Message;
                return null;
            }
        }

        // Luồng Đăng xuất: Xóa sạch phiên hiện tại
        public void DangXuat()
        {
            TaiKhoanHienTai = null;
        }

        // Luồng Đổi mật khẩu (khi đã đăng nhập và nhớ pass cũ)
        public string DoiMatKhau(string matKhauCu, string matKhauMoi, string xacNhanMatKhau)
        {
            if (TaiKhoanHienTai == null)
                return "Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại!";

            if (string.IsNullOrWhiteSpace(matKhauCu) || string.IsNullOrWhiteSpace(matKhauMoi))
                return "Vui lòng nhập đầy đủ mật khẩu cũ và mật khẩu mới!";

            if (matKhauMoi.Length < 6)
                return "Mật khẩu mới phải có ít nhất 6 ký tự!";

            if (matKhauMoi != xacNhanMatKhau)
                return "Mật khẩu xác nhận không khớp!";

            TaiKhoan? tk = dal.LayTaiKhoan(TaiKhoanHienTai.TenDangNhap);
            if (tk == null || tk.MatKhau != matKhauCu)
                return "Mật khẩu cũ không chính xác!";

            if (dal.CapNhatMatKhau(TaiKhoanHienTai.TenDangNhap, matKhauMoi))
            {
                TaiKhoanHienTai.MatKhau = matKhauMoi; // Cập nhật luôn trong phiên
                return "Đổi mật khẩu thành công!";
            }
            return "Lỗi khi cập nhật mật khẩu!";
        }

        // Luồng Quên mật khẩu (dùng ngoài màn hình DangNhap bằng Mã khôi phục)
        public string QuenMatKhau(string tenDangNhap, string maKhoiPhuc, string matKhauMoi, string xacNhanMatKhau)
        {
            if (string.IsNullOrWhiteSpace(tenDangNhap) || string.IsNullOrWhiteSpace(maKhoiPhuc) || string.IsNullOrWhiteSpace(matKhauMoi))
                return "Vui lòng nhập đầy đủ tên đăng nhập, mã khôi phục và mật khẩu mới!";

            if (maKhoiPhuc.Trim() != MA_KHOI_PHUC_HE_THONG)
                return "Mã khôi phục hệ thống không chính xác!";

            if (matKhauMoi.Length < 6)
                return "Mật khẩu mới phải có ít nhất 6 ký tự!";

            if (matKhauMoi != xacNhanMatKhau)
                return "Mật khẩu xác nhận không khớp!";

            TaiKhoan? tk = dal.LayTaiKhoan(tenDangNhap.Trim());
            if (tk == null)
                return "Tên đăng nhập không tồn tại trong hệ thống!";

            if (!tk.TrangThai)
                return "Tài khoản này đang bị khóa, không thể khôi phục!";

            return dal.CapNhatMatKhau(tk.TenDangNhap, matKhauMoi)
                ? "Khôi phục mật khẩu thành công! Vui lòng đăng nhập lại."
                : "Lỗi khi đặt lại mật khẩu!";
        }
    }
}