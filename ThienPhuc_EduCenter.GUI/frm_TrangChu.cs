using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ThienPhuc_EduCenter.BLL;

namespace ThienPhuc_EduCenter.GUI
{
    public partial class frm_TrangChu : Form
    {
        private readonly TaiKhoanBLL _tkBLL = new TaiKhoanBLL();
        private readonly ThoiKhoaBieuBLL _tkbBLL = new ThoiKhoaBieuBLL();
        private readonly LopHocBLL _lopBLL = new LopHocBLL();
        private readonly ChiTietDangKyBLL _dkBLL = new ChiTietDangKyBLL();

        private DataTable? _dtTKB;
        private readonly Dictionary<string, DataRow> _mapLop = new Dictionary<string, DataRow>();
        private readonly Label[] _lblHeaderNgay = new Label[7];
        private readonly FlowLayoutPanel[,] _oLich = new FlowLayoutPanel[3, 7]; // [3 ca: Sáng/Chiều/Tối, 7 ngày]

        private DateTime _ngayDauTuan; // Luôn là Thứ 2 của tuần đang xem
        private Form? _formConHienTai;

        public frm_TrangChu()
        {
            InitializeComponent();
            KhoiTaoKhungLichTuan();
        }

        private void frm_TrangChu_Load(object? sender, EventArgs e)
        {
            if (TaiKhoanBLL.TaiKhoanHienTai != null)
            {
                lbl_XinChao.Text = $"Xin chào, {TaiKhoanBLL.TaiKhoanHienTai.HoTenHienThi}";
            }

            CanGiuaKhungLich();
            _ngayDauTuan = LayThuHaiCuaTuan(DateTime.Today);
            TaiDuLieuVaVeLich();
        }

        private void pnl_TrangChuView_Resize(object? sender, EventArgs e)
        {
            CanGiuaKhungLich();
        }

        private void CanGiuaKhungLich()
        {
            int marginX = Math.Max(42, (int)(pnl_TrangChuView.Width * 0.065));
            int marginY = Math.Max(26, (int)(pnl_TrangChuView.Height * 0.055));
            pnl_LichCard.SetBounds(
                marginX,
                marginY,
                Math.Max(760, pnl_TrangChuView.Width - marginX * 2),
                Math.Max(420, pnl_TrangChuView.Height - marginY * 2)
            );
        }

        // =====================================================================
        // 1. DỰNG KHUNG LỊCH TUẦN (7 NGÀY x 3 CA: SÁNG / CHIỀU / TỐI)
        // =====================================================================
        private void KhoiTaoKhungLichTuan()
        {
            tlp_LichTuan.Controls.Clear();

            // Ô góc trên bên trái
            Label lblGoc = new Label
            {
                Text = "CA / THỨ",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                BackColor = Color.FromArgb(24, 52, 94),
                ForeColor = Color.White,
                Margin = new Padding(0)
            };
            tlp_LichTuan.Controls.Add(lblGoc, 0, 0);

            // 7 tiêu đề cột Thứ 2 -> Chủ nhật
            for (int c = 0; c < 7; c++)
            {
                Label lblThu = new Label
                {
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    BackColor = Color.FromArgb(236, 242, 249),
                    ForeColor = Color.FromArgb(24, 52, 94),
                    Margin = new Padding(0)
                };
                _lblHeaderNgay[c] = lblThu;
                tlp_LichTuan.Controls.Add(lblThu, c + 1, 0);
            }

            // 3 hàng ca học
            string[] tenCa = { "SÁNG\n(Trước 12h)", "CHIỀU\n(12h - 17h30)", "TỐI\n(Sau 17h30)" };
            for (int r = 0; r < 3; r++)
            {
                Label lblCa = new Label
                {
                    Text = tenCa[r],
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    BackColor = Color.FromArgb(245, 247, 250),
                    ForeColor = Color.DimGray,
                    Margin = new Padding(0)
                };
                tlp_LichTuan.Controls.Add(lblCa, 0, r + 1);

                for (int c = 0; c < 7; c++)
                {
                    FlowLayoutPanel flp = new FlowLayoutPanel
                    {
                        Dock = DockStyle.Fill,
                        FlowDirection = FlowDirection.TopDown,
                        WrapContents = false,
                        AutoScroll = true,
                        BackColor = Color.White,
                        Padding = new Padding(3),
                        Margin = new Padding(0)
                    };
                    _oLich[r, c] = flp;
                    tlp_LichTuan.Controls.Add(flp, c + 1, r + 1);
                }
            }
        }

