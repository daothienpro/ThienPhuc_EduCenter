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
    public partial class frm_ThoiKhoaBieu : Form
    {
        private readonly ThoiKhoaBieuBLL _tkbBLL = new ThoiKhoaBieuBLL();
        private readonly LopHocBLL _lopBLL = new LopHocBLL();

        private DataTable? _dtTKB;
        private DataTable? _dtLop;

        public frm_ThoiKhoaBieu()
        {
            InitializeComponent();
        }

        private void frm_ThoiKhoaBieu_Load(object? sender, EventArgs e)
        {
            cbo_Thu.SelectedIndex = 0;
            cbo_TrangThai.SelectedIndex = 0;
            cbo_ChonNhanhCa.SelectedIndex = 0;
            cbo_LocThu.SelectedIndex = 0;

            NapDanhSachLop();
            TaiDanhSachTKB();
            LamMoiForm();
        }

        private void NapDanhSachLop()
        {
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
                cbo_MaLop.DropDownStyle = ComboBoxStyle.DropDownList;
                cbo_MaLop.DataSource = _dtLop;
                cbo_MaLop.DisplayMember = "HienThi";
                cbo_MaLop.ValueMember = "MaLop";
            }
            else
            {
                // Cho phép gõ tạm mã lớp nếu phân hệ Lớp học chưa nhập dữ liệu
                cbo_MaLop.DataSource = null;
                cbo_MaLop.DropDownStyle = ComboBoxStyle.DropDown;
            }
        }

        private void cbo_MaLop_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cbo_MaLop.SelectedItem is DataRowView drv && drv.DataView?.Table?.Columns.Contains("GiaoVien") == true)
            {
                string gv = drv["GiaoVien"]?.ToString() ?? "";
                if (!string.IsNullOrEmpty(gv))
                    txt_GiaoVien.Text = gv;
            }
        }

        private void cbo_ChonNhanhCa_SelectedIndexChanged(object? sender, EventArgs e)
        {
            DateTime homNay = DateTime.Today;
            switch (cbo_ChonNhanhCa.SelectedIndex)
            {
                case 1: // Sáng Ca 1
                    dtp_GioBatDau.Value = homNay.AddHours(7).AddMinutes(30);
                    dtp_GioKetThuc.Value = homNay.AddHours(9).AddMinutes(0);
                    break;
                case 2: // Sáng Ca 2
                    dtp_GioBatDau.Value = homNay.AddHours(9).AddMinutes(15);
                    dtp_GioKetThuc.Value = homNay.AddHours(10).AddMinutes(45);
                    break;
                case 3: // Chiều Ca 1
                    dtp_GioBatDau.Value = homNay.AddHours(13).AddMinutes(30);
                    dtp_GioKetThuc.Value = homNay.AddHours(15).AddMinutes(0);
                    break;
                case 4: // Chiều Ca 2
                    dtp_GioBatDau.Value = homNay.AddHours(15).AddMinutes(15);
                    dtp_GioKetThuc.Value = homNay.AddHours(16).AddMinutes(45);
                    break;
                case 5: // Tối Ca 1
                    dtp_GioBatDau.Value = homNay.AddHours(17).AddMinutes(45);
                    dtp_GioKetThuc.Value = homNay.AddHours(19).AddMinutes(15);
                    break;
                case 6: // Tối Ca 2
                    dtp_GioBatDau.Value = homNay.AddHours(19).AddMinutes(30);
                    dtp_GioKetThuc.Value = homNay.AddHours(21).AddMinutes(0);
                    break;
            }
        }

        private void TaiDanhSachTKB()
        {
            _dtTKB = _tkbBLL.LayDanhSach();
            dgv_TKB.DataSource = _dtTKB;
            DinhDangCotGrid();
            ApDungBoLoc();
        }

        private void DinhDangCotGrid()
        {
            var headers = new Dictionary<string, string>
            {
                { "MaTKB", "Mã TKB" },
                { "MaLop", "Mã Lớp" },
                { "TenLop", "Tên Lớp" },
                { "ThuTrongTuan", "Thứ" },
                { "GioBatDau", "Giờ Bắt Đầu" },
                { "GioKetThuc", "Giờ Kết Thúc" },
                { "PhongHoc", "Phòng Học" },
                { "GiaoVien", "Giáo Viên" },
                { "NgayBatDau", "Từ Ngày" },
                { "NgayKetThuc", "Đến Ngày" },
                { "TrangThai", "Trạng Thái" }
            };

            foreach (var item in headers)
            {
                if (dgv_TKB.Columns.Contains(item.Key))
                    dgv_TKB.Columns[item.Key]!.HeaderText = item.Value;
            }

            if (dgv_TKB.Columns.Contains("NgayBatDau"))
                dgv_TKB.Columns["NgayBatDau"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            if (dgv_TKB.Columns.Contains("NgayKetThuc"))
                dgv_TKB.Columns["NgayKetThuc"]!.DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private string TaoMaTKBGoiY()
        {
            int maxSo = 0;
            if (_dtTKB != null && _dtTKB.Columns.Contains("MaTKB"))
            {
                foreach (DataRow r in _dtTKB.Rows)
                {
                    string ma = r["MaTKB"]?.ToString() ?? "";
                    if (ma.StartsWith("TKB", StringComparison.OrdinalIgnoreCase) &&
                        int.TryParse(ma.Substring(3), out int so))
                    {
                        if (so > maxSo) maxSo = so;
                    }
                }
            }
            return "TKB" + (maxSo + 1).ToString("D3");
        }

        private void LamMoiForm()
        {
            txt_MaTKB.Enabled = true;
            txt_MaTKB.Text = TaoMaTKBGoiY();

            if (cbo_MaLop.Items.Count > 0)
                cbo_MaLop.SelectedIndex = 0;
            else
                cbo_MaLop.Text = "";

            cbo_Thu.SelectedIndex = 0;
            txt_PhongHoc.Clear();
            cbo_TrangThai.SelectedIndex = 0;
            cbo_ChonNhanhCa.SelectedIndex = 5; // Mặc định ca Tối 1 (17:45 - 19:15)

            dtp_NgayBatDau.Value = DateTime.Today;
            dtp_NgayKetThuc.Checked = true;
            dtp_NgayKetThuc.Value = DateTime.Today.AddMonths(3);

            btn_Them.Enabled = true;
            btn_Xoa.Enabled = false;
            txt_PhongHoc.Focus();
        }

        private ThoiKhoaBieu LayDuLieuTuForm()
        {
            string maLop = cbo_MaLop.SelectedValue?.ToString() ?? cbo_MaLop.Text.Trim();

            return new ThoiKhoaBieu
            {
                MaTKB = txt_MaTKB.Text.Trim(),
                MaLop = maLop,
                GiaoVien = txt_GiaoVien.Text.Trim(),
                PhongHoc = txt_PhongHoc.Text.Trim(),
                ThuTrongTuan = cbo_Thu.SelectedItem?.ToString() ?? "Thứ 2",
                GioBatDau = new TimeSpan(dtp_GioBatDau.Value.Hour, dtp_GioBatDau.Value.Minute, 0),
                GioKetThuc = new TimeSpan(dtp_GioKetThuc.Value.Hour, dtp_GioKetThuc.Value.Minute, 0),
                NgayBatDau = dtp_NgayBatDau.Value.Date,
                NgayKetThuc = dtp_NgayKetThuc.Checked ? dtp_NgayKetThuc.Value.Date : null,
                TrangThai = cbo_TrangThai.SelectedItem?.ToString() ?? "Đang áp dụng"
            };
        }

        private void btn_Them_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cbo_MaLop.Text))
            {
                MessageBox.Show("Vui lòng chọn hoặc nhập Mã lớp học!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txt_GiaoVien.Text) || string.IsNullOrWhiteSpace(txt_PhongHoc.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Giáo viên và Phòng học!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ThoiKhoaBieu tkb = LayDuLieuTuForm();
            string ketQua = _tkbBLL.TaoLichHoc(tkb);

            if (ketQua.Contains("thành công", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(ketQua, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachTKB();
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(ketQua, "Trùng lịch / Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_Xoa_Click(object? sender, EventArgs e)
        {
            string maTKB = txt_MaTKB.Text.Trim();
            if (string.IsNullOrEmpty(maTKB)) return;

            DialogResult rs = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa lịch học '{maTKB}' ({cbo_Thu.Text}) không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (rs != DialogResult.Yes) return;

            string ketQua = _tkbBLL.XoaTKB(maTKB);
            if (ketQua.Contains("thành công", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(ketQua, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachTKB();
                LamMoiForm();
            }
            else
            {
                MessageBox.Show(ketQua, "Lỗi xóa lịch", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_LamMoi_Click(object? sender, EventArgs e)
        {
            txt_TimKiem.Clear();
            cbo_LocThu.SelectedIndex = 0;
            NapDanhSachLop();
            TaiDanhSachTKB();
            LamMoiForm();
        }

        private void dgv_TKB_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgv_TKB.Rows[e.RowIndex];
            txt_MaTKB.Text = row.Cells["MaTKB"].Value?.ToString() ?? "";
            txt_MaTKB.Enabled = false;

            string maLop = row.Cells["MaLop"].Value?.ToString() ?? "";
            if (cbo_MaLop.DataSource != null)
                cbo_MaLop.SelectedValue = maLop;
            else
                cbo_MaLop.Text = maLop;

            cbo_Thu.SelectedItem = row.Cells["ThuTrongTuan"].Value?.ToString() ?? "Thứ 2";
            txt_GiaoVien.Text = row.Cells["GiaoVien"].Value?.ToString() ?? "";
            txt_PhongHoc.Text = row.Cells["PhongHoc"].Value?.ToString() ?? "";
            cbo_TrangThai.SelectedItem = row.Cells["TrangThai"].Value?.ToString() ?? "Đang áp dụng";

            cbo_ChonNhanhCa.SelectedIndex = 0;
            if (row.Cells["GioBatDau"].Value != DBNull.Value && row.Cells["GioBatDau"].Value is TimeSpan tsBD)
                dtp_GioBatDau.Value = DateTime.Today.Add(tsBD);
            if (row.Cells["GioKetThuc"].Value != DBNull.Value && row.Cells["GioKetThuc"].Value is TimeSpan tsKT)
                dtp_GioKetThuc.Value = DateTime.Today.Add(tsKT);

            if (row.Cells["NgayBatDau"].Value != DBNull.Value && row.Cells["NgayBatDau"].Value != null)
                dtp_NgayBatDau.Value = Convert.ToDateTime(row.Cells["NgayBatDau"].Value);

            if (row.Cells["NgayKetThuc"].Value != DBNull.Value && row.Cells["NgayKetThuc"].Value != null)
            {
                dtp_NgayKetThuc.Checked = true;
                dtp_NgayKetThuc.Value = Convert.ToDateTime(row.Cells["NgayKetThuc"].Value);
            }
            else
            {
                dtp_NgayKetThuc.Checked = false;
            }

            btn_Them.Enabled = false;
            btn_Xoa.Enabled = true;
        }

        private void BoLoc_Changed(object? sender, EventArgs e)
        {
            ApDungBoLoc();
        }

        private void ApDungBoLoc()
        {
            if (_dtTKB == null) return;

            var dieuKien = new List<string>();

            if (cbo_LocThu.SelectedIndex > 0 && _dtTKB.Columns.Contains("ThuTrongTuan"))
            {
                string thu = (cbo_LocThu.SelectedItem?.ToString() ?? "").Replace("'", "''");
                dieuKien.Add($"ThuTrongTuan = '{thu}'");
            }

            string kw = txt_TimKiem.Text.Trim().Replace("'", "''");
            if (!string.IsNullOrEmpty(kw))
            {
                var sub = new List<string>();
                if (_dtTKB.Columns.Contains("MaTKB")) sub.Add($"MaTKB LIKE '%{kw}%'");
                if (_dtTKB.Columns.Contains("MaLop")) sub.Add($"MaLop LIKE '%{kw}%'");
                if (_dtTKB.Columns.Contains("TenLop")) sub.Add($"TenLop LIKE '%{kw}%'");
                if (_dtTKB.Columns.Contains("GiaoVien")) sub.Add($"GiaoVien LIKE '%{kw}%'");
                if (_dtTKB.Columns.Contains("PhongHoc")) sub.Add($"PhongHoc LIKE '%{kw}%'");
                if (sub.Count > 0)
                    dieuKien.Add("(" + string.Join(" OR ", sub) + ")");
            }

            _dtTKB.DefaultView.RowFilter = string.Join(" AND ", dieuKien);
            lbl_TongSo.Text = $"Tổng: {_dtTKB.DefaultView.Count} ca học";
        }
    }
}
