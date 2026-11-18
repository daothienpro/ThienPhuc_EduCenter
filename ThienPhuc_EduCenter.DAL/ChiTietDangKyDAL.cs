using System;
using System.Data;
using Microsoft.Data.SqlClient;
using ThienPhuc_EduCenter.DTO;

namespace ThienPhuc_EduCenter.DAL
{
    public class ChiTietDangKyDAL
    {
        DataProvider provider = new DataProvider();

        // 1. Thêm ghi danh mới
        public bool ThemDangKy(ChiTietDangKy ctdk)
        {
            string query = "INSERT INTO ChiTietDangKy(MaChiTietDK, MaHocVien, MaLop, NgayBatDau, NgayKetThuc, TrangThaiHocTap) " +
                           "VALUES (@MaChiTietDK, @MaHocVien, @MaLop, @NgayBatDau, @NgayKetThuc, @TrangThaiHocTap)";

            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@MaChiTietDK", ctdk.MaChiTietDK ?? (object)DBNull.Value),
                new SqlParameter("@MaHocVien", ctdk.MaHocVien ?? (object)DBNull.Value),
                new SqlParameter("@MaLop", ctdk.MaLop ?? (object)DBNull.Value),
                new SqlParameter("@NgayBatDau", ctdk.NgayBatDau.HasValue ? ctdk.NgayBatDau.Value : (object)DBNull.Value),
                new SqlParameter("@NgayKetThuc", ctdk.NgayKetThuc.HasValue ? ctdk.NgayKetThuc.Value : (object)DBNull.Value),
                new SqlParameter("@TrangThaiHocTap", ctdk.TrangThaiHocTap ?? (object)DBNull.Value)
            };

            return provider.ExecuteNonQuery(query, param) > 0;
        }

        // 2. Kiểm tra chống trùng (Học viên đã học lớp này chưa)
        public bool KiemTraDangKy(string maHocVien, string maLop)
        {
            string query = "SELECT COUNT(*) FROM ChiTietDangKy WHERE MaHocVien = @MaHocVien AND MaLop = @MaLop";
            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@MaHocVien", maHocVien),
                new SqlParameter("@MaLop", maLop)
            };

            DataTable dt = provider.ExecuteQuery(query, param);
            return Convert.ToInt32(dt.Rows[0][0]) > 0;
        }

        // 3. Lấy danh sách các Mã Lớp mà 1 Học viên đang theo học (Dùng để check nợ sau này)
        public DataTable LayCacLopCuaHocVien(string maHocVien)
        {
            string query = "SELECT MaLop FROM ChiTietDangKy WHERE MaHocVien = @MaHocVien";
            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@MaHocVien", maHocVien)
            };
            return provider.ExecuteQuery(query, param);
        }

        // 4. Xóa ghi danh (Dùng cho chức năng Hủy ghi danh)
        public bool XoaDangKy(string maHocVien, string maLop)
        {
            string query = "DELETE FROM ChiTietDangKy WHERE MaHocVien = @MaHocVien AND MaLop = @MaLop";
            SqlParameter[] param = new SqlParameter[]
            {
        new SqlParameter("@MaHocVien", maHocVien),
        new SqlParameter("@MaLop", maLop)
            };
            return provider.ExecuteNonQuery(query, param) > 0;
        }

        // 5. Lấy danh sách học viên đang học trong 1 lớp cụ thể
        public DataTable LayDanhSachHocVienTrongLop(string maLop)
        {
            string query = @"SELECT dk.MaChiTietDK, hv.MaHocVien, hv.HoTen, hv.SoDienThoai, dk.NgayBatDau, dk.TrangThaiHocTap 
                     FROM ChiTietDangKy dk 
                     JOIN HocVien hv ON dk.MaHocVien = hv.MaHocVien 
                     WHERE dk.MaLop = @MaLop";
            SqlParameter[] param = new SqlParameter[]
            {
        new SqlParameter("@MaLop", maLop)
            };
            return provider.ExecuteQuery(query, param);
        }
    }
}