        private DateTime LayThuHaiCuaTuan(DateTime ngay)
        {
            int diff = (7 + (ngay.DayOfWeek - DayOfWeek.Monday)) % 7;
            return ngay.AddDays(-1 * diff).Date;
        }

        public void TaiDuLieuVaVeLich()
        {
            // Nạp danh mục lớp để lấy Tên lớp, Môn học, Sĩ số
            _mapLop.Clear();
            DataTable dtLop = _lopBLL.LayDanhSach();
            if (dtLop != null)
            {
                foreach (DataRow r in dtLop.Rows)
                {
                    string maLop = r["MaLop"]?.ToString() ?? "";
                    if (!string.IsNullOrEmpty(maLop))
                        _mapLop[maLop] = r;
                }
            }

            _dtTKB = _tkbBLL.LayDanhSach();
            VeLichTuan();
        }

        private void VeLichTuan()
        {
            DateTime chuNhat = _ngayDauTuan.AddDays(6);
            lbl_KhoangTuan.Text = $"Tuần: {_ngayDauTuan:dd/MM/yyyy} - {chuNhat:dd/MM/yyyy}";

            string[] tenThu = { "Thứ 2", "Thứ 3", "Thứ 4", "Thứ 5", "Thứ 6", "Thứ 7", "Chủ nhật" };

            // Cập nhật tiêu đề cột ngày & tô nổi bật cột Hôm nay
            for (int c = 0; c < 7; c++)
            {
                DateTime ngayCot = _ngayDauTuan.AddDays(c);
                bool laHomNay = (ngayCot.Date == DateTime.Today);

                _lblHeaderNgay[c].Text = laHomNay
                    ? $"{tenThu[c]} ({ngayCot:dd/MM}) ★"
                    : $"{tenThu[c]} ({ngayCot:dd/MM})";
                _lblHeaderNgay[c].BackColor = laHomNay
                    ? Color.FromArgb(0, 120, 215)
                    : Color.FromArgb(236, 242, 249);
                _lblHeaderNgay[c].ForeColor = laHomNay
                    ? Color.White
                    : Color.FromArgb(24, 52, 94);

                for (int r = 0; r < 3; r++)
                {
                    _oLich[r, c].Controls.Clear();
                    _oLich[r, c].BackColor = laHomNay
                        ? Color.FromArgb(242, 248, 255)
                        : Color.White;
                }
            }

            if (_dtTKB == null) return;

            string tuKhoa = txt_TimLich.Text.Trim().ToLower();

            foreach (DataRow row in _dtTKB.Rows)
            {
                string trangThai = row["TrangThai"]?.ToString() ?? "";
                if (trangThai.Equals("Ngừng áp dụng", StringComparison.OrdinalIgnoreCase))
                    continue;

                int colThu = ChuyenThuThanhCot(row["ThuTrongTuan"]?.ToString() ?? "");
                if (colThu < 0) continue;

                // Kiểm tra lịch có hiệu lực trong ngày của tuần đang xem không
                DateTime ngayCot = _ngayDauTuan.AddDays(colThu);
                if (row["NgayBatDau"] != DBNull.Value && ngayCot < Convert.ToDateTime(row["NgayBatDau"]).Date)
                    continue;
                if (row["NgayKetThuc"] != DBNull.Value && ngayCot > Convert.ToDateTime(row["NgayKetThuc"]).Date)
                    continue;

                string maLop = row["MaLop"]?.ToString() ?? "";
                string tenLop = _mapLop.ContainsKey(maLop) ? (_mapLop[maLop]["TenLop"]?.ToString() ?? maLop) : maLop;
                string giaoVien = row["GiaoVien"]?.ToString() ?? "";
                string phongHoc = row["PhongHoc"]?.ToString() ?? "";

                // Lọc nhanh theo từ khóa
                if (!string.IsNullOrEmpty(tuKhoa))
                {
                    string gopChuoi = $"{maLop} {tenLop} {giaoVien} {phongHoc}".ToLower();
                    if (!gopChuoi.Contains(tuKhoa))
                        continue;
                }

                TimeSpan gioBD = row["GioBatDau"] != DBNull.Value ? (TimeSpan)row["GioBatDau"] : new TimeSpan(18, 0, 0);
                TimeSpan gioKT = row["GioKetThuc"] != DBNull.Value ? (TimeSpan)row["GioKetThuc"] : new TimeSpan(19, 30, 0);

                int rowCa = gioBD.Hours < 12 ? 0 : (gioBD.TotalMinutes < 17 * 60 + 30 ? 1 : 2);

                Button card = TaoTheLopTrenLich(maLop, tenLop, gioBD, gioKT, phongHoc, giaoVien, rowCa);
                _oLich[rowCa, colThu].Controls.Add(card);
            }
        }

