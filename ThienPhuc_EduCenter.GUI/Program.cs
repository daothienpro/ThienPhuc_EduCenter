using System;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using ThienPhuc_EduCenter.BLL;
using ThienPhuc_EduCenter.DTO;

namespace ThienPhuc_EduCenter
{
    internal static class Program
    {
        // === CẤU HÌNH THÔNG SỐ TEST (Sửa cho khớp SQL của bạn) ===
        private const string TEST_USER = "admin";
        private const string TEST_PASS = "123456";
        private const string MASTER_KEY = "ADMIN@2026";
        private const string CONN_STR = @"Server=.;Database=QuanLyTrungTam_ThienPhuc;Integrated Security=True;TrustServerCertificate=True;";

        private static int _passed = 0;
        private static int _failed = 0;
        private static readonly StringBuilder _log = new StringBuilder();

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            CleanupTestData();

            try
            {
                RunAllTests();
            }
            catch (Exception ex)
            {
                _failed++;
                _log.AppendLine($"\r\n[CRASH - LỖI NGOẠI LỆ KHÔNG MONG MUỐN]: {ex.Message}\r\n{ex.StackTrace}");
            }
            finally
            {
                CleanupTestData();
            }

            ShowTestReport();
        }

        private static void RunAllTests()
        {
            var tkBLL = new TaiKhoanBLL();
            var hvBLL = new HocVienBLL();
            var lopBLL = new LopHocBLL();
            var dkBLL = new ChiTietDangKyBLL();
            var tkbBLL = new ThoiKhoaBieuBLL();
            var ptBLL = new PhieuThuBLL();

            // =================================================================
            // 1. KIỂM THỬ PHÂN HỆ TÀI KHOẢN (BR01)
            // =================================================================
            _log.AppendLine("=== 1. KIỂM THỬ QUẢN LÝ TÀI KHOẢN ===");

            var tkFail = tkBLL.DangNhap(TEST_USER, "SAI_MAT_KHAU", out string msgLoginFail);
            Assert(tkFail == null && !string.IsNullOrEmpty(msgLoginFail),
                "TC01: Chặn đăng nhập khi sai mật khẩu", $"Msg: {msgLoginFail}");

            var tkOk = tkBLL.DangNhap(TEST_USER, TEST_PASS, out string msgLoginOk);
            Assert(tkOk != null && TaiKhoanBLL.TaiKhoanHienTai != null,
                "TC02: Đăng nhập thành công & lưu phiên TaiKhoanHienTai", $"User: {tkOk?.HoTenHienThi}");

            string msgDoiSai = tkBLL.DoiMatKhau("MAT_KHAU_CU_SAI", "NewPass@123", "NewPass@123");
            Assert(!string.IsNullOrEmpty(msgDoiSai),
                "TC03: Chặn đổi mật khẩu khi nhập sai mật khẩu cũ", $"Msg: {msgDoiSai}");

            string msgDoiTrung = tkBLL.DoiMatKhau(TEST_PASS, TEST_PASS, TEST_PASS);
            Assert(!string.IsNullOrEmpty(msgDoiTrung),
                "TC04: Chặn đổi mật khẩu mới trùng mật khẩu cũ", $"Msg: {msgDoiTrung}");

            string msgDoiOk = tkBLL.DoiMatKhau(TEST_PASS, "TempPass@999", "TempPass@999");
            Assert(IsSuccess(msgDoiOk),
                "TC05: Đổi mật khẩu hợp lệ thành công", $"Msg: {msgDoiOk}");

            tkBLL.DangXuat();
            Assert(TaiKhoanBLL.TaiKhoanHienTai == null,
                "TC06: Đăng xuất giải phóng TaiKhoanHienTai về null");

            string msgQuenSai = tkBLL.QuenMatKhau(TEST_USER, "SAI_KEY", TEST_PASS, TEST_PASS);
            Assert(!string.IsNullOrEmpty(msgQuenSai),
                "TC07: Chặn khôi phục mật khẩu khi sai Master Key", $"Msg: {msgQuenSai}");

            string msgQuenOk = tkBLL.QuenMatKhau(TEST_USER, MASTER_KEY, TEST_PASS, TEST_PASS);
            Assert(IsSuccess(msgQuenOk),
                "TC08: Khôi phục mật khẩu bằng Master Key & trả về mật khẩu gốc", $"Msg: {msgQuenOk}");

            // Đăng nhập lại để duy trì phiên cho các bài test tiếp theo
            tkBLL.DangNhap(TEST_USER, TEST_PASS, out _);

            // =================================================================
            // 2. KIỂM THỬ HỌC VIÊN & LỚP HỌC
            // =================================================================
            _log.AppendLine("\r\n=== 2. KIỂM THỬ HỌC VIÊN & LỚP HỌC ===");

            var hv1 = new HocVien
            {
                MaHocVien = "TEST_HV01",
                HoTen = "Nguyễn Văn Test 1",
                NgaySinh = new DateTime(2010, 5, 10),
                GioiTinh = "Nam",
                SoDienThoai = "0901111111",
                DiaChi = "Ninh Kiều, Cần Thơ",
                TruongHoc = "THCS Đoàn Thị Điểm",
                LopTaiTruong = "9A1",
                HoTenPhuHuynh = "Nguyễn Văn Cha",
                SoDienThoaiPhuHuynh = "0902222222",
                NgayNhapHoc = DateTime.Today,
                TrangThai = "Đang học"
            };
            var hv2 = new HocVien
            {
                MaHocVien = "TEST_HV02",
                HoTen = "Trần Thị Test 2",
                NgaySinh = new DateTime(2010, 8, 20),
                GioiTinh = "Nữ",
                SoDienThoai = "0903333333",
                DiaChi = "Cái Răng, Cần Thơ",
                TruongHoc = "THCS Lương Thế Vinh",
                LopTaiTruong = "9A2",
                HoTenPhuHuynh = "Trần Văn Mẹ",
                SoDienThoaiPhuHuynh = "0904444444",
                NgayNhapHoc = DateTime.Today,
                TrangThai = "Đang học"
            };

            string msgThemHV1 = hvBLL.KiemTraVaoThemHocVien(hv1);
            string msgThemHV2 = hvBLL.KiemTraVaoThemHocVien(hv2);
            Assert(IsSuccess(msgThemHV1) && IsSuccess(msgThemHV2),
                "TC09: Thêm 2 học viên mẫu thành công", $"HV1: {msgThemHV1}");

            hv1.DiaChi = "Thoại Sơn, An Giang";
            string msgSuaHV1 = hvBLL.KiemTraVaSuaHocVien(hv1);
            Assert(IsSuccess(msgSuaHV1),
                "TC10: Cập nhật thông tin học viên thành công", $"Msg: {msgSuaHV1}");

            var lop1 = new LopHoc
            {
                MaLop = "TEST_LOP01",
                TenLop = "Toán Nâng Cao 9 - Test",
                MonHoc = "Toán",
                KhoiHoc = "Khối 9",
                GiaoVien = "Thầy Nguyễn Văn A",
                MucHocPhi = 1000000m,
                SiSoToiDa = 1, // Đặt sĩ số tối đa = 1 để test chặn tràn lớp
                SiSoHienTai = 0,
                NgayKhaiGiang = DateTime.Today,
                NgayKetThuc = DateTime.Today.AddMonths(3),
                PhongHoc = "P101",
                TrangThai = "Đang hoạt động"
            };

            string msgThemLop = lopBLL.KiemTraVaThemLop(lop1);
            Assert(IsSuccess(msgThemLop),
                "TC11: Thêm lớp học mẫu (SiSoToiDa = 1, HocPhi = 1.000.000) thành công", $"Msg: {msgThemLop}");

            decimal congNoBanDau = ptBLL.TinhCongNo("TEST_HV01", "TEST_LOP01");
            Assert(congNoBanDau == 1000000m,
                "TC12: TinhCongNo lấy đúng mức học phí gốc của lớp (1.000.000)", $"Thực tế: {congNoBanDau:N0}");

            // =================================================================
            // 3. KIỂM THỬ GHI DANH & ĐỒNG BỘ SĨ SỐ (BR03, BR04, BR05)
            // =================================================================
            _log.AppendLine("\r\n=== 3. KIỂM THỬ GHI DANH & ĐỒNG BỘ SĨ SỐ ===");

            var dk1 = new ChiTietDangKy
            {
                MaChiTietDK = "TEST_DK01",
                MaHocVien = "TEST_HV01",
                MaLop = "TEST_LOP01",
                NgayBatDau = DateTime.Today,
                NgayKetThuc = DateTime.Today.AddMonths(3),
                TrangThaiHocTap = "Đang học"
            };

            string msgDK1 = dkBLL.GhiDanhHocVien(dk1);
            int siSoSauDK = GetSiSoHienTai(lopBLL, "TEST_LOP01");
            Assert(IsSuccess(msgDK1) && siSoSauDK == 1,
                "TC13: Ghi danh HV01 vào LOP01 thành công & tự động tăng SiSoHienTai lên 1", $"SiSoHienTai = {siSoSauDK}");

            string msgDKTrung = dkBLL.GhiDanhHocVien(dk1);
            Assert(!IsSuccess(msgDKTrung),
                "TC14: Chặn ghi danh trùng lặp cùng 1 học viên vào cùng 1 lớp", $"Msg: {msgDKTrung}");

            var dk2 = new ChiTietDangKy
            {
                MaChiTietDK = "TEST_DK02",
                MaHocVien = "TEST_HV02",
                MaLop = "TEST_LOP01",
                NgayBatDau = DateTime.Today,
                NgayKetThuc = DateTime.Today.AddMonths(3),
                TrangThaiHocTap = "Đang học"
            };
            string msgDKTran = dkBLL.GhiDanhHocVien(dk2);
            Assert(!IsSuccess(msgDKTran),
                "TC15: Chặn ghi danh HV02 khi lớp đã đạt SiSoToiDa (1/1)", $"Msg: {msgDKTran}");

            lop1.SiSoToiDa = 0;
            string msgSuaSiSoNho = lopBLL.KiemTraVaSuaLop(lop1);
            Assert(!IsSuccess(msgSuaSiSoNho),
                "TC16: Chặn giảm SiSoToiDa nhỏ hơn SiSoHienTai (BR03)", $"Msg: {msgSuaSiSoNho}");
            lop1.SiSoToiDa = 1;

            string msgXoaLopCoHV = lopBLL.XoaLopHoc("TEST_LOP01");
            Assert(!IsSuccess(msgXoaLopCoHV),
                "TC17: Chặn xóa lớp khi đang có học viên ghi danh (BR03)", $"Msg: {msgXoaLopCoHV}");

            string msgHuyDK = dkBLL.HuyGhiDanh("TEST_HV01", "TEST_LOP01");
            int siSoSauHuy = GetSiSoHienTai(lopBLL, "TEST_LOP01");
            Assert(IsSuccess(msgHuyDK) && siSoSauHuy == 0,
                "TC18: Hủy ghi danh khi chưa đóng tiền thành công & tự giảm SiSoHienTai về 0 (BR05)", $"SiSoHienTai = {siSoSauHuy}");

            // Ghi danh lại HV01 để test tiếp TKB và Học phí
            dkBLL.GhiDanhHocVien(dk1);

            // =================================================================
            // 4. KIỂM THỬ THỜI KHÓA BIỂU & CHẶN TRÙNG LỊCH (BR06)
            // =================================================================
            _log.AppendLine("\r\n=== 4. KIỂM THỬ THỜI KHÓA BIỂU ===");

            var tkb1 = new ThoiKhoaBieu
            {
                MaTKB = "TEST_TKB01",
                MaLop = "TEST_LOP01",
                GiaoVien = "Thầy Nguyễn Văn A",
                PhongHoc = "P101",
                ThuTrongTuan = "Thứ 2",
                GioBatDau = new TimeSpan(18, 0, 0),
                GioKetThuc = new TimeSpan(19, 30, 0),
                NgayBatDau = DateTime.Today,
                NgayKetThuc = DateTime.Today.AddMonths(3),
                TrangThai = "Đang áp dụng"
            };
            string msgTKB1 = tkbBLL.TaoLichHoc(tkb1);
            Assert(IsSuccess(msgTKB1),
                "TC19: Tạo lịch học hợp lệ (Thứ 2, 18:00-19:30, P101, Thầy A)", $"Msg: {msgTKB1}");

            var tkbTrung = new ThoiKhoaBieu
            {
                MaTKB = "TEST_TKB02",
                MaLop = "TEST_LOP01",
                GiaoVien = "Cô Lê Thị C",
                PhongHoc = "P101", // Trùng phòng P101 & giao giờ 18:30-20:00
                ThuTrongTuan = "Thứ 2",
                GioBatDau = new TimeSpan(18, 30, 0),
                GioKetThuc = new TimeSpan(20, 0, 0),
                NgayBatDau = DateTime.Today,
                NgayKetThuc = DateTime.Today.AddMonths(3),
                TrangThai = "Đang áp dụng"
            };
            string msgTKBTrung = tkbBLL.TaoLichHoc(tkbTrung);
            Assert(!IsSuccess(msgTKBTrung),
                "TC20: Chặn tạo lịch trùng phòng học & giao khung giờ (BR06)", $"Msg: {msgTKBTrung}");

            var tkbKhac = new ThoiKhoaBieu
            {
                MaTKB = "TEST_TKB03",
                MaLop = "TEST_LOP01",
                GiaoVien = "Cô Lê Thị C",
                PhongHoc = "P202",
                ThuTrongTuan = "Thứ 4",
                GioBatDau = new TimeSpan(18, 0, 0),
                GioKetThuc = new TimeSpan(19, 30, 0),
                NgayBatDau = DateTime.Today,
                NgayKetThuc = DateTime.Today.AddMonths(3),
                TrangThai = "Đang áp dụng"
            };
            string msgTKBKhac = tkbBLL.TaoLichHoc(tkbKhac);
            string msgXoaTKB = tkbBLL.XoaTKB("TEST_TKB03");
            Assert(IsSuccess(msgTKBKhac) && IsSuccess(msgXoaTKB),
                "TC21: Tạo lịch khác phòng/GV & xóa thời khóa biểu thành công");

            // =================================================================
            // 5. KIỂM THỬ HỌC PHÍ, CÔNG NỢ & CHẶN XÓA RÀNG BUỘC (BR02, BR05, BR07)
            // =================================================================
            _log.AppendLine("\r\n=== 5. KIỂM THỬ HỌC PHÍ & RÀNG BUỘC XÓA ===");

            var ptChuaDK = new PhieuThu
            {
                MaPhieuThu = "TEST_PT00",
                MaHocVien = "TEST_HV02", // Chưa ghi danh vào TEST_LOP01
                MaLop = "TEST_LOP01",
                KyHoc = "Tháng 11/2026",
                HocPhiPhaiDong = 1000000m,
                SoTienDaDong = 500000m,
                NgayThanhToan = DateTime.Now,
                PhuongThucThanhToan = "Tiền mặt",
                TrangThai = "Thanh toán một phần"
            };
            string msgPTChuaDK = ptBLL.LapPhieuThu(ptChuaDK);
            Assert(!IsSuccess(msgPTChuaDK),
                "TC22: Chặn lập phiếu thu cho học viên chưa ghi danh vào lớp (BR07)", $"Msg: {msgPTChuaDK}");

            var ptDot1 = new PhieuThu
            {
                MaPhieuThu = "TEST_PT01",
                MaHocVien = "TEST_HV01",
                MaLop = "TEST_LOP01",
                KyHoc = "Tháng 11/2026",
                HocPhiPhaiDong = 1000000m,
                SoTienDaDong = 400000m,
                NgayThanhToan = DateTime.Now,
                PhuongThucThanhToan = "Tiền mặt",
                TrangThai = "Thanh toán một phần"
            };
            string msgPT1 = ptBLL.LapPhieuThu(ptDot1);
            decimal congNoSauDot1 = ptBLL.TinhCongNo("TEST_HV01", "TEST_LOP01");
            Assert(IsSuccess(msgPT1) && congNoSauDot1 == 600000m,
                "TC23: Lập phiếu thu đợt 1 (400k/1000k) thành công & tự tính công nợ còn 600k (BR07)", $"CongNo = {congNoSauDot1:N0}");

            string msgHuySauDongTien = dkBLL.HuyGhiDanh("TEST_HV01", "TEST_LOP01");
            Assert(!IsSuccess(msgHuySauDongTien),
                "TC24: Chặn hủy ghi danh khi học viên đã phát sinh thanh toán (BR05)", $"Msg: {msgHuySauDongTien}");

            string msgXoaHVConNo = hvBLL.XoaHocVien("TEST_HV01");
            Assert(!IsSuccess(msgXoaHVConNo),
                "TC25: Chặn xóa học viên khi đang còn công nợ học phí (BR02)", $"Msg: {msgXoaHVConNo}");

            var ptDot2 = new PhieuThu
            {
                MaPhieuThu = "TEST_PT02",
                MaHocVien = "TEST_HV01",
                MaLop = "TEST_LOP01",
                KyHoc = "Tháng 11/2026",
                HocPhiPhaiDong = 1000000m,
                SoTienDaDong = 600000m,
                NgayThanhToan = DateTime.Now,
                PhuongThucThanhToan = "Chuyển khoản",
                TrangThai = "Đã thanh toán"
            };
            string msgPT2 = ptBLL.LapPhieuThu(ptDot2);
            decimal congNoSauDot2 = ptBLL.TinhCongNo("TEST_HV01", "TEST_LOP01");
            Assert(IsSuccess(msgPT2) && congNoSauDot2 == 0m,
                "TC26: Lập phiếu thu đợt 2 (600k) hoàn tất học phí & công nợ về 0", $"CongNo = {congNoSauDot2:N0}");

            string msgXoaHVCoFK = hvBLL.XoaHocVien("TEST_HV01");
            Assert(!IsSuccess(msgXoaHVCoFK),
                "TC27: Chặn xóa học viên khi hết nợ nhưng vẫn còn lịch sử ghi danh/phiếu thu (BR02)", $"Msg: {msgXoaHVCoFK}");

            string msgXoaHVRong = hvBLL.XoaHocVien("TEST_HV02");
            Assert(IsSuccess(msgXoaHVRong),
                "TC28: Xóa học viên chưa phát sinh ghi danh/công nợ (TEST_HV02) thành công", $"Msg: {msgXoaHVRong}");

            // =================================================================
            // 6. KIỂM THỬ TRUY XUẤT DANH SÁCH (DataTable)
            // =================================================================
            _log.AppendLine("\r\n=== 6. KIỂM THỬ NẠP DANH SÁCH DATATABLE ===");

            bool allTablesOk = hvBLL.LayDanhSach() != null
                            && lopBLL.LayDanhSach() != null
                            && dkBLL.LayDanhSachHocVienTrongLop("TEST_LOP01") != null
                            && tkbBLL.LayDanhSach() != null
                            && ptBLL.LayDanhSach() != null;
            Assert(allTablesOk, "TC29: Toàn bộ 5 hàm LayDanhSach() trả về DataTable hợp lệ không lỗi SQL");
        }

