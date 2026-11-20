namespace ThienPhuc_EduCenter.GUI
{
    partial class frm_GhiDanh
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnl_TopWrapper;
        private System.Windows.Forms.Panel pnl_FormCard;
        private System.Windows.Forms.TableLayoutPanel tlp_Fields;

        private System.Windows.Forms.Label lbl_MaDK;
        private System.Windows.Forms.TextBox txt_MaDK;
        private System.Windows.Forms.Label lbl_LopHoc;
        private System.Windows.Forms.ComboBox cbo_MaLop;
        private System.Windows.Forms.Label lbl_HocVien;
        private System.Windows.Forms.ComboBox cbo_MaHocVien;

        private System.Windows.Forms.Label lbl_NgayBatDau;
        private System.Windows.Forms.DateTimePicker dtp_NgayBatDau;
        private System.Windows.Forms.Label lbl_NgayKetThuc;
        private System.Windows.Forms.DateTimePicker dtp_NgayKetThuc;
        private System.Windows.Forms.Label lbl_TrangThai;
        private System.Windows.Forms.ComboBox cbo_TrangThai;

        private System.Windows.Forms.Label lbl_ThongTinLopTitle;
        private System.Windows.Forms.Label lbl_ThongTinLop;

        private System.Windows.Forms.FlowLayoutPanel flp_Buttons;
        private System.Windows.Forms.Button btn_GhiDanh;
        private System.Windows.Forms.Button btn_HuyGhiDanh;
        private System.Windows.Forms.Button btn_LamMoi;

        private System.Windows.Forms.Panel pnl_GridWrapper;
        private System.Windows.Forms.Panel pnl_GridCard;
        private System.Windows.Forms.FlowLayoutPanel flp_SearchBar;
        private System.Windows.Forms.Label lbl_DanhSachTitle;
        private System.Windows.Forms.TextBox txt_TimKiem;
        private System.Windows.Forms.Label lbl_TongSo;
        private System.Windows.Forms.DataGridView dgv_GhiDanh;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnl_TopWrapper = new Panel();
            pnl_FormCard = new Panel();
            tlp_Fields = new TableLayoutPanel();
            lbl_MaDK = new Label();
            txt_MaDK = new TextBox();
            lbl_LopHoc = new Label();
            cbo_MaLop = new ComboBox();
            lbl_HocVien = new Label();
            cbo_MaHocVien = new ComboBox();
            lbl_NgayBatDau = new Label();
            dtp_NgayBatDau = new DateTimePicker();
            lbl_NgayKetThuc = new Label();
            dtp_NgayKetThuc = new DateTimePicker();
            lbl_TrangThai = new Label();
            cbo_TrangThai = new ComboBox();
            lbl_ThongTinLopTitle = new Label();
            lbl_ThongTinLop = new Label();
            flp_Buttons = new FlowLayoutPanel();
            btn_GhiDanh = new Button();
            btn_HuyGhiDanh = new Button();
            btn_LamMoi = new Button();
            pnl_GridWrapper = new Panel();
            pnl_GridCard = new Panel();
            dgv_GhiDanh = new DataGridView();
            flp_SearchBar = new FlowLayoutPanel();
            lbl_DanhSachTitle = new Label();
            txt_TimKiem = new TextBox();
            lbl_TongSo = new Label();
            pnl_TopWrapper.SuspendLayout();
            pnl_FormCard.SuspendLayout();
            tlp_Fields.SuspendLayout();
            flp_Buttons.SuspendLayout();
            pnl_GridWrapper.SuspendLayout();
            pnl_GridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_GhiDanh).BeginInit();
            flp_SearchBar.SuspendLayout();
            SuspendLayout();
            // 
            // pnl_TopWrapper
            // 
            pnl_TopWrapper.BackColor = Color.FromArgb(241, 245, 249);
            pnl_TopWrapper.Controls.Add(pnl_FormCard);
            pnl_TopWrapper.Dock = DockStyle.Top;
            pnl_TopWrapper.Location = new Point(0, 0);
            pnl_TopWrapper.Name = "pnl_TopWrapper";
            pnl_TopWrapper.Padding = new Padding(16, 14, 16, 10);
            pnl_TopWrapper.Size = new Size(1100, 230);
            pnl_TopWrapper.TabIndex = 1;
            // 
            // pnl_FormCard
            // 
            pnl_FormCard.BackColor = Color.White;
            pnl_FormCard.BorderStyle = BorderStyle.FixedSingle;
            pnl_FormCard.Controls.Add(tlp_Fields);
            pnl_FormCard.Controls.Add(flp_Buttons);
            pnl_FormCard.Dock = DockStyle.Fill;
            pnl_FormCard.Location = new Point(16, 14);
            pnl_FormCard.Name = "pnl_FormCard";
            pnl_FormCard.Padding = new Padding(14, 12, 14, 10);
            pnl_FormCard.Size = new Size(1068, 206);
            pnl_FormCard.TabIndex = 0;
            // 
            // tlp_Fields
            // 
            tlp_Fields.ColumnCount = 6;
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125F));
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlp_Fields.Controls.Add(lbl_MaDK, 0, 0);
            tlp_Fields.Controls.Add(txt_MaDK, 1, 0);
            tlp_Fields.Controls.Add(lbl_LopHoc, 2, 0);
            tlp_Fields.Controls.Add(cbo_MaLop, 3, 0);
            tlp_Fields.Controls.Add(lbl_HocVien, 4, 0);
            tlp_Fields.Controls.Add(cbo_MaHocVien, 5, 0);
            tlp_Fields.Controls.Add(lbl_NgayBatDau, 0, 1);
            tlp_Fields.Controls.Add(dtp_NgayBatDau, 1, 1);
            tlp_Fields.Controls.Add(lbl_NgayKetThuc, 2, 1);
            tlp_Fields.Controls.Add(dtp_NgayKetThuc, 3, 1);
            tlp_Fields.Controls.Add(lbl_TrangThai, 4, 1);
            tlp_Fields.Controls.Add(cbo_TrangThai, 5, 1);
            tlp_Fields.Controls.Add(lbl_ThongTinLopTitle, 0, 2);
            tlp_Fields.Controls.Add(lbl_ThongTinLop, 1, 2);
            tlp_Fields.Dock = DockStyle.Fill;
            tlp_Fields.Location = new Point(14, 12);
            tlp_Fields.Name = "tlp_Fields";
            tlp_Fields.RowCount = 3;
            tlp_Fields.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333F));
            tlp_Fields.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333F));
            tlp_Fields.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333F));
            tlp_Fields.Size = new Size(1038, 136);
            tlp_Fields.TabIndex = 0;
            // 
            // lbl_MaDK
            // 
            lbl_MaDK.Dock = DockStyle.Fill;
            lbl_MaDK.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_MaDK.Location = new Point(3, 0);
            lbl_MaDK.Name = "lbl_MaDK";
            lbl_MaDK.Size = new Size(109, 45);
            lbl_MaDK.TabIndex = 0;
            lbl_MaDK.Text = "Mã ghi danh (*):";
            lbl_MaDK.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_MaDK
            // 
            txt_MaDK.Dock = DockStyle.Fill;
            txt_MaDK.Font = new Font("Segoe UI", 9.5F);
            txt_MaDK.Location = new Point(118, 8);
            txt_MaDK.Margin = new Padding(3, 8, 16, 8);
            txt_MaDK.Name = "txt_MaDK";
            txt_MaDK.Size = new Size(208, 37);
            txt_MaDK.TabIndex = 1;
            // 
            // lbl_LopHoc
            // 
            lbl_LopHoc.Dock = DockStyle.Fill;
            lbl_LopHoc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_LopHoc.Location = new Point(345, 0);
            lbl_LopHoc.Name = "lbl_LopHoc";
            lbl_LopHoc.Size = new Size(109, 45);
            lbl_LopHoc.TabIndex = 2;
            lbl_LopHoc.Text = "Lớp học (*):";
            lbl_LopHoc.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cbo_MaLop
            // 
            cbo_MaLop.Dock = DockStyle.Fill;
            cbo_MaLop.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo_MaLop.Font = new Font("Segoe UI", 9.5F);
            cbo_MaLop.Location = new Point(460, 8);
            cbo_MaLop.Margin = new Padding(3, 8, 16, 8);
            cbo_MaLop.Name = "cbo_MaLop";
            cbo_MaLop.Size = new Size(208, 38);
            cbo_MaLop.TabIndex = 3;
            cbo_MaLop.SelectedIndexChanged += cbo_MaLop_SelectedIndexChanged;
            // 
            // lbl_HocVien
            // 
            lbl_HocVien.Dock = DockStyle.Fill;
            lbl_HocVien.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_HocVien.Location = new Point(687, 0);
            lbl_HocVien.Name = "lbl_HocVien";
            lbl_HocVien.Size = new Size(119, 45);
            lbl_HocVien.TabIndex = 4;
            lbl_HocVien.Text = "Học viên (*):";
            lbl_HocVien.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cbo_MaHocVien
            // 
            cbo_MaHocVien.Dock = DockStyle.Fill;
            cbo_MaHocVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo_MaHocVien.Font = new Font("Segoe UI", 9.5F);
            cbo_MaHocVien.Location = new Point(812, 8);
            cbo_MaHocVien.Margin = new Padding(3, 8, 3, 8);
            cbo_MaHocVien.Name = "cbo_MaHocVien";
            cbo_MaHocVien.Size = new Size(223, 38);
            cbo_MaHocVien.TabIndex = 5;
            // 
            // lbl_NgayBatDau
            // 
            lbl_NgayBatDau.Dock = DockStyle.Fill;
            lbl_NgayBatDau.Font = new Font("Segoe UI", 9F);
            lbl_NgayBatDau.Location = new Point(3, 45);
            lbl_NgayBatDau.Name = "lbl_NgayBatDau";
            lbl_NgayBatDau.Size = new Size(109, 45);
            lbl_NgayBatDau.TabIndex = 6;
            lbl_NgayBatDau.Text = "Ngày bắt đầu:";
            lbl_NgayBatDau.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtp_NgayBatDau
            // 
            dtp_NgayBatDau.CustomFormat = "dd/MM/yyyy";
            dtp_NgayBatDau.Dock = DockStyle.Fill;
            dtp_NgayBatDau.Font = new Font("Segoe UI", 9.5F);
            dtp_NgayBatDau.Format = DateTimePickerFormat.Custom;
            dtp_NgayBatDau.Location = new Point(118, 53);
            dtp_NgayBatDau.Margin = new Padding(3, 8, 16, 8);
            dtp_NgayBatDau.Name = "dtp_NgayBatDau";
            dtp_NgayBatDau.Size = new Size(208, 37);
            dtp_NgayBatDau.TabIndex = 7;
            // 
            // lbl_NgayKetThuc
            // 
            lbl_NgayKetThuc.Dock = DockStyle.Fill;
            lbl_NgayKetThuc.Font = new Font("Segoe UI", 9F);
            lbl_NgayKetThuc.Location = new Point(345, 45);
            lbl_NgayKetThuc.Name = "lbl_NgayKetThuc";
            lbl_NgayKetThuc.Size = new Size(109, 45);
            lbl_NgayKetThuc.TabIndex = 8;
            lbl_NgayKetThuc.Text = "Ngày kết thúc:";
            lbl_NgayKetThuc.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtp_NgayKetThuc
            // 
            dtp_NgayKetThuc.CustomFormat = "dd/MM/yyyy";
            dtp_NgayKetThuc.Dock = DockStyle.Fill;
            dtp_NgayKetThuc.Font = new Font("Segoe UI", 9.5F);
            dtp_NgayKetThuc.Format = DateTimePickerFormat.Custom;
            dtp_NgayKetThuc.Location = new Point(460, 53);
            dtp_NgayKetThuc.Margin = new Padding(3, 8, 16, 8);
            dtp_NgayKetThuc.Name = "dtp_NgayKetThuc";
            dtp_NgayKetThuc.ShowCheckBox = true;
            dtp_NgayKetThuc.Size = new Size(208, 37);
            dtp_NgayKetThuc.TabIndex = 9;
            // 
            // lbl_TrangThai
            // 
            lbl_TrangThai.Dock = DockStyle.Fill;
            lbl_TrangThai.Font = new Font("Segoe UI", 9F);
            lbl_TrangThai.Location = new Point(687, 45);
            lbl_TrangThai.Name = "lbl_TrangThai";
            lbl_TrangThai.Size = new Size(119, 45);
            lbl_TrangThai.TabIndex = 10;
            lbl_TrangThai.Text = "Trạng thái học:";
            lbl_TrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cbo_TrangThai
            // 
            cbo_TrangThai.Dock = DockStyle.Fill;
            cbo_TrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo_TrangThai.Font = new Font("Segoe UI", 9.5F);
            cbo_TrangThai.Items.AddRange(new object[] { "Đang học", "Bảo lưu", "Hoàn thành" });
            cbo_TrangThai.Location = new Point(812, 53);
            cbo_TrangThai.Margin = new Padding(3, 8, 3, 8);
            cbo_TrangThai.Name = "cbo_TrangThai";
            cbo_TrangThai.Size = new Size(223, 38);
            cbo_TrangThai.TabIndex = 11;
            // 
            // lbl_ThongTinLopTitle
            // 
            lbl_ThongTinLopTitle.Dock = DockStyle.Fill;
            lbl_ThongTinLopTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_ThongTinLopTitle.ForeColor = Color.FromArgb(0, 120, 215);
            lbl_ThongTinLopTitle.Location = new Point(3, 90);
            lbl_ThongTinLopTitle.Name = "lbl_ThongTinLopTitle";
            lbl_ThongTinLopTitle.Size = new Size(109, 46);
            lbl_ThongTinLopTitle.TabIndex = 12;
            lbl_ThongTinLopTitle.Text = "Thông tin lớp:";
            lbl_ThongTinLopTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbl_ThongTinLop
            // 
            tlp_Fields.SetColumnSpan(lbl_ThongTinLop, 5);
            lbl_ThongTinLop.Dock = DockStyle.Fill;
            lbl_ThongTinLop.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_ThongTinLop.ForeColor = Color.FromArgb(24, 38, 62);
            lbl_ThongTinLop.Location = new Point(118, 90);
            lbl_ThongTinLop.Name = "lbl_ThongTinLop";
            lbl_ThongTinLop.Size = new Size(917, 46);
            lbl_ThongTinLop.TabIndex = 13;
            lbl_ThongTinLop.Text = "Chưa có dữ liệu lớp học trong hệ thống.";
            lbl_ThongTinLop.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // flp_Buttons
            // 
            flp_Buttons.Controls.Add(btn_GhiDanh);
            flp_Buttons.Controls.Add(btn_HuyGhiDanh);
            flp_Buttons.Controls.Add(btn_LamMoi);
            flp_Buttons.Dock = DockStyle.Bottom;
            flp_Buttons.Location = new Point(14, 148);
            flp_Buttons.Name = "flp_Buttons";
            flp_Buttons.Padding = new Padding(0, 6, 0, 0);
            flp_Buttons.Size = new Size(1038, 46);
            flp_Buttons.TabIndex = 1;
            // 
            // btn_GhiDanh
            // 
            btn_GhiDanh.BackColor = Color.FromArgb(16, 137, 62);
            btn_GhiDanh.Cursor = Cursors.Hand;
            btn_GhiDanh.FlatAppearance.BorderSize = 0;
            btn_GhiDanh.FlatStyle = FlatStyle.Flat;
            btn_GhiDanh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn_GhiDanh.ForeColor = Color.White;
            btn_GhiDanh.Location = new Point(0, 6);
            btn_GhiDanh.Margin = new Padding(0, 0, 10, 0);
            btn_GhiDanh.Name = "btn_GhiDanh";
            btn_GhiDanh.Size = new Size(150, 36);
            btn_GhiDanh.TabIndex = 0;
            btn_GhiDanh.Text = "Ghi danh vào lớp";
            btn_GhiDanh.UseVisualStyleBackColor = false;
            btn_GhiDanh.Click += btn_GhiDanh_Click;
            // 
            // btn_HuyGhiDanh
            // 
            btn_HuyGhiDanh.BackColor = Color.FromArgb(220, 53, 69);
            btn_HuyGhiDanh.Cursor = Cursors.Hand;
            btn_HuyGhiDanh.FlatAppearance.BorderSize = 0;
            btn_HuyGhiDanh.FlatStyle = FlatStyle.Flat;
            btn_HuyGhiDanh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn_HuyGhiDanh.ForeColor = Color.White;
            btn_HuyGhiDanh.Location = new Point(160, 6);
            btn_HuyGhiDanh.Margin = new Padding(0, 0, 10, 0);
            btn_HuyGhiDanh.Name = "btn_HuyGhiDanh";
            btn_HuyGhiDanh.Size = new Size(135, 36);
            btn_HuyGhiDanh.TabIndex = 1;
            btn_HuyGhiDanh.Text = "Hủy ghi danh";
            btn_HuyGhiDanh.UseVisualStyleBackColor = false;
            btn_HuyGhiDanh.Click += btn_HuyGhiDanh_Click;
            // 
            // btn_LamMoi
            // 
            btn_LamMoi.BackColor = Color.FromArgb(240, 244, 248);
            btn_LamMoi.Cursor = Cursors.Hand;
            btn_LamMoi.FlatAppearance.BorderColor = Color.Silver;
            btn_LamMoi.FlatStyle = FlatStyle.Flat;
            btn_LamMoi.Font = new Font("Segoe UI", 9.5F);
            btn_LamMoi.Location = new Point(305, 6);
            btn_LamMoi.Margin = new Padding(0);
            btn_LamMoi.Name = "btn_LamMoi";
            btn_LamMoi.Size = new Size(130, 36);
            btn_LamMoi.TabIndex = 2;
            btn_LamMoi.Text = "Làm mới form";
            btn_LamMoi.UseVisualStyleBackColor = false;
            btn_LamMoi.Click += btn_LamMoi_Click;
            // 
            // pnl_GridWrapper
            // 
            pnl_GridWrapper.BackColor = Color.FromArgb(241, 245, 249);
            pnl_GridWrapper.Controls.Add(pnl_GridCard);
            pnl_GridWrapper.Dock = DockStyle.Fill;
            pnl_GridWrapper.Location = new Point(0, 230);
            pnl_GridWrapper.Name = "pnl_GridWrapper";
            pnl_GridWrapper.Padding = new Padding(16, 0, 16, 14);
            pnl_GridWrapper.Size = new Size(1100, 410);
            pnl_GridWrapper.TabIndex = 0;
            // 
            // pnl_GridCard
            // 
            pnl_GridCard.BackColor = Color.White;
            pnl_GridCard.BorderStyle = BorderStyle.FixedSingle;
            pnl_GridCard.Controls.Add(dgv_GhiDanh);
            pnl_GridCard.Controls.Add(flp_SearchBar);
            pnl_GridCard.Dock = DockStyle.Fill;
            pnl_GridCard.Location = new Point(16, 0);
            pnl_GridCard.Name = "pnl_GridCard";
            pnl_GridCard.Padding = new Padding(14, 10, 14, 12);
            pnl_GridCard.Size = new Size(1068, 396);
            pnl_GridCard.TabIndex = 0;
            // 
            // dgv_GhiDanh
            // 
            dgv_GhiDanh.AllowUserToAddRows = false;
            dgv_GhiDanh.AllowUserToDeleteRows = false;
            dgv_GhiDanh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_GhiDanh.BackgroundColor = Color.White;
            dgv_GhiDanh.ColumnHeadersHeight = 40;
            dgv_GhiDanh.Dock = DockStyle.Fill;
            dgv_GhiDanh.Font = new Font("Segoe UI", 9F);
            dgv_GhiDanh.Location = new Point(14, 56);
            dgv_GhiDanh.MultiSelect = false;
            dgv_GhiDanh.Name = "dgv_GhiDanh";
            dgv_GhiDanh.ReadOnly = true;
            dgv_GhiDanh.RowHeadersVisible = false;
            dgv_GhiDanh.RowHeadersWidth = 72;
            dgv_GhiDanh.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_GhiDanh.Size = new Size(1038, 326);
            dgv_GhiDanh.TabIndex = 0;
            dgv_GhiDanh.CellClick += dgv_GhiDanh_CellClick;
            // 
            // flp_SearchBar
            // 
            flp_SearchBar.Controls.Add(lbl_DanhSachTitle);
            flp_SearchBar.Controls.Add(txt_TimKiem);
            flp_SearchBar.Controls.Add(lbl_TongSo);
            flp_SearchBar.Dock = DockStyle.Top;
            flp_SearchBar.Location = new Point(14, 10);
            flp_SearchBar.Name = "flp_SearchBar";
            flp_SearchBar.Size = new Size(1038, 46);
            flp_SearchBar.TabIndex = 1;
            flp_SearchBar.WrapContents = false;
            // 
            // lbl_DanhSachTitle
            // 
            lbl_DanhSachTitle.AutoSize = true;
            lbl_DanhSachTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lbl_DanhSachTitle.ForeColor = Color.FromArgb(24, 38, 62);
            lbl_DanhSachTitle.Location = new Point(0, 9);
            lbl_DanhSachTitle.Margin = new Padding(0, 9, 18, 0);
            lbl_DanhSachTitle.Name = "lbl_DanhSachTitle";
            lbl_DanhSachTitle.Size = new Size(455, 32);
            lbl_DanhSachTitle.TabIndex = 0;
            lbl_DanhSachTitle.Text = "DANH SÁCH HỌC VIÊN ĐÃ GHI DANH:";
            // 
            // txt_TimKiem
            // 
            txt_TimKiem.Font = new Font("Segoe UI", 9.5F);
            txt_TimKiem.Location = new Point(473, 4);
            txt_TimKiem.Margin = new Padding(0, 4, 18, 0);
            txt_TimKiem.Name = "txt_TimKiem";
            txt_TimKiem.PlaceholderText = "Tìm mã ĐK, mã học viên, họ tên, SĐT...";
            txt_TimKiem.Size = new Size(290, 37);
            txt_TimKiem.TabIndex = 1;
            txt_TimKiem.TextChanged += txt_TimKiem_TextChanged;
            // 
            // lbl_TongSo
            // 
            lbl_TongSo.AutoSize = true;
            lbl_TongSo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lbl_TongSo.ForeColor = Color.FromArgb(0, 120, 215);
            lbl_TongSo.Location = new Point(781, 10);
            lbl_TongSo.Margin = new Padding(0, 10, 0, 0);
            lbl_TongSo.Name = "lbl_TongSo";
            lbl_TongSo.Size = new Size(190, 31);
            lbl_TongSo.TabIndex = 2;
            lbl_TongSo.Text = "Tổng: 0 học viên";
            // 
            // frm_GhiDanh
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1100, 640);
            Controls.Add(pnl_GridWrapper);
            Controls.Add(pnl_TopWrapper);
            Name = "frm_GhiDanh";
            Text = "Quản lý Ghi danh";
            Load += frm_GhiDanh_Load;
            pnl_TopWrapper.ResumeLayout(false);
            pnl_FormCard.ResumeLayout(false);
            tlp_Fields.ResumeLayout(false);
            tlp_Fields.PerformLayout();
            flp_Buttons.ResumeLayout(false);
            pnl_GridWrapper.ResumeLayout(false);
            pnl_GridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_GhiDanh).EndInit();
            flp_SearchBar.ResumeLayout(false);
            flp_SearchBar.PerformLayout();
            ResumeLayout(false);
        }
    }
}