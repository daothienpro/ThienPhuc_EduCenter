using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using ThienPhuc_EduCenter.DTO;

namespace ThienPhuc_EduCenter.DAL
{
    public class HocVienDAL
    {
        DataProvider provider = new DataProvider();

        // 1. Hàm Lấy Toàn Bộ Danh Sách Học Viên
        public DataTable LayDanhSachHocVien()
        {
            string query = "SELECT * FROM HocVien";
            return provider.ExecuteQuery(query);
        }

        // 2. Hàm Thêm Học Viên Mới
        public bool ThemHocVien(HocVien hv)
        {
            string query = "INSERT INTO HocVien(MaHocVien, HoTen, NgaySinh, GioiTinh, SoDienThoai, DiaChi, TruongHoc, LopTaiTruong, HoTenPhuHuynh, SoDienThoaiPhuHuynh, NgayNhapHoc, TrangThai) " +
                           "VALUES (@MaHocVien, @HoTen, @NgaySinh, @GioiTinh, @SoDienThoai, @DiaChi, @TruongHoc, @LopTaiTruong, @HoTenPhuHuynh, @SoDienThoaiPhuHuynh, @NgayNhapHoc, @TrangThai)";

            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@MaHocVien", hv.MaHocVien ?? (object)DBNull.Value),
                new SqlParameter("@HoTen", hv.HoTen ?? (object)DBNull.Value),
                new SqlParameter("@NgaySinh", hv.NgaySinh),
                new SqlParameter("@GioiTinh", hv.GioiTinh ?? (object)DBNull.Value),
                new SqlParameter("@SoDienThoai", hv.SoDienThoai ?? (object)DBNull.Value),
                new SqlParameter("@DiaChi", hv.DiaChi ?? (object)DBNull.Value),
                new SqlParameter("@TruongHoc", hv.TruongHoc ?? (object)DBNull.Value),
                new SqlParameter("@LopTaiTruong", hv.LopTaiTruong ?? (object)DBNull.Value),
                new SqlParameter("@HoTenPhuHuynh", hv.HoTenPhuHuynh ?? (object)DBNull.Value),
                new SqlParameter("@SoDienThoaiPhuHuynh", hv.SoDienThoaiPhuHuynh ?? (object)DBNull.Value),
                new SqlParameter("@NgayNhapHoc", hv.NgayNhapHoc),
                new SqlParameter("@TrangThai", hv.TrangThai ?? (object)DBNull.Value)
            };

            int result = provider.ExecuteNonQuery(query, param);
            return result > 0;
        }

        // 3. Hàm Sửa (Cập nhật) Thông Tin Học Viên
        public bool SuaHocVien(HocVien hv)
        {
            string query = "UPDATE HocVien SET HoTen = @HoTen, NgaySinh = @NgaySinh, GioiTinh = @GioiTinh, SoDienThoai = @SoDienThoai, " +
                           "DiaChi = @DiaChi, TruongHoc = @TruongHoc, LopTaiTruong = @LopTaiTruong, HoTenPhuHuynh = @HoTenPhuHuynh, " +
                           "SoDienThoaiPhuHuynh = @SoDienThoaiPhuHuynh, TrangThai = @TrangThai WHERE MaHocVien = @MaHocVien";

            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@MaHocVien", hv.MaHocVien ?? (object)DBNull.Value),
                new SqlParameter("@HoTen", hv.HoTen ?? (object)DBNull.Value),
                new SqlParameter("@NgaySinh", hv.NgaySinh),
                new SqlParameter("@GioiTinh", hv.GioiTinh ?? (object)DBNull.Value),
                new SqlParameter("@SoDienThoai", hv.SoDienThoai ?? (object)DBNull.Value),
                new SqlParameter("@DiaChi", hv.DiaChi ?? (object)DBNull.Value),
                new SqlParameter("@TruongHoc", hv.TruongHoc ?? (object)DBNull.Value),
                new SqlParameter("@LopTaiTruong", hv.LopTaiTruong ?? (object)DBNull.Value),
                new SqlParameter("@HoTenPhuHuynh", hv.HoTenPhuHuynh ?? (object)DBNull.Value),
                new SqlParameter("@SoDienThoaiPhuHuynh", hv.SoDienThoaiPhuHuynh ?? (object)DBNull.Value),
                new SqlParameter("@TrangThai", hv.TrangThai ?? (object)DBNull.Value)
            };

            int result = provider.ExecuteNonQuery(query, param);
            return result > 0;
        }

        // 4. Hàm Xóa Học Viên
        public bool XoaHocVien(string maHocVien)
        {
            string query = "DELETE FROM HocVien WHERE MaHocVien = @MaHocVien";
            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@MaHocVien", maHocVien)
            };

            int result = provider.ExecuteNonQuery(query, param);
            return result > 0;
        }
    }
}