namespace ThienPhuc_EduCenter.GUI
{
    partial class frm_TrangChu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnl_Sidebar = new Panel();
            btn_MenuHocPhi = new Button();
            btn_MenuTKB = new Button();
            btn_MenuGhiDanh = new Button();
            btn_MenuLopHoc = new Button();
            btn_MenuHocVien = new Button();
            btn_MenuTrangChu = new Button();
            pnl_Brand = new Panel();
            lbl_Brand = new Label();
            pnl_Header = new Panel();
            btn_DangXuat = new Button();
            btn_DoiMatKhau = new Button();
            lbl_XinChao = new Label();
            lbl_TieuDeTrang = new Label();
            pnl_MainContent = new Panel();
            pnl_TrangChuView = new Panel();
            tlp_LichTuan = new TableLayoutPanel();
            pnl_TuanToolbar = new Panel();
            btn_LamMoi = new Button();
            txt_TimLich = new TextBox();
            lbl_KhoangTuan = new Label();
            btn_TuanSau = new Button();
            btn_HomNay = new Button();
            btn_TuanTruoc = new Button();
            pnl_Footer = new Panel();
            lbl_ThongTinTT = new Label();
            pnl_Sidebar.SuspendLayout();
            pnl_Brand.SuspendLayout();
            pnl_Header.SuspendLayout();
            pnl_MainContent.SuspendLayout();
            pnl_TrangChuView.SuspendLayout();
            pnl_TuanToolbar.SuspendLayout();
            pnl_Footer.SuspendLayout();
            SuspendLayout();
            // 
            // pnl_Sidebar
            // 
            pnl_Sidebar.BackColor = Color.FromArgb(24, 52, 94);
            pnl_Sidebar.Controls.Add(btn_MenuHocPhi);
            pnl_Sidebar.Controls.Add(btn_MenuTKB);
            pnl_Sidebar.Controls.Add(btn_MenuGhiDanh);
            pnl_Sidebar.Controls.Add(btn_MenuLopHoc);
            pnl_Sidebar.Controls.Add(btn_MenuHocVien);
            pnl_Sidebar.Controls.Add(btn_MenuTrangChu);
            pnl_Sidebar.Controls.Add(pnl_Brand);
            pnl_Sidebar.Dock = DockStyle.Left;
            pnl_Sidebar.Location = new Point(0, 0);
            pnl_Sidebar.Name = "pnl_Sidebar";
            pnl_Sidebar.Size = new Size(225, 720);
            pnl_Sidebar.TabIndex = 3;
            // 
            // btn_MenuHocPhi
            // 
            btn_MenuHocPhi.BackColor = Color.FromArgb(24, 52, 94);
            btn_MenuHocPhi.Dock = DockStyle.Top;
            btn_MenuHocPhi.FlatAppearance.BorderSize = 0;
            btn_MenuHocPhi.FlatStyle = FlatStyle.Flat;
            btn_MenuHocPhi.Font = new Font("Segoe UI", 9.5F);
            btn_MenuHocPhi.ForeColor = Color.White;
            btn_MenuHocPhi.Location = new Point(0, 290);
            btn_MenuHocPhi.Name = "btn_MenuHocPhi";
            btn_MenuHocPhi.Padding = new Padding(16, 0, 0, 0);
            btn_MenuHocPhi.Size = new Size(225, 46);
            btn_MenuHocPhi.TabIndex = 0;
            btn_MenuHocPhi.Text = "Quản lý Học phí";
            btn_MenuHocPhi.TextAlign = ContentAlignment.MiddleLeft;
            btn_MenuHocPhi.UseVisualStyleBackColor = false;
            btn_MenuHocPhi.Click += btn_MenuPhanHe_Click;
            // 
            // btn_MenuTKB
            // 
            btn_MenuTKB.BackColor = Color.FromArgb(24, 52, 94);
            btn_MenuTKB.Dock = DockStyle.Top;
            btn_MenuTKB.FlatAppearance.BorderSize = 0;
            btn_MenuTKB.FlatStyle = FlatStyle.Flat;
            btn_MenuTKB.Font = new Font("Segoe UI", 9.5F);
            btn_MenuTKB.ForeColor = Color.White;
            btn_MenuTKB.Location = new Point(0, 244);
            btn_MenuTKB.Name = "btn_MenuTKB";
            btn_MenuTKB.Padding = new Padding(16, 0, 0, 0);
            btn_MenuTKB.Size = new Size(225, 46);
            btn_MenuTKB.TabIndex = 1;
            btn_MenuTKB.Text = "Quản lý Thời khóa biểu";
            btn_MenuTKB.TextAlign = ContentAlignment.MiddleLeft;
            btn_MenuTKB.UseVisualStyleBackColor = false;
            btn_MenuTKB.Click += btn_MenuPhanHe_Click;
            // 
            // btn_MenuGhiDanh
            // 
            btn_MenuGhiDanh.BackColor = Color.FromArgb(24, 52, 94);
            btn_MenuGhiDanh.Dock = DockStyle.Top;
            btn_MenuGhiDanh.FlatAppearance.BorderSize = 0;
            btn_MenuGhiDanh.FlatStyle = FlatStyle.Flat;
            btn_MenuGhiDanh.Font = new Font("Segoe UI", 9.5F);
            btn_MenuGhiDanh.ForeColor = Color.White;
            btn_MenuGhiDanh.Location = new Point(0, 198);
            btn_MenuGhiDanh.Name = "btn_MenuGhiDanh";
            btn_MenuGhiDanh.Padding = new Padding(16, 0, 0, 0);
            btn_MenuGhiDanh.Size = new Size(225, 46);
            btn_MenuGhiDanh.TabIndex = 2;
            btn_MenuGhiDanh.Text = "Quản lý Ghi danh";
            btn_MenuGhiDanh.TextAlign = ContentAlignment.MiddleLeft;
            btn_MenuGhiDanh.UseVisualStyleBackColor = false;
            btn_MenuGhiDanh.Click += btn_MenuPhanHe_Click;
            // 
            // btn_MenuLopHoc
            // 
            btn_MenuLopHoc.BackColor = Color.FromArgb(24, 52, 94);
            btn_MenuLopHoc.Dock = DockStyle.Top;
            btn_MenuLopHoc.FlatAppearance.BorderSize = 0;
            btn_MenuLopHoc.FlatStyle = FlatStyle.Flat;
            btn_MenuLopHoc.Font = new Font("Segoe UI", 9.5F);
            btn_MenuLopHoc.ForeColor = Color.White;
            btn_MenuLopHoc.Location = new Point(0, 152);
            btn_MenuLopHoc.Name = "btn_MenuLopHoc";
            btn_MenuLopHoc.Padding = new Padding(16, 0, 0, 0);
            btn_MenuLopHoc.Size = new Size(225, 46);
            btn_MenuLopHoc.TabIndex = 3;
            btn_MenuLopHoc.Text = "Quản lý Lớp học";
            btn_MenuLopHoc.TextAlign = ContentAlignment.MiddleLeft;
            btn_MenuLopHoc.UseVisualStyleBackColor = false;
            btn_MenuLopHoc.Click += btn_MenuPhanHe_Click;
            // 
            // btn_MenuHocVien
            // 
            btn_MenuHocVien.BackColor = Color.FromArgb(24, 52, 94);
            btn_MenuHocVien.Dock = DockStyle.Top;
            btn_MenuHocVien.FlatAppearance.BorderSize = 0;
            btn_MenuHocVien.FlatStyle = FlatStyle.Flat;
            btn_MenuHocVien.Font = new Font("Segoe UI", 9.5F);
            btn_MenuHocVien.ForeColor = Color.White;
            btn_MenuHocVien.Location = new Point(0, 106);
            btn_MenuHocVien.Name = "btn_MenuHocVien";
            btn_MenuHocVien.Padding = new Padding(16, 0, 0, 0);
            btn_MenuHocVien.Size = new Size(225, 46);
            btn_MenuHocVien.TabIndex = 4;
            btn_MenuHocVien.Text = "Quản lý Học viên";
            btn_MenuHocVien.TextAlign = ContentAlignment.MiddleLeft;
            btn_MenuHocVien.UseVisualStyleBackColor = false;
            btn_MenuHocVien.Click += btn_MenuPhanHe_Click;
            // 
            // btn_MenuTrangChu
            // 
            btn_MenuTrangChu.BackColor = Color.FromArgb(0, 120, 215);
            btn_MenuTrangChu.Dock = DockStyle.Top;
            btn_MenuTrangChu.FlatAppearance.BorderSize = 0;
            btn_MenuTrangChu.FlatStyle = FlatStyle.Flat;
            btn_MenuTrangChu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn_MenuTrangChu.ForeColor = Color.White;
            btn_MenuTrangChu.Location = new Point(0, 60);
            btn_MenuTrangChu.Name = "btn_MenuTrangChu";
            btn_MenuTrangChu.Padding = new Padding(16, 0, 0, 0);
            btn_MenuTrangChu.Size = new Size(225, 46);
            btn_MenuTrangChu.TabIndex = 5;
            btn_MenuTrangChu.Text = "Trang chủ (Lịch tuần)";
            btn_MenuTrangChu.TextAlign = ContentAlignment.MiddleLeft;
            btn_MenuTrangChu.UseVisualStyleBackColor = false;
            btn_MenuTrangChu.Click += btn_MenuTrangChu_Click;
            // 
            // pnl_Brand
            // 
            pnl_Brand.BackColor = Color.FromArgb(16, 37, 68);
            pnl_Brand.Controls.Add(lbl_Brand);
            pnl_Brand.Dock = DockStyle.Top;
            pnl_Brand.Location = new Point(0, 0);
            pnl_Brand.Name = "pnl_Brand";
            pnl_Brand.Size = new Size(225, 60);
            pnl_Brand.TabIndex = 6;
            // 
            // lbl_Brand
            // 
            lbl_Brand.Dock = DockStyle.Fill;
            lbl_Brand.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lbl_Brand.ForeColor = Color.White;
            lbl_Brand.Location = new Point(0, 0);
            lbl_Brand.Name = "lbl_Brand";
            lbl_Brand.Size = new Size(225, 60);
            lbl_Brand.TabIndex = 0;
            lbl_Brand.Text = "THIỆN PHÚC EDU";
            lbl_Brand.TextAlign = ContentAlignment.MiddleCenter;
            lbl_Brand.Click += lbl_Brand_Click;
            // 
            // pnl_Header
            // 
            pnl_Header.BackColor = Color.White;
            pnl_Header.Controls.Add(btn_DangXuat);
            pnl_Header.Controls.Add(btn_DoiMatKhau);
            pnl_Header.Controls.Add(lbl_XinChao);
            pnl_Header.Controls.Add(lbl_TieuDeTrang);
            pnl_Header.Dock = DockStyle.Top;
            pnl_Header.Location = new Point(225, 0);
            pnl_Header.Name = "pnl_Header";
            pnl_Header.Padding = new Padding(15, 12, 15, 12);
            pnl_Header.Size = new Size(1055, 60);
            pnl_Header.TabIndex = 2;
            // 
            // btn_DangXuat
            // 
            btn_DangXuat.BackColor = Color.FromArgb(220, 53, 69);
            btn_DangXuat.Dock = DockStyle.Right;
            btn_DangXuat.FlatAppearance.BorderSize = 0;
            btn_DangXuat.FlatStyle = FlatStyle.Flat;
            btn_DangXuat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn_DangXuat.ForeColor = Color.White;
            btn_DangXuat.Location = new Point(600, 12);
            btn_DangXuat.Name = "btn_DangXuat";
            btn_DangXuat.Size = new Size(95, 36);
            btn_DangXuat.TabIndex = 0;
            btn_DangXuat.Text = "Đăng xuất";
            btn_DangXuat.UseVisualStyleBackColor = false;
            btn_DangXuat.Click += btn_DangXuat_Click;
            // 
            // btn_DoiMatKhau
            // 
            btn_DoiMatKhau.BackColor = Color.FromArgb(240, 244, 248);
            btn_DoiMatKhau.Dock = DockStyle.Right;
            btn_DoiMatKhau.FlatAppearance.BorderColor = Color.Silver;
            btn_DoiMatKhau.FlatStyle = FlatStyle.Flat;
            btn_DoiMatKhau.Font = new Font("Segoe UI", 9F);
            btn_DoiMatKhau.Location = new Point(695, 12);
            btn_DoiMatKhau.Name = "btn_DoiMatKhau";
            btn_DoiMatKhau.Size = new Size(105, 36);
            btn_DoiMatKhau.TabIndex = 1;
            btn_DoiMatKhau.Text = "Đổi mật khẩu";
            btn_DoiMatKhau.UseVisualStyleBackColor = false;
            btn_DoiMatKhau.Click += btn_DoiMatKhau_Click;
            // 
            // lbl_XinChao
            // 
            lbl_XinChao.Dock = DockStyle.Right;
            lbl_XinChao.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lbl_XinChao.ForeColor = Color.DimGray;
            lbl_XinChao.Location = new Point(800, 12);
            lbl_XinChao.Name = "lbl_XinChao";
            lbl_XinChao.Padding = new Padding(0, 0, 12, 0);
            lbl_XinChao.Size = new Size(240, 36);
            lbl_XinChao.TabIndex = 2;
            lbl_XinChao.Text = "Xin chào, Quản trị viên";
            lbl_XinChao.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lbl_TieuDeTrang
            // 
            lbl_TieuDeTrang.Dock = DockStyle.Left;
            lbl_TieuDeTrang.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lbl_TieuDeTrang.ForeColor = Color.FromArgb(24, 52, 94);
            lbl_TieuDeTrang.Location = new Point(15, 12);
            lbl_TieuDeTrang.Name = "lbl_TieuDeTrang";
            lbl_TieuDeTrang.Size = new Size(420, 36);
            lbl_TieuDeTrang.TabIndex = 3;
            lbl_TieuDeTrang.Text = "LỊCH GIẢNG DẠY & HỌC TẬP TRONG TUẦN";
            lbl_TieuDeTrang.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnl_MainContent
            // 
            pnl_MainContent.BackColor = Color.WhiteSmoke;
            pnl_MainContent.Controls.Add(pnl_TrangChuView);
            pnl_MainContent.Dock = DockStyle.Fill;
            pnl_MainContent.Location = new Point(225, 60);
            pnl_MainContent.Name = "pnl_MainContent";
            pnl_MainContent.Size = new Size(1055, 624);
            pnl_MainContent.TabIndex = 0;
            // 
            // pnl_TrangChuView
            // 
            pnl_TrangChuView.BackColor = Color.White;
            pnl_TrangChuView.Controls.Add(tlp_LichTuan);
            pnl_TrangChuView.Controls.Add(pnl_TuanToolbar);
            pnl_TrangChuView.Dock = DockStyle.Fill;
            pnl_TrangChuView.Location = new Point(0, 0);
            pnl_TrangChuView.Name = "pnl_TrangChuView";
            pnl_TrangChuView.Padding = new Padding(12, 8, 12, 10);
            pnl_TrangChuView.Size = new Size(1055, 624);
            pnl_TrangChuView.TabIndex = 0;
            // 
            // tlp_LichTuan
            // 
            tlp_LichTuan.BackColor = Color.FromArgb(220, 226, 234);
            tlp_LichTuan.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tlp_LichTuan.ColumnCount = 8;
            tlp_LichTuan.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 82F));
            tlp_LichTuan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857F));
            tlp_LichTuan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857F));
            tlp_LichTuan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857F));
            tlp_LichTuan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857F));
            tlp_LichTuan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857F));
            tlp_LichTuan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857F));
            tlp_LichTuan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.2857F));
            tlp_LichTuan.Dock = DockStyle.Fill;
            tlp_LichTuan.Location = new Point(12, 54);
            tlp_LichTuan.Name = "tlp_LichTuan";
            tlp_LichTuan.RowCount = 4;
            tlp_LichTuan.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlp_LichTuan.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333F));
            tlp_LichTuan.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333F));
            tlp_LichTuan.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333F));
            tlp_LichTuan.Size = new Size(1031, 560);
            tlp_LichTuan.TabIndex = 0;
            // 
            // pnl_TuanToolbar
            // 
            pnl_TuanToolbar.BackColor = Color.White;
            pnl_TuanToolbar.Controls.Add(btn_LamMoi);
            pnl_TuanToolbar.Controls.Add(txt_TimLich);
            pnl_TuanToolbar.Controls.Add(lbl_KhoangTuan);
            pnl_TuanToolbar.Controls.Add(btn_TuanSau);
            pnl_TuanToolbar.Controls.Add(btn_HomNay);
            pnl_TuanToolbar.Controls.Add(btn_TuanTruoc);
            pnl_TuanToolbar.Dock = DockStyle.Top;
            pnl_TuanToolbar.Location = new Point(12, 8);
            pnl_TuanToolbar.Name = "pnl_TuanToolbar";
            pnl_TuanToolbar.Size = new Size(1031, 46);
            pnl_TuanToolbar.TabIndex = 1;
            // 
            // btn_LamMoi
            // 
            btn_LamMoi.BackColor = Color.FromArgb(16, 137, 62);
            btn_LamMoi.FlatAppearance.BorderSize = 0;
            btn_LamMoi.FlatStyle = FlatStyle.Flat;
            btn_LamMoi.Font = new Font("Segoe UI", 9F);
            btn_LamMoi.ForeColor = Color.White;
            btn_LamMoi.Location = new Point(768, 8);
            btn_LamMoi.Name = "btn_LamMoi";
            btn_LamMoi.Size = new Size(85, 29);
            btn_LamMoi.TabIndex = 0;
            btn_LamMoi.Text = "Làm mới";
            btn_LamMoi.UseVisualStyleBackColor = false;
            btn_LamMoi.Click += btn_LamMoi_Click;
            // 
            // txt_TimLich
            // 
            txt_TimLich.Font = new Font("Segoe UI", 9.5F);
            txt_TimLich.Location = new Point(530, 9);
            txt_TimLich.Name = "txt_TimLich";
            txt_TimLich.PlaceholderText = "Lọc nhanh lớp, giáo viên, phòng...";
            txt_TimLich.Size = new Size(230, 37);
            txt_TimLich.TabIndex = 1;
            txt_TimLich.TextChanged += txt_TimLich_TextChanged;
            // 
            // lbl_KhoangTuan
            // 
            lbl_KhoangTuan.AutoSize = true;
            lbl_KhoangTuan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbl_KhoangTuan.ForeColor = Color.FromArgb(24, 52, 94);
            lbl_KhoangTuan.Location = new Point(292, 13);
            lbl_KhoangTuan.Name = "lbl_KhoangTuan";
            lbl_KhoangTuan.Size = new Size(375, 32);
            lbl_KhoangTuan.TabIndex = 2;
            lbl_KhoangTuan.Text = "Tuần: 16/11/2026 - 22/11/2026";
            // 
            // btn_TuanSau
            // 
            btn_TuanSau.FlatStyle = FlatStyle.Flat;
            btn_TuanSau.Font = new Font("Segoe UI", 9F);
            btn_TuanSau.Location = new Point(187, 8);
            btn_TuanSau.Name = "btn_TuanSau";
            btn_TuanSau.Size = new Size(90, 29);
            btn_TuanSau.TabIndex = 3;
            btn_TuanSau.Text = "Tuần sau >";
            btn_TuanSau.Click += btn_TuanSau_Click;
            // 
            // btn_HomNay
            // 
            btn_HomNay.BackColor = Color.FromArgb(0, 120, 215);
            btn_HomNay.FlatAppearance.BorderSize = 0;
            btn_HomNay.FlatStyle = FlatStyle.Flat;
            btn_HomNay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn_HomNay.ForeColor = Color.White;
            btn_HomNay.Location = new Point(101, 8);
            btn_HomNay.Name = "btn_HomNay";
            btn_HomNay.Size = new Size(80, 29);
            btn_HomNay.TabIndex = 4;
            btn_HomNay.Text = "Hôm nay";
            btn_HomNay.UseVisualStyleBackColor = false;
            btn_HomNay.Click += btn_HomNay_Click;
            // 
            // btn_TuanTruoc
            // 
            btn_TuanTruoc.FlatStyle = FlatStyle.Flat;
            btn_TuanTruoc.Font = new Font("Segoe UI", 9F);
            btn_TuanTruoc.Location = new Point(0, 8);
            btn_TuanTruoc.Name = "btn_TuanTruoc";
            btn_TuanTruoc.Size = new Size(95, 29);
            btn_TuanTruoc.TabIndex = 5;
            btn_TuanTruoc.Text = "< Tuần trước";
            btn_TuanTruoc.Click += btn_TuanTruoc_Click;
            // 
            // pnl_Footer
            // 
            pnl_Footer.BackColor = Color.FromArgb(240, 244, 248);
            pnl_Footer.Controls.Add(lbl_ThongTinTT);
            pnl_Footer.Dock = DockStyle.Bottom;
            pnl_Footer.Location = new Point(225, 684);
            pnl_Footer.Name = "pnl_Footer";
            pnl_Footer.Padding = new Padding(14, 0, 14, 0);
            pnl_Footer.Size = new Size(1055, 36);
            pnl_Footer.TabIndex = 1;
            // 
            // lbl_ThongTinTT
            // 
            lbl_ThongTinTT.Dock = DockStyle.Fill;
            lbl_ThongTinTT.Font = new Font("Segoe UI", 8.5F);
            lbl_ThongTinTT.ForeColor = Color.FromArgb(70, 70, 70);
            lbl_ThongTinTT.Location = new Point(14, 0);
            lbl_ThongTinTT.Name = "lbl_ThongTinTT";
            lbl_ThongTinTT.Size = new Size(1027, 36);
            lbl_ThongTinTT.TabIndex = 0;
            lbl_ThongTinTT.Text = "TRUNG TÂM DẠY THÊM THIỆN PHÚC  |  Địa chỉ: Ninh Kiều, TP. Cần Thơ  |  Hotline: 0909.xxx.xxx  |  Bấm trực tiếp vào thẻ lớp trên lịch để xem chi tiết & danh sách học viên.";
            lbl_ThongTinTT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // frm_TrangChu
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 720);
            Controls.Add(pnl_MainContent);
            Controls.Add(pnl_Footer);
            Controls.Add(pnl_Header);
            Controls.Add(pnl_Sidebar);
            Name = "frm_TrangChu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống Quản lý Trung tâm Thiện Phúc";
            WindowState = FormWindowState.Maximized;
            Load += frm_TrangChu_Load;
            pnl_Sidebar.ResumeLayout(false);
            pnl_Brand.ResumeLayout(false);
            pnl_Header.ResumeLayout(false);
            pnl_MainContent.ResumeLayout(false);
            pnl_TrangChuView.ResumeLayout(false);
            pnl_TuanToolbar.ResumeLayout(false);
            pnl_TuanToolbar.PerformLayout();
            pnl_Footer.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.Panel pnl_Sidebar;
        private System.Windows.Forms.Panel pnl_Brand;
        private System.Windows.Forms.Label lbl_Brand;
        private System.Windows.Forms.Button btn_MenuTrangChu;
        private System.Windows.Forms.Button btn_MenuHocVien;
        private System.Windows.Forms.Button btn_MenuLopHoc;
        private System.Windows.Forms.Button btn_MenuGhiDanh;
        private System.Windows.Forms.Button btn_MenuTKB;
        private System.Windows.Forms.Button btn_MenuHocPhi;

        private System.Windows.Forms.Panel pnl_Header;
        private System.Windows.Forms.Label lbl_TieuDeTrang;
        private System.Windows.Forms.Label lbl_XinChao;
        private System.Windows.Forms.Button btn_DoiMatKhau;
        private System.Windows.Forms.Button btn_DangXuat;

        private System.Windows.Forms.Panel pnl_MainContent;
        private System.Windows.Forms.Panel pnl_TrangChuView;
        private System.Windows.Forms.Panel pnl_TuanToolbar;
        private System.Windows.Forms.Button btn_TuanTruoc;
        private System.Windows.Forms.Button btn_HomNay;
        private System.Windows.Forms.Button btn_TuanSau;
        private System.Windows.Forms.Label lbl_KhoangTuan;
        private System.Windows.Forms.TextBox txt_TimLich;
        private System.Windows.Forms.Button btn_LamMoi;
        private System.Windows.Forms.TableLayoutPanel tlp_LichTuan;

        private System.Windows.Forms.Panel pnl_Footer;
        private System.Windows.Forms.Label lbl_ThongTinTT;
    }
}