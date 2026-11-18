using System;
using System.Data;
using Microsoft.Data.SqlClient;
using ThienPhuc_EduCenter.DTO;

namespace ThienPhuc_EduCenter.DAL
{
    public class TaiKhoanDAL
    {
        DataProvider provider = new DataProvider();

        // 1. Lấy thông tin tài khoản theo Tên đăng nhập
        public TaiKhoan? LayTaiKhoan(string tenDangNhap)
        {
            string query = "SELECT TenDangNhap, MatKhau, HoTenHienThi, TrangThai FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap";
            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@TenDangNhap", tenDangNhap)
            };

            DataTable dt = provider.ExecuteQuery(query, param);
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new TaiKhoan
                {
                    TenDangNhap = row["TenDangNhap"].ToString() ?? "",
                    MatKhau = row["MatKhau"].ToString() ?? "",
                    HoTenHienThi = row["HoTenHienThi"].ToString() ?? "",
                    TrangThai = Convert.ToBoolean(row["TrangThai"])
                };
            }
            return null;
        }

        // 2. Cập nhật mật khẩu mới
        public bool CapNhatMatKhau(string tenDangNhap, string matKhauMoi)
        {
            string query = "UPDATE TaiKhoan SET MatKhau = @MatKhauMoi WHERE TenDangNhap = @TenDangNhap";
            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@TenDangNhap", tenDangNhap),
                new SqlParameter("@MatKhauMoi", matKhauMoi)
            };

            return provider.ExecuteNonQuery(query, param) > 0;
        }
    }
}