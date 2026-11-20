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
    public partial class frm_GhiDanh : Form
    {
        private readonly ChiTietDangKyBLL _dkBLL = new ChiTietDangKyBLL();
        private readonly LopHocBLL _lopBLL = new LopHocBLL();
        private readonly HocVienBLL _hvBLL = new HocVienBLL();

        private DataTable? _dtLop;
        private DataTable? _dtHocVien;
        private DataTable? _dtGhiDanh;

        public frm_GhiDanh()
        {
            InitializeComponent();
        }

        private void frm_GhiDanh_Load(object? sender, EventArgs e)
        {
            cbo_TrangThai.SelectedIndex = 0;
            NapDanhSachHocVien();
            NapDanhSachLop();
            LamMoiForm();
        }

        private void NapDanhSachLop()
        {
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

                CapNhatThongTinLopVaDanhSach();
            }
            else
            {
                cbo_MaLop.DataSource = null;
                lbl_ThongTinLop.Text = "Chưa có dữ liệu lớp học trong hệ thống (cần có lớp học để thực hiện ghi danh).";
                lbl_ThongTinLop.ForeColor = Color.Firebrick;
                dgv_GhiDanh.DataSource = null;
                lbl_TongSo.Text = "Tổng: 0 học viên";
            }
        }

        private void NapDanhSachHocVien()
        {
            _dtHocVien = _hvBLL.LayDanhSach();
            if (_dtHocVien != null && _dtHocVien.Rows.Count > 0)
            {
                if (!_dtHocVien.Columns.Contains("HienThi"))
                {
                    _dtHocVien.Columns.Add("HienThi", typeof(string));
                    foreach (DataRow r in _dtHocVien.Rows)
                    {
                        string ma = r["MaHocVien"]?.ToString() ?? "";
                        string ten = _dtHocVien.Columns.Contains("HoTen") ? (r["HoTen"]?.ToString() ?? "") : "";
                        string sdt = _dtHocVien.Columns.Contains("SoDienThoai") ? (r["SoDienThoai"]?.ToString() ?? "") : "";
                        r["HienThi"] = string.IsNullOrEmpty(sdt) ? $"{ma} - {ten}" : $"{ma} - {ten} ({sdt})";
                    }
                }

                cbo_MaHocVien.DataSource = _dtHocVien;
                cbo_MaHocVien.DisplayMember = "HienThi";
                cbo_MaHocVien.ValueMember = "MaHocVien";
            }
            else
            {
                cbo_MaHocVien.DataSource = null;
            }
        }

        private void cbo_MaLop_SelectedIndexChanged(object? sender, EventArgs e)
        {
            CapNhatThongTinLopVaDanhSach();
        }

        private void CapNhatThongTinLopVaDanhSach()
        {
            if (cbo_MaLop.SelectedItem is not DataRowView drv) return;

            string maLop = drv["MaLop"]?.ToString() ?? "";
            string mon = drv.DataView?.Table?.Columns.Contains("MonHoc") == true ? (drv["MonHoc"]?.ToString() ?? "") : "";
            string gv = drv.DataView?.Table?.Columns.Contains("GiaoVien") == true ? (drv["GiaoVien"]?.ToString() ?? "") : "";
            int hienTai = drv.DataView?.Table?.Columns.Contains("SiSoHienTai") == true && drv["SiSoHienTai"] != DBNull.Value
                ? Convert.ToInt32(drv["SiSoHienTai"]) : 0;
            int toiDa = drv.DataView?.Table?.Columns.Contains("SiSoToiDa") == true && drv["SiSoToiDa"] != DBNull.Value
                ? Convert.ToInt32(drv["SiSoToiDa"]) : 0;
            string tt = drv.DataView?.Table?.Columns.Contains("TrangThai") == true ? (drv["TrangThai"]?.ToString() ?? "") : "";

            lbl_ThongTinLop.Text = $"Môn: {mon}   |   Giáo viên: {gv}   |   Sĩ số: {hienTai}/{toiDa}   |   Trạng thái: {tt}";
            lbl_ThongTinLop.ForeColor = (toiDa > 0 && hienTai >= toiDa) ? Color.Firebrick : Color.FromArgb(16, 137, 62);

            _dtGhiDanh = _dkBLL.LayDanhSachHocVienTrongLop(maLop);
            dgv_GhiDanh.DataSource = _dtGhiDanh;
            DinhDangCotGrid();
            ApDungBoLoc();
        }

        private void DinhDangCotGrid()
        {
            var headers = new Dictionary<string, string>
            {
                { "MaChiTietDK", "Mã Ghi Danh" },
                { "MaHocVien", "Mã Học Viên" },
                { "HoTen", "Họ và Tên" },
                { "SoDienThoai", "Số Điện Thoại" },
                { "GioiTinh", "Giới Tính" },
                { "NgaySinh", "Ngày Sinh" },
                { "NgayBatDau", "Ngày Bắt Đầu" },
                { "NgayKetThuc", "Ngày Kết Thúc" },
                { "TrangThaiHocTap", "Trạng Thái Học" },
                { "TrangThai", "Trạng Thái" }
            };

            foreach (var item in headers)
            {
                if (dgv_GhiDanh.Columns.Contains(item.Key))
                    dgv_GhiDanh.Columns[item.Key]!.HeaderText = item.Value;
            }

            string[] dateCols = { "NgaySinh", "NgayBatDau", "NgayKetThuc" };
            foreach (string col in dateCols)
            {
                if (dgv_GhiDanh.Columns.Contains(col))
                    dgv_GhiDanh.Columns[col]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }

        private string TaoMaDKGoiY()
        {
            int maxSo = 0;
            if (_dtLop != null && _dtLop.Rows.Count <= 50)
            {
                foreach (DataRow rLop in _dtLop.Rows)
                {
                    string maLop = rLop["MaLop"]?.ToString() ?? "";
                    DataTable dtTemp = _dkBLL.LayDanhSachHocVienTrongLop(maLop);
                    if (dtTemp != null && dtTemp.Columns.Contains("MaChiTietDK"))
                    {
                        foreach (DataRow r in dtTemp.Rows)
                        {
                            string ma = r["MaChiTietDK"]?.ToString() ?? "";
                            if (ma.StartsWith("DK", StringComparison.OrdinalIgnoreCase) &&
                                int.TryParse(ma.Substring(2), out int so))
                            {
                                if (so > maxSo) maxSo = so;
                            }
                        }
                    }
                }
            }
            return "DK" + (maxSo + 1).ToString("D3");
        }

        private void LamMoiForm()
        {
            txt_MaDK.Enabled = true;
            txt_MaDK.Text = TaoMaDKGoiY();

            if (cbo_MaHocVien.Items.Count > 0)
                cbo_MaHocVien.SelectedIndex = 0;

            dtp_NgayBatDau.Value = DateTime.Today;
            dtp_NgayKetThuc.Checked = true;
            dtp_NgayKetThuc.Value = DateTime.Today.AddMonths(3);
            cbo_TrangThai.SelectedIndex = 0;

            btn_GhiDanh.Enabled = true;
            btn_HuyGhiDanh.Enabled = false;
        }

        private void btn_GhiDanh_Click(object? sender, EventArgs e)
        {
            string maLop = cbo_MaLop.SelectedValue?.ToString() ?? "";
            string maHV = cbo_MaHocVien.SelectedValue?.ToString() ?? "";

            if (string.IsNullOrEmpty(maLop))
            {
                MessageBox.Show("Chưa có lớp học nào để ghi danh!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(maHV))
            {
                MessageBox.Show("Vui lòng chọn học viên cần ghi danh!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ChiTietDangKy ctdk = new ChiTietDangKy
            {
                MaChiTietDK = txt_MaDK.Text.Trim(),
                MaLop = maLop,
                MaHocVien = maHV,
                NgayBatDau = dtp_NgayBatDau.Value.Date,
                NgayKetThuc = dtp_NgayKetThuc.Checked ? dtp_NgayKetThuc.Value.Date : null,
                TrangThaiHocTap = cbo_TrangThai.SelectedItem?.ToString() ?? "Đang học"
            };

            string ketQua = _dkBLL.GhiDanhHocVien(ctdk);
            if (ketQua.Contains("thành công", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(ketQua, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                NapDanhSachLop(); // Cập nhật lại sĩ số hiện tại (+1)
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(ketQua, "Không thể ghi danh", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_HuyGhiDanh_Click(object? sender, EventArgs e)
        {
            string maLop = cbo_MaLop.SelectedValue?.ToString() ?? "";
            string maHV = cbo_MaHocVien.SelectedValue?.ToString() ?? "";

            if (string.IsNullOrEmpty(maLop) || string.IsNullOrEmpty(maHV)) return;

            DialogResult rs = MessageBox.Show(
                $"Xác nhận hủy ghi danh học viên '{cbo_MaHocVien.Text}' khỏi lớp '{cbo_MaLop.Text}'?",
                "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (rs != DialogResult.Yes) return;

            string ketQua = _dkBLL.HuyGhiDanh(maHV, maLop);
            if (ketQua.Contains("thành công", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(ketQua, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                NapDanhSachLop(); // Cập nhật lại sĩ số hiện tại (-1)
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(ketQua, "Từ chối hủy ghi danh", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_LamMoi_Click(object? sender, EventArgs e)
        {
            txt_TimKiem.Clear();
            NapDanhSachHocVien();
            NapDanhSachLop();
            LamMoiForm();
        }

        private void dgv_GhiDanh_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgv_GhiDanh.Rows[e.RowIndex];

            if (dgv_GhiDanh.Columns.Contains("MaChiTietDK"))
            {
                txt_MaDK.Text = row.Cells["MaChiTietDK"].Value?.ToString() ?? "";
                txt_MaDK.Enabled = false;
            }

            if (dgv_GhiDanh.Columns.Contains("MaHocVien"))
            {
                string maHV = row.Cells["MaHocVien"].Value?.ToString() ?? "";
                cbo_MaHocVien.SelectedValue = maHV;
            }

            if (dgv_GhiDanh.Columns.Contains("NgayBatDau") && row.Cells["NgayBatDau"].Value != DBNull.Value && row.Cells["NgayBatDau"].Value != null)
                dtp_NgayBatDau.Value = Convert.ToDateTime(row.Cells["NgayBatDau"].Value);

            if (dgv_GhiDanh.Columns.Contains("NgayKetThuc"))
            {
                if (row.Cells["NgayKetThuc"].Value != DBNull.Value && row.Cells["NgayKetThuc"].Value != null)
                {
                    dtp_NgayKetThuc.Checked = true;
                    dtp_NgayKetThuc.Value = Convert.ToDateTime(row.Cells["NgayKetThuc"].Value);
                }
                else
                {
                    dtp_NgayKetThuc.Checked = false;
                }
            }

            if (dgv_GhiDanh.Columns.Contains("TrangThaiHocTap"))
                cbo_TrangThai.SelectedItem = row.Cells["TrangThaiHocTap"].Value?.ToString() ?? "Đang học";

            btn_GhiDanh.Enabled = false;
            btn_HuyGhiDanh.Enabled = true;
        }

        private void txt_TimKiem_TextChanged(object? sender, EventArgs e)
        {
            ApDungBoLoc();
        }

        private void ApDungBoLoc()
        {
            if (_dtGhiDanh == null) return;

            string kw = txt_TimKiem.Text.Trim().Replace("'", "''");
            if (string.IsNullOrEmpty(kw))
            {
                _dtGhiDanh.DefaultView.RowFilter = "";
            }
            else
            {
                var sub = new List<string>();
                if (_dtGhiDanh.Columns.Contains("MaChiTietDK")) sub.Add($"MaChiTietDK LIKE '%{kw}%'");
                if (_dtGhiDanh.Columns.Contains("MaHocVien")) sub.Add($"MaHocVien LIKE '%{kw}%'");
                if (_dtGhiDanh.Columns.Contains("HoTen")) sub.Add($"HoTen LIKE '%{kw}%'");
                if (_dtGhiDanh.Columns.Contains("SoDienThoai")) sub.Add($"SoDienThoai LIKE '%{kw}%'");
                _dtGhiDanh.DefaultView.RowFilter = sub.Count > 0 ? string.Join(" OR ", sub) : "";
            }

            lbl_TongSo.Text = $"Tổng: {_dtGhiDanh.DefaultView.Count} học viên";
        }
    }
}
