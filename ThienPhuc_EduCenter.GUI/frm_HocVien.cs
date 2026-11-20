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
    public partial class frm_HocVien : Form
    {
        private readonly HocVienBLL _hvBLL = new HocVienBLL();
        private DataTable? _dtHocVien;

        public frm_HocVien()
        {
            InitializeComponent();
        }

        private void frm_HocVien_Load(object? sender, EventArgs e)
        {
            cbo_GioiTinh.SelectedIndex = 0;
            cbo_TrangThai.SelectedIndex = 0;
            cbo_LocTrangThai.SelectedIndex = 0;

            TaiDanhSachHocVien();
            LamMoiForm();
        }

        private void TaiDanhSachHocVien()
        {
            _dtHocVien = _hvBLL.LayDanhSach();
            dgv_HocVien.DataSource = _dtHocVien;
            DinhDangCotGrid();
            ApDungBoLoc();
        }

        private void DinhDangCotGrid()
        {
            var headers = new Dictionary<string, string>
            {
                { "MaHocVien", "Mã HV" },
                { "HoTen", "Họ và Tên" },
                { "NgaySinh", "Ngày Sinh" },
                { "GioiTinh", "Giới Tính" },
                { "SoDienThoai", "Số ĐT" },
                { "DiaChi", "Địa Chỉ" },
                { "TruongHoc", "Trường Học" },
                { "LopTaiTruong", "Lớp" },
                { "HoTenPhuHuynh", "Phụ Huynh" },
                { "SoDienThoaiPhuHuynh", "SĐT Phụ Huynh" },
                { "NgayNhapHoc", "Ngày Nhập Học" },
                { "TrangThai", "Trạng Thái" }
            };

            foreach (var item in headers)
            {
                if (dgv_HocVien.Columns.Contains(item.Key))
                    dgv_HocVien.Columns[item.Key]!.HeaderText = item.Value;
            }
            if (dgv_HocVien.Columns.Contains("NgaySinh")) dgv_HocVien.Columns["NgaySinh"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            if (dgv_HocVien.Columns.Contains("NgayNhapHoc")) dgv_HocVien.Columns["NgayNhapHoc"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private HocVien LayDuLieuTuForm()
        {
            return new HocVien
            {
                MaHocVien = txt_MaHV.Text.Trim(),
                HoTen = txt_HoTen.Text.Trim(),
                NgaySinh = dtp_NgaySinh.Value.Date,
                GioiTinh = cbo_GioiTinh.SelectedItem?.ToString() ?? "Nam",
                SoDienThoai = txt_SDT.Text.Trim(),
                DiaChi = txt_DiaChi.Text.Trim(),
                TruongHoc = txt_TruongHoc.Text.Trim(),
                LopTaiTruong = txt_LopTaiTruong.Text.Trim(),
                HoTenPhuHuynh = txt_TenPH.Text.Trim(),
                SoDienThoaiPhuHuynh = txt_SDTPH.Text.Trim(),
                NgayNhapHoc = dtp_NgayNhapHoc.Value.Date,
                TrangThai = cbo_TrangThai.SelectedItem?.ToString() ?? "Đang học"
            };
        }

        private void LamMoiForm()
        {
            txt_MaHV.Enabled = true;
            txt_MaHV.Text = TaoMaHocVienGoiY();
            txt_HoTen.Clear();
            dtp_NgaySinh.Value = new DateTime(2010, 1, 1);
            cbo_GioiTinh.SelectedIndex = 0;
            txt_SDT.Clear();
            cbo_TrangThai.SelectedIndex = 0;
            txt_TruongHoc.Clear();
            txt_LopTaiTruong.Clear();
            dtp_NgayNhapHoc.Value = DateTime.Today;
            txt_TenPH.Clear();
            txt_SDTPH.Clear();
            txt_DiaChi.Clear();

            btn_Them.Enabled = true;
            btn_Sua.Enabled = false;
            btn_Xoa.Enabled = false;
            txt_HoTen.Focus();
        }

        private string TaoMaHocVienGoiY()
        {
            int maxSo = 0;
            if (_dtHocVien != null && _dtHocVien.Columns.Contains("MaHocVien"))
            {
                foreach (DataRow r in _dtHocVien.Rows)
                {
                    string ma = r["MaHocVien"]?.ToString() ?? "";
                    if (ma.StartsWith("HV", StringComparison.OrdinalIgnoreCase) &&
                        int.TryParse(ma.Substring(2), out int so))
                    {
                        if (so > maxSo) maxSo = so;
                    }
                }
            }
            return "HV" + (maxSo + 1).ToString("D3");
        }

        private void btn_Them_Click(object? sender, EventArgs e)
        {
            HocVien hv = LayDuLieuTuForm();
            string ketQua = _hvBLL.KiemTraVaoThemHocVien(hv);

            if (ketQua.Contains("thành công", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(ketQua, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachHocVien();
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(ketQua, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_Sua_Click(object? sender, EventArgs e)
        {
            HocVien hv = LayDuLieuTuForm();
            string ketQua = _hvBLL.KiemTraVaSuaHocVien(hv);

            if (ketQua.Contains("thành công", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(ketQua, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachHocVien();
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(ketQua, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_Xoa_Click(object? sender, EventArgs e)
        {
            string maHV = txt_MaHV.Text.Trim();
            if (string.IsNullOrEmpty(maHV)) return;

            DialogResult rs = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa học viên '{txt_HoTen.Text}' ({maHV})?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (rs != DialogResult.Yes) return;

            string ketQua = _hvBLL.XoaHocVien(maHV);
            if (ketQua.Contains("thành công", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(ketQua, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachHocVien();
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
            TaiDanhSachHocVien();
            LamMoiForm();
        }

        private void dgv_HocVien_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgv_HocVien.Rows[e.RowIndex];
            txt_MaHV.Text = row.Cells["MaHocVien"].Value?.ToString() ?? "";
            txt_MaHV.Enabled = false; // Khóa mã khóa chính khi đang sửa/xóa

            txt_HoTen.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
            if (row.Cells["NgaySinh"].Value != DBNull.Value && row.Cells["NgaySinh"].Value != null)
                dtp_NgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);

            cbo_GioiTinh.SelectedItem = row.Cells["GioiTinh"].Value?.ToString() ?? "Nam";
            txt_SDT.Text = row.Cells["SoDienThoai"].Value?.ToString() ?? "";
            cbo_TrangThai.SelectedItem = row.Cells["TrangThai"].Value?.ToString() ?? "Đang học";
            txt_TruongHoc.Text = row.Cells["TruongHoc"].Value?.ToString() ?? "";
            txt_LopTaiTruong.Text = row.Cells["LopTaiTruong"].Value?.ToString() ?? "";

            if (row.Cells["NgayNhapHoc"].Value != DBNull.Value && row.Cells["NgayNhapHoc"].Value != null)
                dtp_NgayNhapHoc.Value = Convert.ToDateTime(row.Cells["NgayNhapHoc"].Value);

            txt_TenPH.Text = row.Cells["HoTenPhuHuynh"].Value?.ToString() ?? "";
            txt_SDTPH.Text = row.Cells["SoDienThoaiPhuHuynh"].Value?.ToString() ?? "";
            txt_DiaChi.Text = row.Cells["DiaChi"].Value?.ToString() ?? "";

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
            if (_dtHocVien == null) return;

            var dieuKien = new List<string>();

            if (cbo_LocTrangThai.SelectedIndex > 0 && _dtHocVien.Columns.Contains("TrangThai"))
            {
                string tt = (cbo_LocTrangThai.SelectedItem?.ToString() ?? "").Replace("'", "''");
                dieuKien.Add($"TrangThai = '{tt}'");
            }

            string kw = txt_TimKiem.Text.Trim().Replace("'", "''");
            if (!string.IsNullOrEmpty(kw))
            {
                dieuKien.Add($"(MaHocVien LIKE '%{kw}%' OR HoTen LIKE '%{kw}%' OR SoDienThoai LIKE '%{kw}%' OR TruongHoc LIKE '%{kw}%' OR HoTenPhuHuynh LIKE '%{kw}%')");
            }

            _dtHocVien.DefaultView.RowFilter = string.Join(" AND ", dieuKien);
            lbl_TongSo.Text = $"Tổng: {_dtHocVien.DefaultView.Count} học viên";
        }
    }
}
