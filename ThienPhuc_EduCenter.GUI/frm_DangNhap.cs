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
    public partial class frm_DangNhap : Form
    {
        private readonly TaiKhoanBLL _tkBLL = new TaiKhoanBLL();

        public frm_DangNhap()
        {
            InitializeComponent();
        }

        private void frm_DangNhap_Load(object sender, EventArgs e)
        {
            txt_MatKhau.UseSystemPasswordChar = true;
        }

        private void frm_DangNhap_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.ApplicationExitCall) return;

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát không!", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
            if (result == DialogResult.Cancel)
            {
                e.Cancel = true;
            }
        }
        private void btn_Thoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_DangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txt_TenDangNhap.Text.Trim();
            string matKhau = txt_MatKhau.Text.Trim();

            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_TenDangNhap.Focus();
                return;
            }

            TaiKhoan tk = _tkBLL.DangNhap(tenDangNhap, matKhau, out string thongBao);
            if (tk == null)
            {
                MessageBox.Show(thongBao, "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txt_MatKhau.Clear();
                txt_MatKhau.Focus();
                return;
            }

            this.Hide();
            using (frm_TrangChu  frm = new frm_TrangChu())
            {
                frm.ShowDialog();
            }

            if (TaiKhoanBLL.TaiKhoanHienTai == null)
            {
                txt_MatKhau.Clear();
                this.Show();
                txt_TenDangNhap.Focus();
            }
            else
            {
                Application.Exit();
            }
        }

        private void lnk_QuenMatKhau_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (Form frmQuenMK = new Form())
            {
                frmQuenMK.Text = "Khôi phục mật khẩu";
                frmQuenMK.Size = new Size(380, 270);
                frmQuenMK.StartPosition = FormStartPosition.CenterParent;
                frmQuenMK.FormBorderStyle = FormBorderStyle.FixedDialog;
                frmQuenMK.MaximizeBox = false;
                frmQuenMK.MinimizeBox = false;

                Label lblUser = new Label() { Text = "Tên đăng nhập:", Left = 20, Top = 22, Width = 120 };
                TextBox txtUser = new TextBox() { Left = 145, Top = 19, Width = 195, Text = txt_TenDangNhap.Text.Trim() };

                Label lblKey = new Label() { Text = "Mã khôi phục:", Left = 20, Top = 60, Width = 120 };
                TextBox txtKey = new TextBox() { Left = 145, Top = 57, Width = 195, UseSystemPasswordChar = true };

                Label lblNew = new Label() { Text = "Mật khẩu mới:", Left = 20, Top = 98, Width = 120 };
                TextBox txtNew = new TextBox() { Left = 145, Top = 95, Width = 195, UseSystemPasswordChar = true };

                Label lblConfirm = new Label() { Text = "Xác nhận MK:", Left = 20, Top = 136, Width = 120 };
                TextBox txtConfirm = new TextBox() { Left = 145, Top = 133, Width = 195, UseSystemPasswordChar = true };

                Button btnXacNhan = new Button() { Text = "Đặt lại mật khẩu", Left = 115, Top = 180, Width = 115, Height = 30 };
                Button btnHuy = new Button() { Text = "Hủy", Left = 240, Top = 180, Width = 100, Height = 30 };

                btnHuy.Click += (s, ev) => frmQuenMK.Close();
                btnXacNhan.Click += (s, ev) =>
                {
                    string ketQua = _tkBLL.QuenMatKhau(
                        txtUser.Text.Trim(),
                        txtKey.Text.Trim(),
                        txtNew.Text.Trim(),
                        txtConfirm.Text.Trim()
                    );

                    if (ketQua.IndexOf("thành công", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        MessageBox.Show(ketQua, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txt_TenDangNhap.Text = txtUser.Text.Trim();
                        txt_MatKhau.Clear();
                        frmQuenMK.Close();
                    }
                    else
                    {
                        MessageBox.Show(ketQua, "Lỗi khôi phục", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                };

                frmQuenMK.Controls.AddRange(new Control[] { lblUser, txtUser, lblKey, txtKey, lblNew, txtNew, lblConfirm, txtConfirm, btnXacNhan, btnHuy });
                frmQuenMK.AcceptButton = btnXacNhan;
                frmQuenMK.CancelButton = btnHuy;
                frmQuenMK.ShowDialog(this);
            }
        }
    }
}
