using System;
using System.Diagnostics;
using System.Windows.Forms;
using ThienPhuc_EduCenter.BLL;
using ThienPhuc_EduCenter.DTO;

namespace ThienPhuc_EduCenter.GUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // ===== CHẠY TEST FULL TOÀN BỘ BACKEND =====
            ChayTestToanBoBackend();
            // ==========================================

            Application.Run(new Form1());
        }

        private static void ChayTestToanBoBackend()
        {
            Debug.WriteLine("==================================================");
            Debug.WriteLine("       BẮT ĐẦU CHẠY KIỂM THỬ TOÀN BỘ BACKEND        ");
            Debug.WriteLine("==================================================");

            // 1. TEST PHÂN HỆ HỌC VIÊN
            HocVienBLL hvBll = new HocVienBLL();
            var hv = new HocVien
            {
                MaHocVien = "HV_TEST_01",
                HoTen = "Nguyễn Văn Test",
                SoDienThoai = "0987654321",
                NgaySinh = new DateTime(2000, 1, 1),
                NgayNhapHoc = DateTime.Now,
                TrangThai = "Đang học"
            };
            string kqHV = hvBll.KiemTraVaoThemHocVien(hv);
            Debug.WriteLine($"[1. Học Viên] Thêm học viên: {kqHV}");


            // 2. TEST PHÂN HỆ LỚP HỌC
            LopHocBLL lopBll = new LopHocBLL();
            var lop = new LopHoc
            {
                MaLop = "LOP_TEST_01",
                TenLop = "Lập trình C# cơ bản",
                MonHoc = "C# .NET",
                KhoiHoc = "Đại học",
                GiaoVien = "Thầy Thiện",
                MucHocPhi = 1500000,
                SiSoToiDa = 30,
                SiSoHienTai = 0,
                NgayKhaiGiang = DateTime.Now,
                PhongHoc = "Phòng 101",
                TrangThai = "Sắp khai giảng"
            };
            string kqLop = lopBll.KiemTraVaThemLop(lop);
            Debug.WriteLine($"[2. Lớp Học] Thêm lớp học: {kqLop}");


            // 3. TEST PHÂN HỆ GHI DANH (CHI TIẾT ĐĂNG KÝ)
            ChiTietDangKyBLL ctdkBll = new ChiTietDangKyBLL();
            var dk = new ChiTietDangKy
            {
                MaChiTietDK = "DK_TEST_01",
                MaHocVien = "HV_TEST_01",
                MaLop = "LOP_TEST_01",
                NgayBatDau = DateTime.Now,
                TrangThaiHocTap = "Đang học"
            };
            string kqDK = ctdkBll.GhiDanhHocVien(dk);
            Debug.WriteLine($"[3. Ghi Danh] Xếp lớp học viên: {kqDK}");


            // 4. TEST PHÂN HỆ PHIẾU THU & TÍNH CÔNG NỢ
            PhieuThuBLL ptBll = new PhieuThuBLL();
            decimal congNoBanDau = ptBll.TinhCongNo("HV_TEST_01", "LOP_TEST_01");
            Debug.WriteLine($"[4. Công Nợ] Học phí gốc: 1,500,000 | Công nợ hiện tại: {congNoBanDau:N0} VNĐ");

            // Thử thu lố tiền (Học phí 1.5tr mà thu 2tr xem BLL có chặn không)
            var ptLoi = new PhieuThu
            {
                MaPhieuThu = "PT_LOI",
                MaHocVien = "HV_TEST_01",
                MaLop = "LOP_TEST_01",
                SoTienDaDong = 2000000
            };
            string kqThuLoi = ptBll.LapPhieuThu(ptLoi);
            Debug.WriteLine($"[4. Phiếu Thu] Test thu lố tiền: {kqThuLoi}");

            // Thu đúng số tiền (ví dụ đóng trước 1 triệu)
            var ptDung = new PhieuThu
            {
                MaPhieuThu = "PT_TEST_01",
                MaHocVien = "HV_TEST_01",
                MaLop = "LOP_TEST_01",
                KyHoc = "Tháng 1",
                HocPhiPhaiDong = 1500000,
                SoTienDaDong = 1000000,
                SoTienConThieu = 500000,
                NgayThanhToan = DateTime.Now,
                PhuongThucThanhToan = "Tiền mặt",
                TrangThai = "Đóng một phần"
            };
            string kqThuDung = ptBll.LapPhieuThu(ptDung);
            Debug.WriteLine($"[4. Phiếu Thu] Test đóng tiền hợp lệ: {kqThuDung}");

            // Kiểm tra lại công nợ sau khi đóng 1 triệu
            decimal congNoSauKhiDong = ptBll.TinhCongNo("HV_TEST_01", "LOP_TEST_01");
            Debug.WriteLine($"[4. Công Nợ] Sau khi đóng 1tr, số tiền còn thiếu: {congNoSauKhiDong:N0} VNĐ");


            // 5. TEST CHẶN XÓA HỌC VIÊN KHI CÒN NỢ TIỀN
            string kqXoaHV = hvBll.XoaHocVien("HV_TEST_01");
            Debug.WriteLine($"[5. Ràng buộc Xóa] Test xóa học viên còn nợ 500k: {kqXoaHV}");


            // 6. TEST PHÂN HỆ THỜI KHÓA BIỂU & CHỐNG TRÙNG LỊCH
            ThoiKhoaBieuBLL tkbBll = new ThoiKhoaBieuBLL();
            var tkb1 = new ThoiKhoaBieu
            {
                MaTKB = "TKB_01",
                MaLop = "LOP_TEST_01",
                GiaoVien = "Thầy Thiện",
                PhongHoc = "Phòng 101",
                ThuTrongTuan = "Thứ 2",
                GioBatDau = new TimeSpan(8, 0, 0),   // 08:00
                GioKetThuc = new TimeSpan(10, 0, 0), // 10:00
                TrangThai = "Đang áp dụng"
            };
            tkbBll.TaoLichHoc(tkb1); // Lưu lịch 1 thành công

            // Cố tình tạo lịch thứ 2 đè vào khung giờ đó (trùng phòng 101 và trùng thứ 2)
            var tkbTrung = new ThoiKhoaBieu
            {
                MaTKB = "TKB_02",
                MaLop = "LOP_TEST_02",
                GiaoVien = "Thầy Khác",
                PhongHoc = "Phòng 101", // Trùng phòng
                ThuTrongTuan = "Thứ 2",  // Trùng thứ
                GioBatDau = new TimeSpan(9, 0, 0),   // Giao nhau từ 9h đến 10h
                GioKetThuc = new TimeSpan(11, 0, 0),
                TrangThai = "Đang áp dụng"
            };
            string kqTrungLich = tkbBll.TaoLichHoc(tkbTrung);
            Debug.WriteLine($"[6. Chống Trùng Lịch] Test xếp lịch đè phòng: {kqTrungLich}");

            Debug.WriteLine("==================================================");
            Debug.WriteLine("          HOÀN TẤT TOÀN BỘ KỊCH BẢN TEST           ");
            Debug.WriteLine("==================================================");
        }
    }
}