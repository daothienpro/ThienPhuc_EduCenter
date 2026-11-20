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
using ThienPhuc_EduCenter.DTO;

namespace ThienPhuc_EduCenter.GUI
{
    public partial class frm_HocPhi : Form
    {
        private readonly PhieuThuBLL _ptBLL = new PhieuThuBLL();
        private readonly LopHocBLL _lopBLL = new LopHocBLL();
        private readonly ChiTietDangKyBLL _dkBLL = new ChiTietDangKyBLL();

        private DataTable? _dtPhieuThu;
        private DataTable? _dtLop;
        private DataTable? _dtHocVienTrongLop;

        private bool _dangNapDuLieu = false;
        private decimal _noHienTai = 0;

        public frm_HocPhi()
        {
            InitializeComponent();
        }
        private void frm_HocPhi_Load(object? sender, EventArgs e)
        {
            cbo_KyHoc.SelectedIndex = 0;
            cbo_PhuongThuc.SelectedIndex = 0;
            cbo_LocTrangThai.SelectedIndex = 0;

            TaiDanhSachPhieuThu();
            NapDanhSachLop();
            LamMoiForm();
        }

        private void NapDanhSachLop()
        {
            _dangNapDuLieu = true;
            string? maLopCu = cbo_MaLop.SelectedValue?.ToString();
            _dtLop = _lopBLL.LayDanhSach();

            if (_dtLop != null && _dtLop.Rows.Count > 0)
            {
                if (!_dtLop.Columns.Contains("HienThi"))
                {
                    _dtLop.Columns.Add("HienThi", typeof(string));
                    foreach (DataRow r in _dtLop.Rows)
                    {
                        string ma = r["MaLop"]?.ToString() ?? "";
                        string ten = _dtLop.Columns.Contains("TenLop") ? (r["TenLop"]?.ToString() ?? "") : "";
                        r["HienThi"] = string.IsNullOrEmpty(ten) ? ma : $"{ma} - {ten}";
                    }
                }

                cbo_MaLop.DataSource = _dtLop;
                cbo_MaLop.DisplayMember = "HienThi";
                cbo_MaLop.ValueMember = "MaLop";

                if (!string.IsNullOrEmpty(maLopCu))
                    cbo_MaLop.SelectedValue = maLopCu;
            }
            else
            {
                cbo_MaLop.DataSource = null;
            }
            _dangNapDuLieu = false;

            NapHocVienTheoLop();
        }

