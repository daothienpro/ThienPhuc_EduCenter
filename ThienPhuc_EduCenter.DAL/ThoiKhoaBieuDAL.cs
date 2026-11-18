using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using ThienPhuc_EduCenter.DTO;

namespace ThienPhuc_EduCenter.DAL
{
    public class ThoiKhoaBieuDAL
    {
        DataProvider provider = new DataProvider();

        // 1. Thêm Thời khóa biểu mới
        public bool ThemTKB(ThoiKhoaBieu tkb)
        {
            string query = "INSERT INTO ThoiKhoaBieu(MaTKB, MaLop, GiaoVien, PhongHoc, ThuTrongTuan, GioBatDau, GioKetThuc, NgayBatDau, NgayKetThuc, TrangThai) " +
                           "VALUES (@MaTKB, @MaLop, @GiaoVien, @PhongHoc, @ThuTrongTuan, @GioBatDau, @GioKetThuc, @NgayBatDau, @NgayKetThuc, @TrangThai)";

            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@MaTKB", tkb.MaTKB ?? (object)DBNull.Value),
                new SqlParameter("@MaLop", tkb.MaLop ?? (object)DBNull.Value),
                new SqlParameter("@GiaoVien", tkb.GiaoVien ?? (object)DBNull.Value),
                new SqlParameter("@PhongHoc", tkb.PhongHoc ?? (object)DBNull.Value),
                new SqlParameter("@ThuTrongTuan", tkb.ThuTrongTuan ?? (object)DBNull.Value),
                new SqlParameter("@GioBatDau", tkb.GioBatDau),
                new SqlParameter("@GioKetThuc", tkb.GioKetThuc),
                new SqlParameter("@NgayBatDau", tkb.NgayBatDau.HasValue ? tkb.NgayBatDau.Value : (object)DBNull.Value),
                new SqlParameter("@NgayKetThuc", tkb.NgayKetThuc.HasValue ? tkb.NgayKetThuc.Value : (object)DBNull.Value),
                new SqlParameter("@TrangThai", tkb.TrangThai ?? (object)DBNull.Value)
            };

            int result = provider.ExecuteNonQuery(query, param);
            return result > 0;
        }

        // 2. Lấy danh sách lịch học có nguy cơ đụng độ (Cùng Thứ, Cùng Phòng HOẶC Cùng Giáo Viên)
        public List<ThoiKhoaBieu> LayLichTheoPhongVaGiaoVien(string phong, string gv, string thu)
        {
            List<ThoiKhoaBieu> dsLich = new List<ThoiKhoaBieu>();

            // Lấy tất cả lịch cùng Thứ và (cùng Phòng HOẶC cùng Giáo viên)
            string query = "SELECT * FROM ThoiKhoaBieu WHERE ThuTrongTuan = @Thu AND (PhongHoc = @Phong OR GiaoVien = @GiaoVien)";

            SqlParameter[] param = new SqlParameter[]
            {
                new SqlParameter("@Thu", thu),
                new SqlParameter("@Phong", phong),
                new SqlParameter("@GiaoVien", gv)
            };

            DataTable dt = provider.ExecuteQuery(query, param);

            // Chuyển từ DataTable sang List<DTO> để BLL xử lý
            foreach (DataRow row in dt.Rows)
            {
                ThoiKhoaBieu tkb = new ThoiKhoaBieu
                {
                    MaTKB = row["MaTKB"].ToString() ?? "",
                    MaLop = row["MaLop"].ToString() ?? "",
                    GiaoVien = row["GiaoVien"].ToString() ?? "",
                    PhongHoc = row["PhongHoc"].ToString() ?? "",
                    ThuTrongTuan = row["ThuTrongTuan"].ToString() ?? "",
                    GioBatDau = (TimeSpan)row["GioBatDau"],
                    GioKetThuc = (TimeSpan)row["GioKetThuc"],
                    NgayBatDau = row["NgayBatDau"] != DBNull.Value ? (DateTime?)row["NgayBatDau"] : null,
                    NgayKetThuc = row["NgayKetThuc"] != DBNull.Value ? (DateTime?)row["NgayKetThuc"] : null,
                    TrangThai = row["TrangThai"].ToString() ?? ""
                };
                dsLich.Add(tkb);
            }

            return dsLich;
        }

        // 3. Lấy toàn bộ danh sách Thời khóa biểu
        public DataTable LayDanhSachTKB()
        {
            string query = @"SELECT tkb.MaTKB, tkb.MaLop, lop.TenLop, tkb.GiaoVien, tkb.PhongHoc, 
                            tkb.ThuTrongTuan, tkb.GioBatDau, tkb.GioKetThuc, 
                            tkb.NgayBatDau, tkb.NgayKetThuc, tkb.TrangThai 
                     FROM ThoiKhoaBieu tkb
                     JOIN LopHoc lop ON tkb.MaLop = lop.MaLop";
            return provider.ExecuteQuery(query);
        }

        // 4. Xóa Thời khóa biểu
        public bool XoaTKB(string maTKB)
        {
            string query = "DELETE FROM ThoiKhoaBieu WHERE MaTKB = @MaTKB";
            SqlParameter[] param = new SqlParameter[]
            {
        new SqlParameter("@MaTKB", maTKB)
            };
            return provider.ExecuteNonQuery(query, param) > 0;
        }
    }
}