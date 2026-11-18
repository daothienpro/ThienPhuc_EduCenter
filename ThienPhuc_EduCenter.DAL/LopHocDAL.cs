using System;
using System.Data;
using Microsoft.Data.SqlClient;
using ThienPhuc_EduCenter.DTO;

namespace ThienPhuc_EduCenter.DAL
{
    public class LopHocDAL
    {
        DataProvider provider = new DataProvider();


        // 1. Thêm lớp học mới
        public bool ThemLopHoc(LopHoc lop)
        {
            string query = "INSERT INTO LopHoc(MaLop, TenLop, MonHoc, KhoiHoc, GiaoVien, MucHocPhi, SiSoToiDa, SiSoHienTai, NgayKhaiGiang, NgayKetThuc, PhongHoc, TrangThai) " +
                           "VALUES (@MaLop, @TenLop, @MonHoc, @KhoiHoc, @GiaoVien, @MucHocPhi, @SiSoToiDa, @SiSoHienTai, @NgayKhaiGiang, @NgayKetThuc, @PhongHoc, @TrangThai)";

            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@MaLop", lop.MaLop ?? (object)DBNull.Value),
                new SqlParameter("@TenLop", lop.TenLop ?? (object)DBNull.Value),
                new SqlParameter("@MonHoc", lop.MonHoc ?? (object)DBNull.Value),
                new SqlParameter("@KhoiHoc", lop.KhoiHoc ?? (object)DBNull.Value),
                new SqlParameter("@GiaoVien", lop.GiaoVien ?? (object)DBNull.Value),
                new SqlParameter("@MucHocPhi", lop.MucHocPhi),
                new SqlParameter("@SiSoToiDa", lop.SiSoToiDa),
                new SqlParameter("@SiSoHienTai", lop.SiSoHienTai),
                new SqlParameter("@NgayKhaiGiang", lop.NgayKhaiGiang),
                new SqlParameter("@NgayKetThuc", lop.NgayKetThuc.HasValue ? lop.NgayKetThuc.Value : (object)DBNull.Value),
                new SqlParameter("@PhongHoc", lop.PhongHoc ?? (object)DBNull.Value),
                new SqlParameter("@TrangThai", lop.TrangThai ?? (object)DBNull.Value)
            };

            int result = provider.ExecuteNonQuery(query, param);
            return result > 0;
        }

        // 2. Sửa thông tin lớp học
        public bool SualopHoc(LopHoc lop)
        {
            string query = "UPDATE LopHoc SET TenLop = @TenLop, MonHoc = @MonHoc, KhoiHoc = @KhoiHoc, GiaoVien = @GiaoVien, " +
                           "MucHocPhi = @MucHocPhi, SiSoToiDa = @SiSoToiDa, NgayKhaiGiang = @NgayKhaiGiang, NgayKetThuc = @NgayKetThuc, " +
                           "PhongHoc = @PhongHoc, TrangThai = @TrangThai WHERE MaLop = @MaLop";

            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@MaLop", lop.MaLop ?? (object)DBNull.Value),
                new SqlParameter("@TenLop", lop.TenLop ?? (object)DBNull.Value),
                new SqlParameter("@MonHoc", lop.MonHoc ?? (object)DBNull.Value),
                new SqlParameter("@KhoiHoc", lop.KhoiHoc ?? (object)DBNull.Value),
                new SqlParameter("@GiaoVien", lop.GiaoVien ?? (object)DBNull.Value),
                new SqlParameter("@MucHocPhi", lop.MucHocPhi),
                new SqlParameter("@SiSoToiDa", lop.SiSoToiDa),
                new SqlParameter("@NgayKhaiGiang", lop.NgayKhaiGiang),
                new SqlParameter("@NgayKetThuc", lop.NgayKetThuc.HasValue ? lop.NgayKetThuc.Value : (object)DBNull.Value),
                new SqlParameter("@PhongHoc", lop.PhongHoc ?? (object)DBNull.Value),
                new SqlParameter("@TrangThai", lop.TrangThai ?? (object)DBNull.Value)
            };

            int result = provider.ExecuteNonQuery(query, param);
            return result > 0;
        }

        // 3. Xóa lớp học
        public bool XoaLopHoc(string maLop)
        {
            string query = "DELETE FROM LopHoc WHERE MaLop = @MaLop";
            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@MaLop", maLop)
            };

            int result = provider.ExecuteNonQuery(query, param);
            return result > 0;
        }

        // 4. Lấy học phí của lớp 
        public decimal LayHocPhiCuaLop(string maLop)
        {
            string query = "SELECT MucHocPhi FROM LopHoc WHERE MaLop = @MaLop";
            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@MaLop", maLop)
            };

            DataTable dt = provider.ExecuteQuery(query, param);

            if (dt.Rows.Count > 0)
            {
                return Convert.ToDecimal(dt.Rows[0]["MucHocPhi"]);
            }

            return 0;
        }

        // 5. Lấy toàn bộ danh sách lớp học
        public DataTable LayDanhSachLopHoc()
        {
            string query = "SELECT * FROM LopHoc";
            return provider.ExecuteQuery(query);
        }

        // 6. Lấy thông tin của 1 Lớp học cụ thể 
        public DataTable LayThongTinLop(string maLop)
        {
            string query = "SELECT SiSoHienTai, SiSoToiDa FROM LopHoc WHERE MaLop = @MaLop";
            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@MaLop", maLop)
            };
            return provider.ExecuteQuery(query, param);
        }

        //*** 7. Tự động tăng sĩ số hiện tại lên +1 khi có học viên ghi danh
        public bool TangSiSoHienTai(string maLop)
        {
            string query = "UPDATE LopHoc SET SiSoHienTai = SiSoHienTai + 1 WHERE MaLop = @MaLop";
            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@MaLop", maLop)
            };
            return provider.ExecuteNonQuery(query, param) > 0;
        }

        //*** 8. Tự động giảm sĩ số hiện tại xuống -1 khi hủy ghi danh
        public bool GiamSiSoHienTai(string maLop)
        {
            string query = "UPDATE LopHoc SET SiSoHienTai = SiSoHienTai - 1 WHERE MaLop = @MaLop AND SiSoHienTai > 0";
            SqlParameter[] param = new SqlParameter[]
            {
        new SqlParameter("@MaLop", maLop)
            };
            return provider.ExecuteNonQuery(query, param) > 0;
        }
    }
}