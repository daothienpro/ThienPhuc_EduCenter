using System;
using System.Data;
using Microsoft.Data.SqlClient;
using ThienPhuc_EduCenter.DTO;

namespace ThienPhuc_EduCenter.DAL
{
    public class PhieuThuDAL
    {
        DataProvider provider = new DataProvider();

        // 1. Tính tổng số tiền học viên đã đóng cho 1 lớp cụ thể
        public decimal TinhTongTienDaDong(string maHocVien, string maLop)
        {
            // Dùng ISNULL để nếu chưa đóng lần nào thì SQL trả về 0 thay vì NULL gây lỗi code
            string query = "SELECT ISNULL(SUM(SoTienDaDong), 0) FROM PhieuThu WHERE MaHocVien = @MaHocVien AND MaLop = @MaLop";

            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@MaHocVien", maHocVien),
                new SqlParameter("@MaLop", maLop)
            };

            DataTable dt = provider.ExecuteQuery(query, param);

            if (dt.Rows.Count > 0)
            {
                return Convert.ToDecimal(dt.Rows[0][0]);
            }
            return 0;
        }

        // 2. Lưu phiếu thu mới xuống Database
        public bool LuuPhieuThu(PhieuThu pt)
        {
            string query = "INSERT INTO PhieuThu(MaPhieuThu, MaHocVien, MaLop, KyHoc, HocPhiPhaiDong, SoTienDaDong, SoTienConThieu, NgayThanhToan, PhuongThucThanhToan, TrangThai) " +
                           "VALUES (@MaPhieuThu, @MaHocVien, @MaLop, @KyHoc, @HocPhiPhaiDong, @SoTienDaDong, @SoTienConThieu, @NgayThanhToan, @PhuongThucThanhToan, @TrangThai)";

            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@MaPhieuThu", pt.MaPhieuThu ?? (object)DBNull.Value),
                new SqlParameter("@MaHocVien", pt.MaHocVien ?? (object)DBNull.Value),
                new SqlParameter("@MaLop", pt.MaLop ?? (object)DBNull.Value),
                new SqlParameter("@KyHoc", pt.KyHoc ?? (object)DBNull.Value),
                new SqlParameter("@HocPhiPhaiDong", pt.HocPhiPhaiDong),
                new SqlParameter("@SoTienDaDong", pt.SoTienDaDong),
                new SqlParameter("@SoTienConThieu", pt.SoTienConThieu),
                new SqlParameter("@NgayThanhToan", pt.NgayThanhToan.HasValue ? pt.NgayThanhToan.Value : (object)DBNull.Value),
                new SqlParameter("@PhuongThucThanhToan", pt.PhuongThucThanhToan ?? (object)DBNull.Value),
                new SqlParameter("@TrangThai", pt.TrangThai ?? (object)DBNull.Value)
            };

            int result = provider.ExecuteNonQuery(query, param);
            return result > 0;
        }


        // 3. Lấy toàn bộ danh sách phiếu thu
        public DataTable LayDanhSachPhieuThu()
        {
            string query = @"SELECT pt.MaPhieuThu, pt.MaHocVien, hv.HoTen, pt.MaLop, lop.TenLop, 
                            pt.KyHoc, pt.HocPhiPhaiDong, pt.SoTienDaDong, pt.SoTienConThieu, 
                            pt.NgayThanhToan, pt.PhuongThucThanhToan, pt.TrangThai 
                     FROM PhieuThu pt
                     JOIN HocVien hv ON pt.MaHocVien = hv.MaHocVien
                     JOIN LopHoc lop ON pt.MaLop = lop.MaLop
                     ORDER BY pt.NgayThanhToan DESC";
            return provider.ExecuteQuery(query);
        }
    }
}