        private int ChuyenThuThanhCot(string thu)
        {
            switch (thu.Trim().ToLower())
            {
                case "thứ 2": return 0;
                case "thứ 3": return 1;
                case "thứ 4": return 2;
                case "thứ 5": return 3;
                case "thứ 6": return 4;
                case "thứ 7": return 5;
                case "chủ nhật": return 6;
                default: return -1;
            }
        }

        private Button TaoTheLopTrenLich(string maLop, string tenLop, TimeSpan gioBD, TimeSpan gioKT, string phong, string gv, int rowCa)
        {
            Color[] mauNen =
            {
                Color.FromArgb(225, 245, 234), // Sáng: Xanh lá nhạt
                Color.FromArgb(255, 243, 224), // Chiều: Cam nhạt
                Color.FromArgb(227, 242, 253)  // Tối: Xanh dương nhạt
            };
            Color[] mauChu =
            {
                Color.FromArgb(14, 98, 50),
                Color.FromArgb(168, 82, 0),
                Color.FromArgb(13, 71, 161)
            };

            Button btnCard = new Button
            {
                Width = 122,
                Height = 64,
                BackColor = mauNen[rowCa],
                ForeColor = mauChu[rowCa],
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
                TextAlign = ContentAlignment.TopLeft,
                Padding = new Padding(4, 3, 2, 2),
                Margin = new Padding(0, 0, 0, 4),
                Cursor = Cursors.Hand,
                Tag = maLop,
                Text = $"{maLop} - {tenLop}\n{gioBD:hh\\:mm}-{gioKT:hh\\:mm} | P.{phong}\nGV: {gv}"
            };
            btnCard.FlatAppearance.BorderColor = mauChu[rowCa];
            btnCard.FlatAppearance.BorderSize = 1;
            btnCard.Click += TheLop_Click;

            return btnCard;
        }

        // Bấm vào 1 lớp trên lịch -> Xem thông tin chi tiết lớp & danh sách học viên
        private void TheLop_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not string maLop) return;

            DataTable dtHV = _dkBLL.LayDanhSachHocVienTrongLop(maLop);
            string thongTinLop = $"Mã lớp: {maLop}";

            if (_mapLop.TryGetValue(maLop, out DataRow? rLop))
            {
                thongTinLop = $"Lớp: {rLop["TenLop"]} ({maLop})   |   Môn: {rLop["MonHoc"]}   |   " +
                              $"GV: {rLop["GiaoVien"]}   |   Sĩ số: {dtHV?.Rows.Count ?? 0}/{rLop["SiSoToiDa"]}";
            }