        private void cbo_MaLop_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_dangNapDuLieu) return;
            NapHocVienTheoLop();
        }

        private void NapHocVienTheoLop()
        {
            _dangNapDuLieu = true;
            string maLop = cbo_MaLop.SelectedValue?.ToString() ?? "";

            if (string.IsNullOrEmpty(maLop))
            {
                cbo_MaHocVien.DataSource = null;
                _dangNapDuLieu = false;
                CapNhatThongTinCongNo();
                return;
            }

            _dtHocVienTrongLop = _dkBLL.LayDanhSachHocVienTrongLop(maLop);
            if (_dtHocVienTrongLop != null && _dtHocVienTrongLop.Rows.Count > 0)
            {
                if (!_dtHocVienTrongLop.Columns.Contains("HienThi"))
                {
                    _dtHocVienTrongLop.Columns.Add("HienThi", typeof(string));
                    foreach (DataRow r in _dtHocVienTrongLop.Rows)
                    {
                        string ma = r["MaHocVien"]?.ToString() ?? "";
                        string ten = _dtHocVienTrongLop.Columns.Contains("HoTen") ? (r["HoTen"]?.ToString() ?? "") : "";
                        string sdt = _dtHocVienTrongLop.Columns.Contains("SoDienThoai") ? (r["SoDienThoai"]?.ToString() ?? "") : "";
                        r["HienThi"] = string.IsNullOrEmpty(sdt) ? $"{ma} - {ten}" : $"{ma} - {ten} ({sdt})";
                    }
                }

                cbo_MaHocVien.DataSource = _dtHocVienTrongLop;
                cbo_MaHocVien.DisplayMember = "HienThi";
                cbo_MaHocVien.ValueMember = "MaHocVien";
            }
            else
            {
                cbo_MaHocVien.DataSource = null;
            }

            _dangNapDuLieu = false;
            CapNhatThongTinCongNo();
        }

        private void cbo_MaHocVien_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_dangNapDuLieu) return;
            CapNhatThongTinCongNo();
        }

        private void CapNhatThongTinCongNo()
        {
            string maLop = cbo_MaLop.SelectedValue?.ToString() ?? "";
            string maHV = cbo_MaHocVien.SelectedValue?.ToString() ?? "";

            decimal hocPhiGoc = 0;
            if (cbo_MaLop.SelectedItem is DataRowView drv &&
                drv.DataView?.Table?.Columns.Contains("MucHocPhi") == true &&
                drv["MucHocPhi"] != DBNull.Value)
            {
                hocPhiGoc = Convert.ToDecimal(drv["MucHocPhi"]);
            }

            txt_HocPhiLop.Text = $"{hocPhiGoc:N0} VNĐ";

            if (string.IsNullOrEmpty(maLop))
            {
                _noHienTai = 0;
                txt_ConNo.Text = "0 VNĐ";
                lbl_ChiTietNo.Text = "Chưa có dữ liệu lớp học trong hệ thống.";
                lbl_ChiTietNo.ForeColor = Color.Firebrick;
                return;
            }

            if (string.IsNullOrEmpty(maHV))
            {
                _noHienTai = 0;
                txt_ConNo.Text = "0 VNĐ";
                lbl_ChiTietNo.Text = "Lớp này hiện chưa có học viên ghi danh (vui lòng ghi danh học viên trước khi thu học phí).";
                lbl_ChiTietNo.ForeColor = Color.Firebrick;
                nud_SoTienThu.Value = 0;
                return;
            }

            _noHienTai = _ptBLL.TinhCongNo(maHV, maLop);
            if (_noHienTai < 0) _noHienTai = 0;
            decimal daDong = Math.Max(0, hocPhiGoc - _noHienTai);

            txt_ConNo.Text = $"{_noHienTai:N0} VNĐ";

            if (_noHienTai == 0)
            {
                txt_ConNo.ForeColor = Color.FromArgb(16, 137, 62);
                lbl_ChiTietNo.Text = $"Học phí gốc: {hocPhiGoc:N0} VNĐ   |   Đã đóng: {daDong:N0} VNĐ   |   Trạng thái: ĐÃ HOÀN THÀNH HỌC PHÍ";
                lbl_ChiTietNo.ForeColor = Color.FromArgb(16, 137, 62);
                nud_SoTienThu.Value = 0;
            }
            else
            {
                txt_ConNo.ForeColor = Color.Firebrick;
                lbl_ChiTietNo.Text = $"Học phí gốc: {hocPhiGoc:N0} VNĐ   |   Đã đóng: {daDong:N0} VNĐ   |   Còn thiếu: {_noHienTai:N0} VNĐ";
                lbl_ChiTietNo.ForeColor = Color.FromArgb(180, 83, 9);
                nud_SoTienThu.Value = Math.Min(nud_SoTienThu.Maximum, _noHienTai);
            }
        }

        private void TaiDanhSachPhieuThu()
        {
            _dtPhieuThu = _ptBLL.LayDanhSach();
            dgv_PhieuThu.DataSource = _dtPhieuThu;
            DinhDangCotGrid();
            ApDungBoLoc();
        }

        private void DinhDangCotGrid()
        {
            var headers = new Dictionary<string, string>
            {
                { "MaPhieuThu", "Mã Phiếu" },
                { "MaHocVien", "Mã HV" },
                { "HoTen", "Họ và Tên" },
                { "MaLop", "Mã Lớp" },
                { "TenLop", "Tên Lớp" },
                { "KyHoc", "Kỳ Học" },
                { "HocPhiPhaiDong", "Học Phí Gốc" },
                { "SoTienDaDong", "Số Tiền Thu" },
                { "SoTienConThieu", "Còn Thiếu" },
                { "NgayThanhToan", "Ngày Thu" },
                { "PhuongThucThanhToan", "Hình Thức" },
                { "TrangThai", "Trạng Thái" }
            };

            foreach (var item in headers)
            {
                if (dgv_PhieuThu.Columns.Contains(item.Key))
                    dgv_PhieuThu.Columns[item.Key]!.HeaderText = item.Value;
            }

            string[] moneyCols = { "HocPhiPhaiDong", "SoTienDaDong", "SoTienConThieu" };
            foreach (string col in moneyCols)
            {
                if (dgv_PhieuThu.Columns.Contains(col))
                    dgv_PhieuThu.Columns[col]!.DefaultCellStyle.Format = "N0";
            }

            if (dgv_PhieuThu.Columns.Contains("NgayThanhToan"))
                dgv_PhieuThu.Columns["NgayThanhToan"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private string TaoMaPhieuThuGoiY()
        {
            int maxSo = 0;
            if (_dtPhieuThu != null && _dtPhieuThu.Columns.Contains("MaPhieuThu"))
            {
                foreach (DataRow r in _dtPhieuThu.Rows)
                {
                    string ma = r["MaPhieuThu"]?.ToString() ?? "";
                    if (ma.StartsWith("PT", StringComparison.OrdinalIgnoreCase) &&
                        int.TryParse(ma.Substring(2), out int so))
                    {
                        if (so > maxSo) maxSo = so;
                    }
                }
            }
            return "PT" + (maxSo + 1).ToString("D3");
        }

        private void LamMoiForm()
        {
            txt_MaPT.Enabled = true;
            txt_MaPT.Text = TaoMaPhieuThuGoiY();
            cbo_KyHoc.SelectedIndex = 0;
            cbo_PhuongThuc.SelectedIndex = 0;
            dtp_NgayThanhToan.Value = DateTime.Today;

            btn_ThuTien.Enabled = true;
            btn_DienDuNo.Enabled = true;

            CapNhatThongTinCongNo();
        }

        private void btn_DienDuNo_Click(object? sender, EventArgs e)
        {
            if (_noHienTai > 0)
                nud_SoTienThu.Value = Math.Min(nud_SoTienThu.Maximum, _noHienTai);
        }

        private void btn_ThuTien_Click(object? sender, EventArgs e)
        {
            string maLop = cbo_MaLop.SelectedValue?.ToString() ?? "";
            string maHV = cbo_MaHocVien.SelectedValue?.ToString() ?? "";

            if (string.IsNullOrEmpty(maLop) || string.IsNullOrEmpty(maHV))
            {
                MessageBox.Show("Vui lòng chọn đầy đủ Lớp học và Học viên đã ghi danh!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PhieuThu pt = new PhieuThu
            {
                MaPhieuThu = txt_MaPT.Text.Trim(),
                MaLop = maLop,
                MaHocVien = maHV,
                KyHoc = cbo_KyHoc.Text.Trim(),
                SoTienDaDong = nud_SoTienThu.Value,
                NgayThanhToan = dtp_NgayThanhToan.Value,
                PhuongThucThanhToan = cbo_PhuongThuc.Text.Trim()
            };

            string ketQua = _ptBLL.LapPhieuThu(pt);
            if (ketQua.Contains("thành công", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(ketQua, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachPhieuThu();
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(ketQua, "Không thể lập phiếu thu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_LamMoi_Click(object? sender, EventArgs e)
        {
            txt_TimKiem.Clear();
            cbo_LocTrangThai.SelectedIndex = 0;
            TaiDanhSachPhieuThu();
            NapDanhSachLop();
            LamMoiForm();
        }

        private void dgv_PhieuThu_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgv_PhieuThu.Rows[e.RowIndex];

            if (dgv_PhieuThu.Columns.Contains("MaPhieuThu"))
            {
                txt_MaPT.Text = row.Cells["MaPhieuThu"].Value?.ToString() ?? "";
                txt_MaPT.Enabled = false;
            }

            if (dgv_PhieuThu.Columns.Contains("MaLop"))
            {
                string maLop = row.Cells["MaLop"].Value?.ToString() ?? "";
                cbo_MaLop.SelectedValue = maLop;
            }

            if (dgv_PhieuThu.Columns.Contains("MaHocVien"))
            {
                string maHV = row.Cells["MaHocVien"].Value?.ToString() ?? "";
                cbo_MaHocVien.SelectedValue = maHV;
            }

            if (dgv_PhieuThu.Columns.Contains("KyHoc"))
                cbo_KyHoc.Text = row.Cells["KyHoc"].Value?.ToString() ?? "";

            if (dgv_PhieuThu.Columns.Contains("SoTienDaDong") && row.Cells["SoTienDaDong"].Value != DBNull.Value && row.Cells["SoTienDaDong"].Value != null)
                nud_SoTienThu.Value = Math.Min(nud_SoTienThu.Maximum, Convert.ToDecimal(row.Cells["SoTienDaDong"].Value));

            if (dgv_PhieuThu.Columns.Contains("PhuongThucThanhToan"))
                cbo_PhuongThuc.Text = row.Cells["PhuongThucThanhToan"].Value?.ToString() ?? "Tiền mặt";

            if (dgv_PhieuThu.Columns.Contains("NgayThanhToan") && row.Cells["NgayThanhToan"].Value != DBNull.Value && row.Cells["NgayThanhToan"].Value != null)
                dtp_NgayThanhToan.Value = Convert.ToDateTime(row.Cells["NgayThanhToan"].Value);

            btn_ThuTien.Enabled = false;
            btn_DienDuNo.Enabled = false;
        }

        private void BoLoc_Changed(object? sender, EventArgs e)
        {
            ApDungBoLoc();
        }

        private void ApDungBoLoc()
        {
            if (_dtPhieuThu == null) return;

            var dieuKien = new List<string>();

            if (cbo_LocTrangThai.SelectedIndex > 0 && _dtPhieuThu.Columns.Contains("TrangThai"))
            {
                string tt = (cbo_LocTrangThai.SelectedItem?.ToString() ?? "").Replace("'", "''");
                dieuKien.Add($"TrangThai = '{tt}'");
            }

            string kw = txt_TimKiem.Text.Trim().Replace("'", "''");
            if (!string.IsNullOrEmpty(kw))
            {
                var sub = new List<string>();
                if (_dtPhieuThu.Columns.Contains("MaPhieuThu")) sub.Add($"MaPhieuThu LIKE '%{kw}%'");
                if (_dtPhieuThu.Columns.Contains("MaHocVien")) sub.Add($"MaHocVien LIKE '%{kw}%'");
                if (_dtPhieuThu.Columns.Contains("HoTen")) sub.Add($"HoTen LIKE '%{kw}%'");
                if (_dtPhieuThu.Columns.Contains("MaLop")) sub.Add($"MaLop LIKE '%{kw}%'");
                if (_dtPhieuThu.Columns.Contains("TenLop")) sub.Add($"TenLop LIKE '%{kw}%'");
                if (_dtPhieuThu.Columns.Contains("KyHoc")) sub.Add($"KyHoc LIKE '%{kw}%'");
                if (sub.Count > 0)
                    dieuKien.Add("(" + string.Join(" OR ", sub) + ")");
            }

            _dtPhieuThu.DefaultView.RowFilter = string.Join(" AND ", dieuKien);

            decimal tongThucThu = 0;
            if (_dtPhieuThu.Columns.Contains("SoTienDaDong"))
            {
                foreach (DataRowView drv in _dtPhieuThu.DefaultView)
                {
                    if (drv["SoTienDaDong"] != DBNull.Value)
                        tongThucThu += Convert.ToDecimal(drv["SoTienDaDong"]);
                }
            }

            lbl_TongSo.Text = $"Tổng: {_dtPhieuThu.DefaultView.Count} phiếu | Thực thu: {tongThucThu:N0} VNĐ";
        }
    }
}
