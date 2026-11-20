namespace ThienPhuc_EduCenter.GUI
{
    partial class frm_HocVien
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

        private void InitializeComponent()
        {
            pnl_TopWrapper = new Panel();
            pnl_FormCard = new Panel();
            tlp_Fields = new TableLayoutPanel();
            lbl_MaHV = new Label();
            txt_MaHV = new TextBox();
            lbl_HoTen = new Label();
            txt_HoTen = new TextBox();
            lbl_NgaySinh = new Label();
            dtp_NgaySinh = new DateTimePicker();
            lbl_GioiTinh = new Label();
            cbo_GioiTinh = new ComboBox();
            lbl_SDT = new Label();
            txt_SDT = new TextBox();
            lbl_TrangThai = new Label();
            cbo_TrangThai = new ComboBox();
            lbl_TruongHoc = new Label();
            txt_TruongHoc = new TextBox();
            lbl_LopTaiTruong = new Label();
            txt_LopTaiTruong = new TextBox();
            lbl_NgayNhapHoc = new Label();
            dtp_NgayNhapHoc = new DateTimePicker();
            lbl_TenPH = new Label();
            txt_TenPH = new TextBox();
            lbl_SDTPH = new Label();
            txt_SDTPH = new TextBox();
            lbl_DiaChi = new Label();
            txt_DiaChi = new TextBox();
            flp_Buttons = new FlowLayoutPanel();
            btn_Them = new Button();
            btn_Sua = new Button();
            btn_Xoa = new Button();
            btn_LamMoi = new Button();
            pnl_GridWrapper = new Panel();
            pnl_GridCard = new Panel();
            dgv_HocVien = new DataGridView();
            flp_SearchBar = new FlowLayoutPanel();
            lbl_DanhSachTitle = new Label();
            txt_TimKiem = new TextBox();
            cbo_LocTrangThai = new ComboBox();
            lbl_TongSo = new Label();
            pnl_TopWrapper.SuspendLayout();
            pnl_FormCard.SuspendLayout();
            tlp_Fields.SuspendLayout();
            flp_Buttons.SuspendLayout();
            pnl_GridWrapper.SuspendLayout();
            pnl_GridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_HocVien).BeginInit();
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
            pnl_TopWrapper.Size = new Size(1100, 265);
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
            pnl_FormCard.Size = new Size(1068, 241);
            pnl_FormCard.TabIndex = 0;
            // 
            // tlp_Fields
            // 
            tlp_Fields.ColumnCount = 6;
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125F));
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlp_Fields.Controls.Add(lbl_MaHV, 0, 0);
            tlp_Fields.Controls.Add(txt_MaHV, 1, 0);
            tlp_Fields.Controls.Add(lbl_HoTen, 2, 0);
            tlp_Fields.Controls.Add(txt_HoTen, 3, 0);
            tlp_Fields.Controls.Add(lbl_NgaySinh, 4, 0);
            tlp_Fields.Controls.Add(dtp_NgaySinh, 5, 0);
            tlp_Fields.Controls.Add(lbl_GioiTinh, 0, 1);
            tlp_Fields.Controls.Add(cbo_GioiTinh, 1, 1);
            tlp_Fields.Controls.Add(lbl_SDT, 2, 1);
            tlp_Fields.Controls.Add(txt_SDT, 3, 1);
            tlp_Fields.Controls.Add(lbl_TrangThai, 4, 1);
            tlp_Fields.Controls.Add(cbo_TrangThai, 5, 1);
            tlp_Fields.Controls.Add(lbl_TruongHoc, 0, 2);
            tlp_Fields.Controls.Add(txt_TruongHoc, 1, 2);
            tlp_Fields.Controls.Add(lbl_LopTaiTruong, 2, 2);
            tlp_Fields.Controls.Add(txt_LopTaiTruong, 3, 2);
            tlp_Fields.Controls.Add(lbl_NgayNhapHoc, 4, 2);
            tlp_Fields.Controls.Add(dtp_NgayNhapHoc, 5, 2);
            tlp_Fields.Controls.Add(lbl_TenPH, 0, 3);
            tlp_Fields.Controls.Add(txt_TenPH, 1, 3);
            tlp_Fields.Controls.Add(lbl_SDTPH, 2, 3);
            tlp_Fields.Controls.Add(txt_SDTPH, 3, 3);
            tlp_Fields.Controls.Add(lbl_DiaChi, 4, 3);
            tlp_Fields.Controls.Add(txt_DiaChi, 5, 3);
            tlp_Fields.Dock = DockStyle.Fill;
            tlp_Fields.Location = new Point(14, 12);
            tlp_Fields.Name = "tlp_Fields";
            tlp_Fields.RowCount = 4;
            tlp_Fields.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlp_Fields.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlp_Fields.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlp_Fields.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tlp_Fields.Size = new Size(1038, 171);
            tlp_Fields.TabIndex = 0;
            // 
            // lbl_MaHV
            // 
            lbl_MaHV.Dock = DockStyle.Fill;
            lbl_MaHV.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_MaHV.Location = new Point(3, 0);
            lbl_MaHV.Name = "lbl_MaHV";
            lbl_MaHV.Size = new Size(109, 42);
            lbl_MaHV.TabIndex = 0;
            lbl_MaHV.Text = "Mã học viên (*):";
            lbl_MaHV.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_MaHV
            // 
            txt_MaHV.Dock = DockStyle.Fill;
            txt_MaHV.Font = new Font("Segoe UI", 9.5F);
            txt_MaHV.Location = new Point(118, 6);
            txt_MaHV.Margin = new Padding(3, 6, 16, 6);
            txt_MaHV.Name = "txt_MaHV";
            txt_MaHV.Size = new Size(203, 37);
            txt_MaHV.TabIndex = 1;
            // 
            // lbl_HoTen
            // 
            lbl_HoTen.Dock = DockStyle.Fill;
            lbl_HoTen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_HoTen.Location = new Point(340, 0);
            lbl_HoTen.Name = "lbl_HoTen";
            lbl_HoTen.Size = new Size(119, 42);
            lbl_HoTen.TabIndex = 2;
            lbl_HoTen.Text = "Họ và tên (*):";
            lbl_HoTen.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_HoTen
            // 
            txt_HoTen.Dock = DockStyle.Fill;
            txt_HoTen.Font = new Font("Segoe UI", 9.5F);
            txt_HoTen.Location = new Point(465, 6);
            txt_HoTen.Margin = new Padding(3, 6, 16, 6);
            txt_HoTen.Name = "txt_HoTen";
            txt_HoTen.Size = new Size(203, 37);
            txt_HoTen.TabIndex = 3;
            // 
            // lbl_NgaySinh
            // 
            lbl_NgaySinh.Dock = DockStyle.Fill;
            lbl_NgaySinh.Font = new Font("Segoe UI", 9F);
            lbl_NgaySinh.Location = new Point(687, 0);
            lbl_NgaySinh.Name = "lbl_NgaySinh";
            lbl_NgaySinh.Size = new Size(124, 42);
            lbl_NgaySinh.TabIndex = 4;
            lbl_NgaySinh.Text = "Ngày sinh:";
            lbl_NgaySinh.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtp_NgaySinh
            // 
            dtp_NgaySinh.CustomFormat = "dd/MM/yyyy";
            dtp_NgaySinh.Dock = DockStyle.Fill;
            dtp_NgaySinh.Font = new Font("Segoe UI", 9.5F);
            dtp_NgaySinh.Format = DateTimePickerFormat.Custom;
            dtp_NgaySinh.Location = new Point(817, 6);
            dtp_NgaySinh.Margin = new Padding(3, 6, 3, 6);
            dtp_NgaySinh.Name = "dtp_NgaySinh";
            dtp_NgaySinh.Size = new Size(218, 37);
            dtp_NgaySinh.TabIndex = 5;
            // 
            // lbl_GioiTinh
            // 
            lbl_GioiTinh.Dock = DockStyle.Fill;
            lbl_GioiTinh.Font = new Font("Segoe UI", 9F);
            lbl_GioiTinh.Location = new Point(3, 42);
            lbl_GioiTinh.Name = "lbl_GioiTinh";
            lbl_GioiTinh.Size = new Size(109, 42);
            lbl_GioiTinh.TabIndex = 6;
            lbl_GioiTinh.Text = "Giới tính:";
            lbl_GioiTinh.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cbo_GioiTinh
            // 
            cbo_GioiTinh.Dock = DockStyle.Fill;
            cbo_GioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo_GioiTinh.Font = new Font("Segoe UI", 9.5F);
            cbo_GioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
            cbo_GioiTinh.Location = new Point(118, 48);
            cbo_GioiTinh.Margin = new Padding(3, 6, 16, 6);
            cbo_GioiTinh.Name = "cbo_GioiTinh";
            cbo_GioiTinh.Size = new Size(203, 38);
            cbo_GioiTinh.TabIndex = 7;
            // 
            // lbl_SDT
            // 
            lbl_SDT.Dock = DockStyle.Fill;
            lbl_SDT.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_SDT.Location = new Point(340, 42);
            lbl_SDT.Name = "lbl_SDT";
            lbl_SDT.Size = new Size(119, 42);
            lbl_SDT.TabIndex = 8;
            lbl_SDT.Text = "Số điện thoại (*):";
            lbl_SDT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_SDT
            // 
            txt_SDT.Dock = DockStyle.Fill;
            txt_SDT.Font = new Font("Segoe UI", 9.5F);
            txt_SDT.Location = new Point(465, 48);
            txt_SDT.Margin = new Padding(3, 6, 16, 6);
            txt_SDT.Name = "txt_SDT";
            txt_SDT.Size = new Size(203, 37);
            txt_SDT.TabIndex = 9;
            // 
            // lbl_TrangThai
            // 
            lbl_TrangThai.Dock = DockStyle.Fill;
            lbl_TrangThai.Font = new Font("Segoe UI", 9F);
            lbl_TrangThai.Location = new Point(687, 42);
            lbl_TrangThai.Name = "lbl_TrangThai";
            lbl_TrangThai.Size = new Size(124, 42);
            lbl_TrangThai.TabIndex = 10;
            lbl_TrangThai.Text = "Trạng thái:";
            lbl_TrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cbo_TrangThai
            // 
            cbo_TrangThai.Dock = DockStyle.Fill;
            cbo_TrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo_TrangThai.Font = new Font("Segoe UI", 9.5F);
            cbo_TrangThai.Items.AddRange(new object[] { "Đang học", "Bảo lưu", "Nghỉ học" });
            cbo_TrangThai.Location = new Point(817, 48);
            cbo_TrangThai.Margin = new Padding(3, 6, 3, 6);
            cbo_TrangThai.Name = "cbo_TrangThai";
            cbo_TrangThai.Size = new Size(218, 38);
            cbo_TrangThai.TabIndex = 11;
            // 
            // lbl_TruongHoc
            // 
            lbl_TruongHoc.Dock = DockStyle.Fill;
            lbl_TruongHoc.Font = new Font("Segoe UI", 9F);
            lbl_TruongHoc.Location = new Point(3, 84);
            lbl_TruongHoc.Name = "lbl_TruongHoc";
            lbl_TruongHoc.Size = new Size(109, 42);
            lbl_TruongHoc.TabIndex = 12;
            lbl_TruongHoc.Text = "Trường học:";
            lbl_TruongHoc.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_TruongHoc
            // 
            txt_TruongHoc.Dock = DockStyle.Fill;
            txt_TruongHoc.Font = new Font("Segoe UI", 9.5F);
            txt_TruongHoc.Location = new Point(118, 90);
            txt_TruongHoc.Margin = new Padding(3, 6, 16, 6);
            txt_TruongHoc.Name = "txt_TruongHoc";
            txt_TruongHoc.Size = new Size(203, 37);
            txt_TruongHoc.TabIndex = 13;
            // 
            // lbl_LopTaiTruong
            // 
            lbl_LopTaiTruong.Dock = DockStyle.Fill;
            lbl_LopTaiTruong.Font = new Font("Segoe UI", 9F);
            lbl_LopTaiTruong.Location = new Point(340, 84);
            lbl_LopTaiTruong.Name = "lbl_LopTaiTruong";
            lbl_LopTaiTruong.Size = new Size(119, 42);
            lbl_LopTaiTruong.TabIndex = 14;
            lbl_LopTaiTruong.Text = "Lớp tại trường:";
            lbl_LopTaiTruong.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_LopTaiTruong
            // 
            txt_LopTaiTruong.Dock = DockStyle.Fill;
            txt_LopTaiTruong.Font = new Font("Segoe UI", 9.5F);
            txt_LopTaiTruong.Location = new Point(465, 90);
            txt_LopTaiTruong.Margin = new Padding(3, 6, 16, 6);
            txt_LopTaiTruong.Name = "txt_LopTaiTruong";
            txt_LopTaiTruong.Size = new Size(203, 37);
            txt_LopTaiTruong.TabIndex = 15;
            // 
            // lbl_NgayNhapHoc
            // 
            lbl_NgayNhapHoc.Dock = DockStyle.Fill;
            lbl_NgayNhapHoc.Font = new Font("Segoe UI", 9F);
            lbl_NgayNhapHoc.Location = new Point(687, 84);
            lbl_NgayNhapHoc.Name = "lbl_NgayNhapHoc";
            lbl_NgayNhapHoc.Size = new Size(124, 42);
            lbl_NgayNhapHoc.TabIndex = 16;
            lbl_NgayNhapHoc.Text = "Ngày nhập học:";
            lbl_NgayNhapHoc.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtp_NgayNhapHoc
            // 
            dtp_NgayNhapHoc.CustomFormat = "dd/MM/yyyy";
            dtp_NgayNhapHoc.Dock = DockStyle.Fill;
            dtp_NgayNhapHoc.Font = new Font("Segoe UI", 9.5F);
            dtp_NgayNhapHoc.Format = DateTimePickerFormat.Custom;
            dtp_NgayNhapHoc.Location = new Point(817, 90);
            dtp_NgayNhapHoc.Margin = new Padding(3, 6, 3, 6);
            dtp_NgayNhapHoc.Name = "dtp_NgayNhapHoc";
            dtp_NgayNhapHoc.Size = new Size(218, 37);
            dtp_NgayNhapHoc.TabIndex = 17;
            // 
            // lbl_TenPH
            // 
            lbl_TenPH.Dock = DockStyle.Fill;
            lbl_TenPH.Font = new Font("Segoe UI", 9F);
            lbl_TenPH.Location = new Point(3, 126);
            lbl_TenPH.Name = "lbl_TenPH";
            lbl_TenPH.Size = new Size(109, 45);
            lbl_TenPH.TabIndex = 18;
            lbl_TenPH.Text = "Họ tên PH:";
            lbl_TenPH.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_TenPH
            // 
            txt_TenPH.Dock = DockStyle.Fill;
            txt_TenPH.Font = new Font("Segoe UI", 9.5F);
            txt_TenPH.Location = new Point(118, 132);
            txt_TenPH.Margin = new Padding(3, 6, 16, 6);
            txt_TenPH.Name = "txt_TenPH";
            txt_TenPH.Size = new Size(203, 37);
            txt_TenPH.TabIndex = 19;
            // 
            // lbl_SDTPH
            // 
            lbl_SDTPH.Dock = DockStyle.Fill;
            lbl_SDTPH.Font = new Font("Segoe UI", 9F);
            lbl_SDTPH.Location = new Point(340, 126);
            lbl_SDTPH.Name = "lbl_SDTPH";
            lbl_SDTPH.Size = new Size(119, 45);
            lbl_SDTPH.TabIndex = 20;
            lbl_SDTPH.Text = "SĐT Phụ huynh:";
            lbl_SDTPH.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_SDTPH
            // 
            txt_SDTPH.Dock = DockStyle.Fill;
            txt_SDTPH.Font = new Font("Segoe UI", 9.5F);
            txt_SDTPH.Location = new Point(465, 132);
            txt_SDTPH.Margin = new Padding(3, 6, 16, 6);
            txt_SDTPH.Name = "txt_SDTPH";
            txt_SDTPH.Size = new Size(203, 37);
            txt_SDTPH.TabIndex = 21;
            // 
            // lbl_DiaChi
            // 
            lbl_DiaChi.Dock = DockStyle.Fill;
            lbl_DiaChi.Font = new Font("Segoe UI", 9F);
            lbl_DiaChi.Location = new Point(687, 126);
            lbl_DiaChi.Name = "lbl_DiaChi";
            lbl_DiaChi.Size = new Size(124, 45);
            lbl_DiaChi.TabIndex = 22;
            lbl_DiaChi.Text = "Địa chỉ:";
            lbl_DiaChi.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_DiaChi
            // 
            txt_DiaChi.Dock = DockStyle.Fill;
            txt_DiaChi.Font = new Font("Segoe UI", 9.5F);
            txt_DiaChi.Location = new Point(817, 132);
            txt_DiaChi.Margin = new Padding(3, 6, 3, 6);
            txt_DiaChi.Name = "txt_DiaChi";
            txt_DiaChi.Size = new Size(218, 37);
            txt_DiaChi.TabIndex = 23;
            // 
            // flp_Buttons
            // 
            flp_Buttons.Controls.Add(btn_Them);
            flp_Buttons.Controls.Add(btn_Sua);
            flp_Buttons.Controls.Add(btn_Xoa);
            flp_Buttons.Controls.Add(btn_LamMoi);
            flp_Buttons.Dock = DockStyle.Bottom;
            flp_Buttons.Location = new Point(14, 183);
            flp_Buttons.Name = "flp_Buttons";
            flp_Buttons.Padding = new Padding(0, 6, 0, 0);
            flp_Buttons.Size = new Size(1038, 46);
            flp_Buttons.TabIndex = 1;
            // 
            // btn_Them
            // 
            btn_Them.BackColor = Color.FromArgb(16, 137, 62);
            btn_Them.Cursor = Cursors.Hand;
            btn_Them.FlatAppearance.BorderSize = 0;
            btn_Them.FlatStyle = FlatStyle.Flat;
            btn_Them.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn_Them.ForeColor = Color.White;
            btn_Them.Location = new Point(0, 6);
            btn_Them.Margin = new Padding(0, 0, 10, 0);
            btn_Them.Name = "btn_Them";
            btn_Them.Size = new Size(125, 36);
            btn_Them.TabIndex = 0;
            btn_Them.Text = "Thêm học viên";
            btn_Them.UseVisualStyleBackColor = false;
            btn_Them.Click += btn_Them_Click;
            // 
            // btn_Sua
            // 
            btn_Sua.BackColor = Color.FromArgb(0, 120, 215);
            btn_Sua.Cursor = Cursors.Hand;
            btn_Sua.FlatAppearance.BorderSize = 0;
            btn_Sua.FlatStyle = FlatStyle.Flat;
            btn_Sua.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn_Sua.ForeColor = Color.White;
            btn_Sua.Location = new Point(135, 6);
            btn_Sua.Margin = new Padding(0, 0, 10, 0);
            btn_Sua.Name = "btn_Sua";
            btn_Sua.Size = new Size(115, 36);
            btn_Sua.TabIndex = 1;
            btn_Sua.Text = "Cập nhật";
            btn_Sua.UseVisualStyleBackColor = false;
            btn_Sua.Click += btn_Sua_Click;
            // 
            // btn_Xoa
            // 
            btn_Xoa.BackColor = Color.FromArgb(220, 53, 69);
            btn_Xoa.Cursor = Cursors.Hand;
            btn_Xoa.FlatAppearance.BorderSize = 0;
            btn_Xoa.FlatStyle = FlatStyle.Flat;
            btn_Xoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn_Xoa.ForeColor = Color.White;
            btn_Xoa.Location = new Point(260, 6);
            btn_Xoa.Margin = new Padding(0, 0, 10, 0);
            btn_Xoa.Name = "btn_Xoa";
            btn_Xoa.Size = new Size(105, 36);
            btn_Xoa.TabIndex = 2;
            btn_Xoa.Text = "Xóa";
            btn_Xoa.UseVisualStyleBackColor = false;
            btn_Xoa.Click += btn_Xoa_Click;
            // 
            // btn_LamMoi
            // 
            btn_LamMoi.BackColor = Color.FromArgb(240, 244, 248);
            btn_LamMoi.Cursor = Cursors.Hand;
            btn_LamMoi.FlatAppearance.BorderColor = Color.Silver;
            btn_LamMoi.FlatStyle = FlatStyle.Flat;
            btn_LamMoi.Font = new Font("Segoe UI", 9.5F);
            btn_LamMoi.Location = new Point(375, 6);
            btn_LamMoi.Margin = new Padding(0);
            btn_LamMoi.Name = "btn_LamMoi";
            btn_LamMoi.Size = new Size(130, 36);
            btn_LamMoi.TabIndex = 3;
            btn_LamMoi.Text = "Làm mới form";
            btn_LamMoi.UseVisualStyleBackColor = false;
            btn_LamMoi.Click += btn_LamMoi_Click;
            // 
            // pnl_GridWrapper
            // 
            pnl_GridWrapper.BackColor = Color.FromArgb(241, 245, 249);
            pnl_GridWrapper.Controls.Add(pnl_GridCard);
            pnl_GridWrapper.Dock = DockStyle.Fill;
            pnl_GridWrapper.Location = new Point(0, 265);
            pnl_GridWrapper.Name = "pnl_GridWrapper";
            pnl_GridWrapper.Padding = new Padding(16, 0, 16, 14);
            pnl_GridWrapper.Size = new Size(1100, 375);
            pnl_GridWrapper.TabIndex = 0;
            // 
            // pnl_GridCard
            // 
            pnl_GridCard.BackColor = Color.White;
            pnl_GridCard.BorderStyle = BorderStyle.FixedSingle;
            pnl_GridCard.Controls.Add(dgv_HocVien);
            pnl_GridCard.Controls.Add(flp_SearchBar);
            pnl_GridCard.Dock = DockStyle.Fill;
            pnl_GridCard.Location = new Point(16, 0);
            pnl_GridCard.Name = "pnl_GridCard";
            pnl_GridCard.Padding = new Padding(14, 10, 14, 12);
            pnl_GridCard.Size = new Size(1068, 361);
            pnl_GridCard.TabIndex = 0;
            // 
            // dgv_HocVien
            // 
            dgv_HocVien.AllowUserToAddRows = false;
            dgv_HocVien.AllowUserToDeleteRows = false;
            dgv_HocVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_HocVien.BackgroundColor = Color.White;
            dgv_HocVien.ColumnHeadersHeight = 40;
            dgv_HocVien.Dock = DockStyle.Fill;
            dgv_HocVien.Font = new Font("Segoe UI", 9F);
            dgv_HocVien.Location = new Point(14, 56);
            dgv_HocVien.MultiSelect = false;
            dgv_HocVien.Name = "dgv_HocVien";
            dgv_HocVien.ReadOnly = true;
            dgv_HocVien.RowHeadersVisible = false;
            dgv_HocVien.RowHeadersWidth = 72;
            dgv_HocVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_HocVien.Size = new Size(1038, 291);
            dgv_HocVien.TabIndex = 0;
            dgv_HocVien.CellClick += dgv_HocVien_CellClick;
            // 
            // flp_SearchBar
            // 
            flp_SearchBar.Controls.Add(lbl_DanhSachTitle);
            flp_SearchBar.Controls.Add(txt_TimKiem);
            flp_SearchBar.Controls.Add(cbo_LocTrangThai);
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
            lbl_DanhSachTitle.Size = new Size(284, 32);
            lbl_DanhSachTitle.TabIndex = 0;
            lbl_DanhSachTitle.Text = "DANH SÁCH HỌC VIÊN:";
            // 
            // txt_TimKiem
            // 
            txt_TimKiem.Font = new Font("Segoe UI", 9.5F);
            txt_TimKiem.Location = new Point(302, 4);
            txt_TimKiem.Margin = new Padding(0, 4, 10, 0);
            txt_TimKiem.Name = "txt_TimKiem";
            txt_TimKiem.PlaceholderText = "Tìm mã, họ tên, SĐT, trường học...";
            txt_TimKiem.Size = new Size(270, 37);
            txt_TimKiem.TabIndex = 1;
            txt_TimKiem.TextChanged += BoLoc_Changed;
            // 
            // cbo_LocTrangThai
            // 
            cbo_LocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo_LocTrangThai.Font = new Font("Segoe UI", 9.5F);
            cbo_LocTrangThai.Items.AddRange(new object[] { "-- Tất cả trạng thái --", "Đang học", "Bảo lưu", "Nghỉ học" });
            cbo_LocTrangThai.Location = new Point(582, 4);
            cbo_LocTrangThai.Margin = new Padding(0, 4, 18, 0);
            cbo_LocTrangThai.Name = "cbo_LocTrangThai";
            cbo_LocTrangThai.Size = new Size(185, 38);
            cbo_LocTrangThai.TabIndex = 2;
            cbo_LocTrangThai.SelectedIndexChanged += BoLoc_Changed;
            // 
            // lbl_TongSo
            // 
            lbl_TongSo.AutoSize = true;
            lbl_TongSo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lbl_TongSo.ForeColor = Color.FromArgb(0, 120, 215);
            lbl_TongSo.Location = new Point(785, 10);
            lbl_TongSo.Margin = new Padding(0, 10, 0, 0);
            lbl_TongSo.Name = "lbl_TongSo";
            lbl_TongSo.Size = new Size(190, 31);
            lbl_TongSo.TabIndex = 3;
            lbl_TongSo.Text = "Tổng: 0 học viên";
            // 
            // frm_HocVien
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1100, 640);
            Controls.Add(pnl_GridWrapper);
            Controls.Add(pnl_TopWrapper);
            Name = "frm_HocVien";
            Text = "Quản lý Học viên";
            Load += frm_HocVien_Load;
            pnl_TopWrapper.ResumeLayout(false);
            pnl_FormCard.ResumeLayout(false);
            tlp_Fields.ResumeLayout(false);
            tlp_Fields.PerformLayout();
            flp_Buttons.ResumeLayout(false);
            pnl_GridWrapper.ResumeLayout(false);
            pnl_GridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_HocVien).EndInit();
            flp_SearchBar.ResumeLayout(false);
            flp_SearchBar.PerformLayout();
            ResumeLayout(false);
        }
        #region Windows Form Designer generated code
        private System.Windows.Forms.Panel pnl_TopWrapper;
        private System.Windows.Forms.Panel pnl_FormCard;
        private System.Windows.Forms.TableLayoutPanel tlp_Fields;
        private System.Windows.Forms.Label lbl_MaHV;
        private System.Windows.Forms.TextBox txt_MaHV;
        private System.Windows.Forms.Label lbl_HoTen;
        private System.Windows.Forms.TextBox txt_HoTen;
        private System.Windows.Forms.Label lbl_NgaySinh;
        private System.Windows.Forms.DateTimePicker dtp_NgaySinh;
        private System.Windows.Forms.Label lbl_GioiTinh;
        private System.Windows.Forms.ComboBox cbo_GioiTinh;
        private System.Windows.Forms.Label lbl_SDT;
        private System.Windows.Forms.TextBox txt_SDT;
        private System.Windows.Forms.Label lbl_TrangThai;
        private System.Windows.Forms.ComboBox cbo_TrangThai;
        private System.Windows.Forms.Label lbl_TruongHoc;
        private System.Windows.Forms.TextBox txt_TruongHoc;
        private System.Windows.Forms.Label lbl_LopTaiTruong;
        private System.Windows.Forms.TextBox txt_LopTaiTruong;
        private System.Windows.Forms.Label lbl_NgayNhapHoc;
        private System.Windows.Forms.DateTimePicker dtp_NgayNhapHoc;
        private System.Windows.Forms.Label lbl_TenPH;
        private System.Windows.Forms.TextBox txt_TenPH;
        private System.Windows.Forms.Label lbl_SDTPH;
        private System.Windows.Forms.TextBox txt_SDTPH;
        private System.Windows.Forms.Label lbl_DiaChi;
        private System.Windows.Forms.TextBox txt_DiaChi;

        private System.Windows.Forms.FlowLayoutPanel flp_Buttons;
        private System.Windows.Forms.Button btn_Them;
        private System.Windows.Forms.Button btn_Sua;
        private System.Windows.Forms.Button btn_Xoa;
        private System.Windows.Forms.Button btn_LamMoi;

        private System.Windows.Forms.Panel pnl_GridWrapper;
        private System.Windows.Forms.Panel pnl_GridCard;
        private System.Windows.Forms.FlowLayoutPanel flp_SearchBar;
        private System.Windows.Forms.Label lbl_DanhSachTitle;
        private System.Windows.Forms.TextBox txt_TimKiem;
        private System.Windows.Forms.ComboBox cbo_LocTrangThai;
        private System.Windows.Forms.Label lbl_TongSo;
        private System.Windows.Forms.DataGridView dgv_HocVien;

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        #endregion
    }
}