        // === HÀM HỖ TRỢ KIỂM TRA & DỌN DẸP ===

        private static bool IsSuccess(string result)
        {
            return string.IsNullOrWhiteSpace(result)
                || result.IndexOf("thành công", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static void Assert(bool condition, string testName, string detail = "")
        {
            if (condition)
            {
                _passed++;
                _log.AppendLine($"[PASS] {testName}" + (string.IsNullOrEmpty(detail) ? "" : $" -> ({detail})"));
            }
            else
            {
                _failed++;
                _log.AppendLine($"[FAIL] {testName}" + (string.IsNullOrEmpty(detail) ? "" : $" -> ({detail})"));
            }
        }

        private static int GetSiSoHienTai(LopHocBLL lopBLL, string maLop)
        {
            DataTable dt = lopBLL.LayDanhSach();
            foreach (DataRow row in dt.Rows)
            {
                if (row["MaLop"].ToString() == maLop)
                    return Convert.ToInt32(row["SiSoHienTai"]);
            }
            return -1;
        }

        private static void CleanupTestData()
        {
            try
            {
                using (var conn = new SqlConnection(CONN_STR))
                {
                    conn.Open();
                    string sql = @"
                        DELETE FROM PhieuThu WHERE MaPhieuThu LIKE 'TEST_%' OR MaHocVien LIKE 'TEST_%';
                        DELETE FROM ChiTietDangKy WHERE MaChiTietDK LIKE 'TEST_%' OR MaHocVien LIKE 'TEST_%';
                        DELETE FROM ThoiKhoaBieu WHERE MaTKB LIKE 'TEST_%' OR MaLop LIKE 'TEST_%';
                        DELETE FROM LopHoc WHERE MaLop LIKE 'TEST_%';
                        DELETE FROM HocVien WHERE MaHocVien LIKE 'TEST_%';";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                _log.AppendLine($"\r\n[CẢNH BÁO CLEANUP]: Không thể tự dọn DB qua CONN_STR ({ex.Message})");
            }
        }

        private static void ShowTestReport()
        {
            string header = $"KẾT QUẢ KIỂM THỬ TOÀN DIỆN HỆ THỐNG THIENPHUC_EDUCENTER\r\n" +
                            $"Tổng cộng: {_passed + _failed} Test Cases | ĐẠT (PASS): {_passed} | LỖI (FAIL): {_failed}\r\n" +
                            new string('=', 75) + "\r\n\r\n";

            var form = new Form
            {
                Text = $"Báo cáo Kiểm thử Tự động - PASS: {_passed} / FAIL: {_failed}",
                Size = new Size(920, 620),
                StartPosition = FormStartPosition.CenterScreen
            };

            var txt = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Both,
                WordWrap = false,
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 10.5f),
                BackColor = Color.White,
                ForeColor = _failed == 0 ? Color.DarkGreen : Color.DarkRed,
                Text = header + _log.ToString()
            };

            form.Controls.Add(txt);
            Application.Run(form);
        }
    }
}