            using (Form frmChiTiet = new Form())
            {
                frmChiTiet.Text = $"Chi tiết lớp học & Danh sách học viên - {maLop}";
                frmChiTiet.Size = new Size(820, 450);
                frmChiTiet.StartPosition = FormStartPosition.CenterParent;

                Label lblInfo = new Label
                {
                    Text = thongTinLop,
                    Dock = DockStyle.Top,
                    Height = 42,
                    Padding = new Padding(12, 0, 12, 0),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    BackColor = Color.FromArgb(236, 242, 249),
                    ForeColor = Color.FromArgb(24, 52, 94)
                };

                DataGridView dgvDS = new DataGridView
                {
                    Dock = DockStyle.Fill,
                    DataSource = dtHV,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    RowHeadersVisible = false,
                    BackgroundColor = Color.White
                };

                frmChiTiet.Controls.Add(dgvDS);
                frmChiTiet.Controls.Add(lblInfo);
                frmChiTiet.ShowDialog(this);
            }
        }

        // =====================================================================
        // 2. SỰ KIỆN THANH CÔNG CỤ LỊCH TUẦN
        // =====================================================================
        private void btn_TuanTruoc_Click(object? sender, EventArgs e)
        {
            _ngayDauTuan = _ngayDauTuan.AddDays(-7);
            VeLichTuan();
        }

        private void btn_HomNay_Click(object? sender, EventArgs e)
        {
            _ngayDauTuan = LayThuHaiCuaTuan(DateTime.Today);
            VeLichTuan();
        }

        private void btn_TuanSau_Click(object? sender, EventArgs e)
        {
            _ngayDauTuan = _ngayDauTuan.AddDays(7);
            VeLichTuan();
        }

        private void txt_TimLich_TextChanged(object? sender, EventArgs e)
        {
            VeLichTuan();
        }

        private void btn_LamMoi_Click(object? sender, EventArgs e)
        {
            txt_TimLich.Clear();
            _ngayDauTuan = LayThuHaiCuaTuan(DateTime.Today);
            TaiDuLieuVaVeLich();
        }

        // =====================================================================
        // 3. ĐIỀU HƯỚNG CÁC PHÂN HỆ QUẢN LÝ & TÀI KHOẢN
        // =====================================================================
        private void DanhDauMenuDangChon(Button btnChon)
        {
            Button[] dsMenu = { btn_MenuTrangChu, btn_MenuHocVien, btn_MenuLopHoc, btn_MenuGhiDanh, btn_MenuTKB, btn_MenuHocPhi };
            foreach (Button b in dsMenu)
            {
                b.BackColor = Color.FromArgb(34, 52, 82);
                b.FlatAppearance.BorderColor = Color.FromArgb(56, 78, 115);
                b.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            }
            btnChon.BackColor = Color.FromArgb(0, 120, 215);
            btnChon.FlatAppearance.BorderColor = Color.FromArgb(120, 195, 255);
            btnChon.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }

        private void btn_MenuTrangChu_Click(object? sender, EventArgs e)
        {
            DanhDauMenuDangChon(btn_MenuTrangChu);
            lbl_TieuDeTrang.Text = "LỊCH GIẢNG DẠY & HỌC TẬP TRONG TUẦN";

            if (_formConHienTai != null)
            {
                _formConHienTai.Close();
                _formConHienTai = null;
            }
            pnl_TrangChuView.Visible = true;
            TaiDuLieuVaVeLich();
        }

        // Hàm dùng chung để nhúng các Form phân hệ con vào vùng trung tâm
        private void MoFormCon(Form formCon, Button btnMenu, string tieuDe)
        {
            DanhDauMenuDangChon(btnMenu);
            lbl_TieuDeTrang.Text = tieuDe.ToUpper();
            pnl_TrangChuView.Visible = false;

            if (_formConHienTai != null)
            {
                _formConHienTai.Close();
            }

            _formConHienTai = formCon;
            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;
            pnl_MainContent.Controls.Add(formCon);
            formCon.BringToFront();
            formCon.Show();
        }

        private void btn_MenuPhanHe_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;

            // Khi tạo xong các Form con bên dưới, chỉ cần mở comment dòng tương ứng:
            if (btn == btn_MenuHocVien)
            {
                // MoFormCon(new frm_HocVien(), btn, "Quản lý Học viên");
                MessageBox.Show("Sẵn sàng nối Form Quản lý Học viên vào đây!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (btn == btn_MenuLopHoc)
            {
                // MoFormCon(new frm_LopHoc(), btn, "Quản lý Lớp học");
                MessageBox.Show("Sẵn sàng nối Form Quản lý Lớp học vào đây!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (btn == btn_MenuGhiDanh)
            {
                // MoFormCon(new frm_GhiDanh(), btn, "Quản lý Ghi danh");
                MessageBox.Show("Sẵn sàng nối Form Quản lý Ghi danh vào đây!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (btn == btn_MenuTKB)
            {
                // MoFormCon(new frm_ThoiKhoaBieu(), btn, "Quản lý Thời khóa biểu");
                MessageBox.Show("Sẵn sàng nối Form Quản lý Thời khóa biểu vào đây!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (btn == btn_MenuHocPhi)
            {
                // MoFormCon(new frm_HocPhi(), btn, "Quản lý Học phí & Công nợ");
                MessageBox.Show("Sẵn sàng nối Form Quản lý Học phí vào đây!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btn_DoiMatKhau_Click(object? sender, EventArgs e)
        {
            using (Form frmDoiMK = new Form())
            {
                frmDoiMK.Text = "Đổi mật khẩu tài khoản";
                frmDoiMK.Size = new Size(370, 235);
                frmDoiMK.StartPosition = FormStartPosition.CenterParent;
                frmDoiMK.FormBorderStyle = FormBorderStyle.FixedDialog;
                frmDoiMK.MaximizeBox = false;
                frmDoiMK.MinimizeBox = false;

                Label lblCu = new Label { Text = "Mật khẩu cũ:", Left = 20, Top = 22, Width = 115 };
                TextBox txtCu = new TextBox { Left = 140, Top = 19, Width = 190, UseSystemPasswordChar = true };

                Label lblMoi = new Label { Text = "Mật khẩu mới:", Left = 20, Top = 60, Width = 115 };
                TextBox txtMoi = new TextBox { Left = 140, Top = 57, Width = 190, UseSystemPasswordChar = true };

                Label lblXN = new Label { Text = "Xác nhận MK:", Left = 20, Top = 98, Width = 115 };
                TextBox txtXN = new TextBox { Left = 140, Top = 95, Width = 190, UseSystemPasswordChar = true };

                Button btnLuu = new Button { Text = "Lưu thay đổi", Left = 115, Top = 142, Width = 105, Height = 30 };
                Button btnHuy = new Button { Text = "Hủy", Left = 230, Top = 142, Width = 100, Height = 30 };

                btnHuy.Click += (s, ev) => frmDoiMK.Close();
                btnLuu.Click += (s, ev) =>
                {
                    string kq = _tkBLL.DoiMatKhau(txtCu.Text.Trim(), txtMoi.Text.Trim(), txtXN.Text.Trim());
                    if (kq.IndexOf("thành công", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        MessageBox.Show(kq, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        frmDoiMK.Close();
                    }
                    else
                    {
                        MessageBox.Show(kq, "Lỗi đổi mật khẩu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                };

                frmDoiMK.Controls.AddRange(new Control[] { lblCu, txtCu, lblMoi, txtMoi, lblXN, txtXN, btnLuu, btnHuy });
                frmDoiMK.AcceptButton = btnLuu;
                frmDoiMK.CancelButton = btnHuy;
                frmDoiMK.ShowDialog(this);
            }
        }

        private void btn_DangXuat_Click(object? sender, EventArgs e)
        {
            DialogResult rs = MessageBox.Show("Bạn muốn đăng xuất khỏi phiên làm việc hiện tại?",
                "Xác nhận đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (rs == DialogResult.Yes)
            {
                _tkBLL.DangXuat();
                this.Close(); // Tự động quay về frm_DangNhap
            }
        }

        private void lbl_Brand_Click(object sender, EventArgs e)
        {

        }
    }
}
