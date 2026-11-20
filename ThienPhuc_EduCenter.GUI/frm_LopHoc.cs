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
    public partial class frm_LopHoc : Form
    {
        private readonly LopHocBLL _lopBLL = new LopHocBLL();
        private DataTable? _dtLopHoc;

        public frm_LopHoc()
        {
            InitializeComponent();
        }

        private void frm_LopHoc_Load(object? sender, EventArgs e)
        {
            cbo_MonHoc.SelectedIndex = 0;
            cbo_KhoiHoc.SelectedIndex = 4; // Mặc định Khối 10
            cbo_TrangThai.SelectedIndex = 0;
            cbo_LocTrangThai.SelectedIndex = 0;

            TaiDanhSachLop();
            LamMoiForm();
        }

        private void TaiDanhSachLop()
        {
            _dtLopHoc = _lopBLL.LayDanhSach();
            dgv_LopHoc.DataSource = _dtLopHoc;
            DinhDangCotGrid();
            ApDungBoLoc();
        }

        private void DinhDangCotGrid()
        {
            var headers = new Dictionary<string, string>
            {
                { "MaLop", "Mã Lớp" },
                { "TenLop", "Tên Lớp" },
                { "MonHoc", "Môn Học" },
                { "KhoiHoc", "Khối" },
                { "GiaoVien", "Giáo Viên" },
                { "MucHocPhi", "Học Phí (VNĐ)" },
                { "SiSoToiDa", "Sĩ Số Tối Đa" },
                { "SiSoHienTai", "Sĩ Số Hiện Tại" },
                { "NgayKhaiGiang", "Khai Giảng" },
                { "NgayKetThuc", "Kết Thúc" },
                { "PhongHoc", "Phòng" },
                { "TrangThai", "Trạng Thái" }
            };

            foreach (var item in headers)
            {
                if (dgv_LopHoc.Columns.Contains(item.Key))
                    dgv_LopHoc.Columns[item.Key]!.HeaderText = item.Value;
            }

            if (dgv_LopHoc.Columns.Contains("MucHocPhi"))
                dgv_LopHoc.Columns["MucHocPhi"]!.DefaultCellStyle.Format = "N0";
            if (dgv_LopHoc.Columns.Contains("NgayKhaiGiang"))
                dgv_LopHoc.Columns["NgayKhaiGiang"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            if (dgv_LopHoc.Columns.Contains("NgayKetThuc"))
                dgv_LopHoc.Columns["NgayKetThuc"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private string TaoMaLopGoiY()
        {
            int maxSo = 0;
            if (_dtLopHoc != null && _dtLopHoc.Columns.Contains("MaLop"))
            {
                foreach (DataRow r in _dtLopHoc.Rows)
                {
                    string ma = r["MaLop"]?.ToString() ?? "";
                    if (ma.StartsWith("LH", StringComparison.OrdinalIgnoreCase) &&
                        int.TryParse(ma.Substring(2), out int so))
                    {
                        if (so > maxSo) maxSo = so;
                    }
                }
            }
            return "LH" + (maxSo + 1).ToString("D3");
        }

        private LopHoc LayDuLieuTuForm()
        {
            int.TryParse(txt_SiSoHienTai.Text.Trim(), out int siSoHT);

            return new LopHoc
            {
                MaLop = txt_MaLop.Text.Trim(),
                TenLop = txt_TenLop.Text.Trim(),
                MonHoc = cbo_MonHoc.Text.Trim(),
                KhoiHoc = cbo_KhoiHoc.Text.Trim(),
                GiaoVien = txt_GiaoVien.Text.Trim(),
                MucHocPhi = nud_MucHocPhi.Value,
                SiSoToiDa = (int)nud_SiSoToiDa.Value,
                SiSoHienTai = siSoHT,
                NgayKhaiGiang = dtp_NgayKhaiGiang.Value.Date,
                NgayKetThuc = dtp_NgayKetThuc.Checked ? dtp_NgayKetThuc.Value.Date : null,
                PhongHoc = txt_PhongHoc.Text.Trim(),
                TrangThai = cbo_TrangThai.Text.Trim()
            };
        }

        private void LamMoiForm()
        {
            txt_MaLop.Enabled = true;
            txt_MaLop.Text = TaoMaLopGoiY();
            txt_TenLop.Clear();
            cbo_MonHoc.SelectedIndex = 0;
            cbo_KhoiHoc.SelectedIndex = 4;
            txt_GiaoVien.Clear();
            txt_PhongHoc.Clear();
            nud_MucHocPhi.Value = 500000;
            nud_SiSoToiDa.Value = 25;
            txt_SiSoHienTai.Text = "0";
            dtp_NgayKhaiGiang.Value = DateTime.Today;
            dtp_NgayKetThuc.Checked = true;
            dtp_NgayKetThuc.Value = DateTime.Today.AddMonths(3);
            cbo_TrangThai.SelectedIndex = 0;

            btn_Them.Enabled = true;
            btn_Sua.Enabled = false;
            btn_Xoa.Enabled = false;
            txt_TenLop.Focus();
        }

        private void btn_Them_Click(object? sender, EventArgs e)
        {
            LopHoc lop = LayDuLieuTuForm();
            string ketQua = _lopBLL.KiemTraVaThemLop(lop);

            if (ketQua.Contains("thành công", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(ketQua, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachLop();
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(ketQua, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_Sua_Click(object? sender, EventArgs e)
        {
            LopHoc lop = LayDuLieuTuForm();
            string ketQua = _lopBLL.KiemTraVaSuaLop(lop);

            if (ketQua.Contains("thành công", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(ketQua, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachLop();
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(ketQua, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_Xoa_Click(object? sender, EventArgs e)
        {
            string maLop = txt_MaLop.Text.Trim();
            if (string.IsNullOrEmpty(maLop)) return;

            DialogResult rs = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa lớp '{txt_TenLop.Text}' ({maLop})?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (rs != DialogResult.Yes) return;

            string ketQua = _lopBLL.XoaLopHoc(maLop);
            if (ketQua.Contains("thành công", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(ketQua, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachLop();
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(ketQua, "Không thể xóa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_LamMoi_Click(object? sender, EventArgs e)
        {
            txt_TimKiem.Clear();
            cbo_LocTrangThai.SelectedIndex = 0;
            TaiDanhSachLop();
            LamMoiForm();
        }

        private void dgv_LopHoc_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgv_LopHoc.Rows[e.RowIndex];
            txt_MaLop.Text = row.Cells["MaLop"].Value?.ToString() ?? "";
            txt_MaLop.Enabled = false;

            txt_TenLop.Text = row.Cells["TenLop"].Value?.ToString() ?? "";
            cbo_MonHoc.Text = row.Cells["MonHoc"].Value?.ToString() ?? "";
            cbo_KhoiHoc.Text = row.Cells["KhoiHoc"].Value?.ToString() ?? "";
            txt_GiaoVien.Text = row.Cells["GiaoVien"].Value?.ToString() ?? "";
            txt_PhongHoc.Text = row.Cells["PhongHoc"].Value?.ToString() ?? "";

            if (row.Cells["MucHocPhi"].Value != DBNull.Value && row.Cells["MucHocPhi"].Value != null)
                nud_MucHocPhi.Value = Math.Min(nud_MucHocPhi.Maximum, Convert.ToDecimal(row.Cells["MucHocPhi"].Value));

            if (row.Cells["SiSoToiDa"].Value != DBNull.Value && row.Cells["SiSoToiDa"].Value != null)
                nud_SiSoToiDa.Value = Math.Max(nud_SiSoToiDa.Minimum, Convert.ToDecimal(row.Cells["SiSoToiDa"].Value));

            txt_SiSoHienTai.Text = row.Cells["SiSoHienTai"].Value?.ToString() ?? "0";

            if (row.Cells["NgayKhaiGiang"].Value != DBNull.Value && row.Cells["NgayKhaiGiang"].Value != null)
                dtp_NgayKhaiGiang.Value = Convert.ToDateTime(row.Cells["NgayKhaiGiang"].Value);

            if (row.Cells["NgayKetThuc"].Value != DBNull.Value && row.Cells["NgayKetThuc"].Value != null)
            {
                dtp_NgayKetThuc.Checked = true;
                dtp_NgayKetThuc.Value = Convert.ToDateTime(row.Cells["NgayKetThuc"].Value);
            }
            else
            {
                dtp_NgayKetThuc.Checked = false;
            }

            cbo_TrangThai.Text = row.Cells["TrangThai"].Value?.ToString() ?? "Đang tuyển sinh";

            btn_Them.Enabled = false;
            btn_Sua.Enabled = true;
            btn_Xoa.Enabled = true;
        }

        private void BoLoc_Changed(object? sender, EventArgs e)
        {
            ApDungBoLoc();
        }

        private void ApDungBoLoc()
        {
            if (_dtLopHoc == null) return;

            var dieuKien = new List<string>();

            if (cbo_LocTrangThai.SelectedIndex > 0 && _dtLopHoc.Columns.Contains("TrangThai"))
            {
                string tt = (cbo_LocTrangThai.SelectedItem?.ToString() ?? "").Replace("'", "''");
                dieuKien.Add($"TrangThai = '{tt}'");
            }

            string kw = txt_TimKiem.Text.Trim().Replace("'", "''");
            if (!string.IsNullOrEmpty(kw))
            {
                dieuKien.Add($"(MaLop LIKE '%{kw}%' OR TenLop LIKE '%{kw}%' OR MonHoc LIKE '%{kw}%' OR GiaoVien LIKE '%{kw}%' OR PhongHoc LIKE '%{kw}%')");
            }

            _dtLopHoc.DefaultView.RowFilter = string.Join(" AND ", dieuKien);
            lbl_TongSo.Text = $"Tổng: {_dtLopHoc.DefaultView.Count} lớp học";
        }
    }
}
