namespace ThienPhuc_EduCenter.GUI
{
    partial class frm_ThoiKhoaBieu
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

        private System.Windows.Forms.Panel pnl_TopWrapper;
        private System.Windows.Forms.Panel pnl_FormCard;
        private System.Windows.Forms.TableLayoutPanel tlp_Fields;

        private System.Windows.Forms.Label lbl_MaTKB;
        private System.Windows.Forms.TextBox txt_MaTKB;
        private System.Windows.Forms.Label lbl_MaLop;
        private System.Windows.Forms.ComboBox cbo_MaLop;
        private System.Windows.Forms.Label lbl_Thu;
        private System.Windows.Forms.ComboBox cbo_Thu;

        private System.Windows.Forms.Label lbl_GiaoVien;
        private System.Windows.Forms.TextBox txt_GiaoVien;
        private System.Windows.Forms.Label lbl_PhongHoc;
        private System.Windows.Forms.TextBox txt_PhongHoc;
        private System.Windows.Forms.Label lbl_TrangThai;
        private System.Windows.Forms.ComboBox cbo_TrangThai;

        private System.Windows.Forms.Label lbl_GioBatDau;
        private System.Windows.Forms.DateTimePicker dtp_GioBatDau;
        private System.Windows.Forms.Label lbl_GioKetThuc;
        private System.Windows.Forms.DateTimePicker dtp_GioKetThuc;
        private System.Windows.Forms.Label lbl_ChonNhanhCa;
        private System.Windows.Forms.ComboBox cbo_ChonNhanhCa;

        private System.Windows.Forms.Label lbl_NgayBatDau;
        private System.Windows.Forms.DateTimePicker dtp_NgayBatDau;
        private System.Windows.Forms.Label lbl_NgayKetThuc;
        private System.Windows.Forms.DateTimePicker dtp_NgayKetThuc;
        private System.Windows.Forms.Label lbl_LuuY;
        private System.Windows.Forms.Label lbl_NoiDungLuuY;

        private System.Windows.Forms.FlowLayoutPanel flp_Buttons;
        private System.Windows.Forms.Button btn_Them;
        private System.Windows.Forms.Button btn_Xoa;
        private System.Windows.Forms.Button btn_LamMoi;

        private System.Windows.Forms.Panel pnl_GridWrapper;
        private System.Windows.Forms.Panel pnl_GridCard;
        private System.Windows.Forms.FlowLayoutPanel flp_SearchBar;
        private System.Windows.Forms.Label lbl_DanhSachTitle;
        private System.Windows.Forms.TextBox txt_TimKiem;
        private System.Windows.Forms.ComboBox cbo_LocThu;
        private System.Windows.Forms.Label lbl_TongSo;
        private System.Windows.Forms.DataGridView dgv_TKB;


        private void InitializeComponent()
        {
            pnl_TopWrapper = new Panel();
            pnl_FormCard = new Panel();
            tlp_Fields = new TableLayoutPanel();
            lbl_MaTKB = new Label();
            txt_MaTKB = new TextBox();
            lbl_MaLop = new Label();
            cbo_MaLop = new ComboBox();
            lbl_Thu = new Label();
            cbo_Thu = new ComboBox();
            lbl_GiaoVien = new Label();
            txt_GiaoVien = new TextBox();
            lbl_PhongHoc = new Label();
            txt_PhongHoc = new TextBox();
            lbl_TrangThai = new Label();
            cbo_TrangThai = new ComboBox();
            lbl_GioBatDau = new Label();
            dtp_GioBatDau = new DateTimePicker();
            lbl_GioKetThuc = new Label();
            dtp_GioKetThuc = new DateTimePicker();
            lbl_ChonNhanhCa = new Label();
            cbo_ChonNhanhCa = new ComboBox();
            lbl_NgayBatDau = new Label();
            dtp_NgayBatDau = new DateTimePicker();
            lbl_NgayKetThuc = new Label();
            dtp_NgayKetThuc = new DateTimePicker();
            lbl_LuuY = new Label();
            lbl_NoiDungLuuY = new Label();
            flp_Buttons = new FlowLayoutPanel();
            btn_Them = new Button();
            btn_Xoa = new Button();
            btn_LamMoi = new Button();
            pnl_GridWrapper = new Panel();
            pnl_GridCard = new Panel();
            dgv_TKB = new DataGridView();
            flp_SearchBar = new FlowLayoutPanel();
            lbl_DanhSachTitle = new Label();
            txt_TimKiem = new TextBox();
            cbo_LocThu = new ComboBox();
            lbl_TongSo = new Label();
            pnl_TopWrapper.SuspendLayout();
            pnl_FormCard.SuspendLayout();
            tlp_Fields.SuspendLayout();
            flp_Buttons.SuspendLayout();
            pnl_GridWrapper.SuspendLayout();
            pnl_GridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_TKB).BeginInit();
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
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125F));
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlp_Fields.Controls.Add(lbl_MaTKB, 0, 0);
            tlp_Fields.Controls.Add(txt_MaTKB, 1, 0);
            tlp_Fields.Controls.Add(lbl_MaLop, 2, 0);
            tlp_Fields.Controls.Add(cbo_MaLop, 3, 0);
            tlp_Fields.Controls.Add(lbl_Thu, 4, 0);
            tlp_Fields.Controls.Add(cbo_Thu, 5, 0);
            tlp_Fields.Controls.Add(lbl_GiaoVien, 0, 1);
            tlp_Fields.Controls.Add(txt_GiaoVien, 1, 1);
            tlp_Fields.Controls.Add(lbl_PhongHoc, 2, 1);
            tlp_Fields.Controls.Add(txt_PhongHoc, 3, 1);
            tlp_Fields.Controls.Add(lbl_TrangThai, 4, 1);
            tlp_Fields.Controls.Add(cbo_TrangThai, 5, 1);
            tlp_Fields.Controls.Add(lbl_GioBatDau, 0, 2);
            tlp_Fields.Controls.Add(dtp_GioBatDau, 1, 2);
            tlp_Fields.Controls.Add(lbl_GioKetThuc, 2, 2);
            tlp_Fields.Controls.Add(dtp_GioKetThuc, 3, 2);
            tlp_Fields.Controls.Add(lbl_ChonNhanhCa, 4, 2);
            tlp_Fields.Controls.Add(cbo_ChonNhanhCa, 5, 2);
            tlp_Fields.Controls.Add(lbl_NgayBatDau, 0, 3);
            tlp_Fields.Controls.Add(dtp_NgayBatDau, 1, 3);
            tlp_Fields.Controls.Add(lbl_NgayKetThuc, 2, 3);
            tlp_Fields.Controls.Add(dtp_NgayKetThuc, 3, 3);
            tlp_Fields.Controls.Add(lbl_LuuY, 4, 3);
            tlp_Fields.Controls.Add(lbl_NoiDungLuuY, 5, 3);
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
            // lbl_MaTKB
            // 
            lbl_MaTKB.Dock = DockStyle.Fill;
            lbl_MaTKB.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_MaTKB.Location = new Point(3, 0);
            lbl_MaTKB.Name = "lbl_MaTKB";
            lbl_MaTKB.Size = new Size(109, 42);
            lbl_MaTKB.TabIndex = 0;
            lbl_MaTKB.Text = "Mã TKB (*):";
            lbl_MaTKB.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_MaTKB
            // 
            txt_MaTKB.Dock = DockStyle.Fill;
            txt_MaTKB.Font = new Font("Segoe UI", 9.5F);
            txt_MaTKB.Location = new Point(118, 6);
            txt_MaTKB.Margin = new Padding(3, 6, 16, 6);
            txt_MaTKB.Name = "txt_MaTKB";
            txt_MaTKB.Size = new Size(206, 37);
            txt_MaTKB.TabIndex = 1;
            // 
            // lbl_MaLop
            // 
            lbl_MaLop.Dock = DockStyle.Fill;
            lbl_MaLop.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_MaLop.Location = new Point(343, 0);
            lbl_MaLop.Name = "lbl_MaLop";
            lbl_MaLop.Size = new Size(114, 42);
            lbl_MaLop.TabIndex = 2;
            lbl_MaLop.Text = "Lớp học (*):";
            lbl_MaLop.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cbo_MaLop
            // 
            cbo_MaLop.Dock = DockStyle.Fill;
            cbo_MaLop.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo_MaLop.Font = new Font("Segoe UI", 9.5F);
            cbo_MaLop.Location = new Point(463, 6);
            cbo_MaLop.Margin = new Padding(3, 6, 16, 6);
            cbo_MaLop.Name = "cbo_MaLop";
            cbo_MaLop.Size = new Size(206, 38);
            cbo_MaLop.TabIndex = 3;
            cbo_MaLop.SelectedIndexChanged += cbo_MaLop_SelectedIndexChanged;
            // 
            // lbl_Thu
            // 
            lbl_Thu.Dock = DockStyle.Fill;
            lbl_Thu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_Thu.Location = new Point(688, 0);
            lbl_Thu.Name = "lbl_Thu";
            lbl_Thu.Size = new Size(119, 42);
            lbl_Thu.TabIndex = 4;
            lbl_Thu.Text = "Thứ trong tuần:";
            lbl_Thu.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cbo_Thu
            // 
            cbo_Thu.Dock = DockStyle.Fill;
            cbo_Thu.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo_Thu.Font = new Font("Segoe UI", 9.5F);
            cbo_Thu.Items.AddRange(new object[] { "Thứ 2", "Thứ 3", "Thứ 4", "Thứ 5", "Thứ 6", "Thứ 7", "Chủ nhật" });
            cbo_Thu.Location = new Point(813, 6);
            cbo_Thu.Margin = new Padding(3, 6, 3, 6);
            cbo_Thu.Name = "cbo_Thu";
            cbo_Thu.Size = new Size(222, 38);
            cbo_Thu.TabIndex = 5;
            // 
            // lbl_GiaoVien
            // 
            lbl_GiaoVien.Dock = DockStyle.Fill;
            lbl_GiaoVien.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_GiaoVien.Location = new Point(3, 42);
            lbl_GiaoVien.Name = "lbl_GiaoVien";
            lbl_GiaoVien.Size = new Size(109, 42);
            lbl_GiaoVien.TabIndex = 6;
            lbl_GiaoVien.Text = "Giáo viên (*):";
            lbl_GiaoVien.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_GiaoVien
            // 
            txt_GiaoVien.Dock = DockStyle.Fill;
            txt_GiaoVien.Font = new Font("Segoe UI", 9.5F);
            txt_GiaoVien.Location = new Point(118, 48);
            txt_GiaoVien.Margin = new Padding(3, 6, 16, 6);
            txt_GiaoVien.Name = "txt_GiaoVien";
            txt_GiaoVien.Size = new Size(206, 37);
            txt_GiaoVien.TabIndex = 7;
            // 
            // lbl_PhongHoc
            // 
            lbl_PhongHoc.Dock = DockStyle.Fill;
            lbl_PhongHoc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_PhongHoc.Location = new Point(343, 42);
            lbl_PhongHoc.Name = "lbl_PhongHoc";
            lbl_PhongHoc.Size = new Size(114, 42);
            lbl_PhongHoc.TabIndex = 8;
            lbl_PhongHoc.Text = "Phòng học (*):";
            lbl_PhongHoc.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_PhongHoc
            // 
            txt_PhongHoc.Dock = DockStyle.Fill;
            txt_PhongHoc.Font = new Font("Segoe UI", 9.5F);
            txt_PhongHoc.Location = new Point(463, 48);
            txt_PhongHoc.Margin = new Padding(3, 6, 16, 6);
            txt_PhongHoc.Name = "txt_PhongHoc";
            txt_PhongHoc.Size = new Size(206, 37);
            txt_PhongHoc.TabIndex = 9;
            // 
            // lbl_TrangThai
            // 
            lbl_TrangThai.Dock = DockStyle.Fill;
            lbl_TrangThai.Font = new Font("Segoe UI", 9F);
            lbl_TrangThai.Location = new Point(688, 42);
            lbl_TrangThai.Name = "lbl_TrangThai";
            lbl_TrangThai.Size = new Size(119, 42);
            lbl_TrangThai.TabIndex = 10;
            lbl_TrangThai.Text = "Trạng thái:";
            lbl_TrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cbo_TrangThai
            // 
            cbo_TrangThai.Dock = DockStyle.Fill;
            cbo_TrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo_TrangThai.Font = new Font("Segoe UI", 9.5F);
            cbo_TrangThai.Items.AddRange(new object[] { "Đang áp dụng", "Ngừng áp dụng" });
            cbo_TrangThai.Location = new Point(813, 48);
            cbo_TrangThai.Margin = new Padding(3, 6, 3, 6);
            cbo_TrangThai.Name = "cbo_TrangThai";
            cbo_TrangThai.Size = new Size(222, 38);
            cbo_TrangThai.TabIndex = 11;
            // 
            // lbl_GioBatDau
            // 
            lbl_GioBatDau.Dock = DockStyle.Fill;
            lbl_GioBatDau.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_GioBatDau.Location = new Point(3, 84);
            lbl_GioBatDau.Name = "lbl_GioBatDau";
            lbl_GioBatDau.Size = new Size(109, 42);
            lbl_GioBatDau.TabIndex = 12;
            lbl_GioBatDau.Text = "Giờ bắt đầu:";
            lbl_GioBatDau.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtp_GioBatDau
            // 
            dtp_GioBatDau.CustomFormat = "HH:mm";
            dtp_GioBatDau.Dock = DockStyle.Fill;
            dtp_GioBatDau.Font = new Font("Segoe UI", 9.5F);
            dtp_GioBatDau.Format = DateTimePickerFormat.Custom;
            dtp_GioBatDau.Location = new Point(118, 90);
            dtp_GioBatDau.Margin = new Padding(3, 6, 16, 6);
            dtp_GioBatDau.Name = "dtp_GioBatDau";
            dtp_GioBatDau.ShowUpDown = true;
            dtp_GioBatDau.Size = new Size(206, 37);
            dtp_GioBatDau.TabIndex = 13;
            // 
            // lbl_GioKetThuc
            // 
            lbl_GioKetThuc.Dock = DockStyle.Fill;
            lbl_GioKetThuc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_GioKetThuc.Location = new Point(343, 84);
            lbl_GioKetThuc.Name = "lbl_GioKetThuc";
            lbl_GioKetThuc.Size = new Size(114, 42);
            lbl_GioKetThuc.TabIndex = 14;
            lbl_GioKetThuc.Text = "Giờ kết thúc:";
            lbl_GioKetThuc.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtp_GioKetThuc
            // 
            dtp_GioKetThuc.CustomFormat = "HH:mm";
            dtp_GioKetThuc.Dock = DockStyle.Fill;
            dtp_GioKetThuc.Font = new Font("Segoe UI", 9.5F);
            dtp_GioKetThuc.Format = DateTimePickerFormat.Custom;
            dtp_GioKetThuc.Location = new Point(463, 90);
            dtp_GioKetThuc.Margin = new Padding(3, 6, 16, 6);
            dtp_GioKetThuc.Name = "dtp_GioKetThuc";
            dtp_GioKetThuc.ShowUpDown = true;
            dtp_GioKetThuc.Size = new Size(206, 37);
            dtp_GioKetThuc.TabIndex = 15;
            // 
            // lbl_ChonNhanhCa
            // 
            lbl_ChonNhanhCa.Dock = DockStyle.Fill;
            lbl_ChonNhanhCa.Font = new Font("Segoe UI", 9F);
            lbl_ChonNhanhCa.Location = new Point(688, 84);
            lbl_ChonNhanhCa.Name = "lbl_ChonNhanhCa";
            lbl_ChonNhanhCa.Size = new Size(119, 42);
            lbl_ChonNhanhCa.TabIndex = 16;
            lbl_ChonNhanhCa.Text = "Chọn nhanh ca:";
            lbl_ChonNhanhCa.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cbo_ChonNhanhCa
            // 
            cbo_ChonNhanhCa.Dock = DockStyle.Fill;
            cbo_ChonNhanhCa.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo_ChonNhanhCa.Font = new Font("Segoe UI", 9F);
            cbo_ChonNhanhCa.Items.AddRange(new object[] { "-- Tự chỉnh giờ --", "Sáng Ca 1 (07:30 - 09:00)", "Sáng Ca 2 (09:15 - 10:45)", "Chiều Ca 1 (13:30 - 15:00)", "Chiều Ca 2 (15:15 - 16:45)", "Tối Ca 1 (17:45 - 19:15)", "Tối Ca 2 (19:30 - 21:00)" });
            cbo_ChonNhanhCa.Location = new Point(813, 90);
            cbo_ChonNhanhCa.Margin = new Padding(3, 6, 3, 6);
            cbo_ChonNhanhCa.Name = "cbo_ChonNhanhCa";
            cbo_ChonNhanhCa.Size = new Size(222, 38);
            cbo_ChonNhanhCa.TabIndex = 17;
            cbo_ChonNhanhCa.SelectedIndexChanged += cbo_ChonNhanhCa_SelectedIndexChanged;
            // 
            // lbl_NgayBatDau
            // 
            lbl_NgayBatDau.Dock = DockStyle.Fill;
            lbl_NgayBatDau.Font = new Font("Segoe UI", 9F);
            lbl_NgayBatDau.Location = new Point(3, 126);
            lbl_NgayBatDau.Name = "lbl_NgayBatDau";
            lbl_NgayBatDau.Size = new Size(109, 45);
            lbl_NgayBatDau.TabIndex = 18;
            lbl_NgayBatDau.Text = "Từ ngày:";
            lbl_NgayBatDau.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtp_NgayBatDau
            // 
            dtp_NgayBatDau.CustomFormat = "dd/MM/yyyy";
            dtp_NgayBatDau.Dock = DockStyle.Fill;
            dtp_NgayBatDau.Font = new Font("Segoe UI", 9.5F);
            dtp_NgayBatDau.Format = DateTimePickerFormat.Custom;
            dtp_NgayBatDau.Location = new Point(118, 132);
            dtp_NgayBatDau.Margin = new Padding(3, 6, 16, 6);
            dtp_NgayBatDau.Name = "dtp_NgayBatDau";
            dtp_NgayBatDau.Size = new Size(206, 37);
            dtp_NgayBatDau.TabIndex = 19;
            // 
            // lbl_NgayKetThuc
            // 
            lbl_NgayKetThuc.Dock = DockStyle.Fill;
            lbl_NgayKetThuc.Font = new Font("Segoe UI", 9F);
            lbl_NgayKetThuc.Location = new Point(343, 126);
            lbl_NgayKetThuc.Name = "lbl_NgayKetThuc";
            lbl_NgayKetThuc.Size = new Size(114, 45);
            lbl_NgayKetThuc.TabIndex = 20;
            lbl_NgayKetThuc.Text = "Đến ngày:";
            lbl_NgayKetThuc.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtp_NgayKetThuc
            // 
            dtp_NgayKetThuc.CustomFormat = "dd/MM/yyyy";
            dtp_NgayKetThuc.Dock = DockStyle.Fill;
            dtp_NgayKetThuc.Font = new Font("Segoe UI", 9.5F);
            dtp_NgayKetThuc.Format = DateTimePickerFormat.Custom;
            dtp_NgayKetThuc.Location = new Point(463, 132);
            dtp_NgayKetThuc.Margin = new Padding(3, 6, 16, 6);
            dtp_NgayKetThuc.Name = "dtp_NgayKetThuc";
            dtp_NgayKetThuc.ShowCheckBox = true;
            dtp_NgayKetThuc.Size = new Size(206, 37);
            dtp_NgayKetThuc.TabIndex = 21;
            // 
            // lbl_LuuY
            // 
            lbl_LuuY.Dock = DockStyle.Fill;
            lbl_LuuY.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_LuuY.ForeColor = Color.FromArgb(0, 120, 215);
            lbl_LuuY.Location = new Point(688, 126);
            lbl_LuuY.Name = "lbl_LuuY";
            lbl_LuuY.Size = new Size(119, 45);
            lbl_LuuY.TabIndex = 22;
            lbl_LuuY.Text = "Kiểm tra trùng:";
            lbl_LuuY.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbl_NoiDungLuuY
            // 
            lbl_NoiDungLuuY.Dock = DockStyle.Fill;
            lbl_NoiDungLuuY.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lbl_NoiDungLuuY.ForeColor = Color.DimGray;
            lbl_NoiDungLuuY.Location = new Point(813, 126);
            lbl_NoiDungLuuY.Name = "lbl_NoiDungLuuY";
            lbl_NoiDungLuuY.Size = new Size(222, 45);
            lbl_NoiDungLuuY.TabIndex = 23;
            lbl_NoiDungLuuY.Text = "Tự động chặn trùng phòng & giáo viên";
            lbl_NoiDungLuuY.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // flp_Buttons
            // 
            flp_Buttons.Controls.Add(btn_Them);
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
            btn_Them.Size = new Size(135, 36);
            btn_Them.TabIndex = 0;
            btn_Them.Text = "Thêm lịch học";
            btn_Them.UseVisualStyleBackColor = false;
            btn_Them.Click += btn_Them_Click;
            // 
            // btn_Xoa
            // 
            btn_Xoa.BackColor = Color.FromArgb(220, 53, 69);
            btn_Xoa.Cursor = Cursors.Hand;
            btn_Xoa.FlatAppearance.BorderSize = 0;
            btn_Xoa.FlatStyle = FlatStyle.Flat;
            btn_Xoa.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn_Xoa.ForeColor = Color.White;
            btn_Xoa.Location = new Point(145, 6);
            btn_Xoa.Margin = new Padding(0, 0, 10, 0);
            btn_Xoa.Name = "btn_Xoa";
            btn_Xoa.Size = new Size(115, 36);
            btn_Xoa.TabIndex = 1;
            btn_Xoa.Text = "Xóa lịch";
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
            btn_LamMoi.Location = new Point(270, 6);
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
            pnl_GridCard.Controls.Add(dgv_TKB);
            pnl_GridCard.Controls.Add(flp_SearchBar);
            pnl_GridCard.Dock = DockStyle.Fill;
            pnl_GridCard.Location = new Point(16, 0);
            pnl_GridCard.Name = "pnl_GridCard";
            pnl_GridCard.Padding = new Padding(14, 10, 14, 12);
            pnl_GridCard.Size = new Size(1068, 361);
            pnl_GridCard.TabIndex = 0;
            // 
            // dgv_TKB
            // 
            dgv_TKB.AllowUserToAddRows = false;
            dgv_TKB.AllowUserToDeleteRows = false;
            dgv_TKB.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_TKB.BackgroundColor = Color.White;
            dgv_TKB.ColumnHeadersHeight = 40;
            dgv_TKB.Dock = DockStyle.Fill;
            dgv_TKB.Font = new Font("Segoe UI", 9F);
            dgv_TKB.Location = new Point(14, 56);
            dgv_TKB.MultiSelect = false;
            dgv_TKB.Name = "dgv_TKB";
            dgv_TKB.ReadOnly = true;
            dgv_TKB.RowHeadersVisible = false;
            dgv_TKB.RowHeadersWidth = 72;
            dgv_TKB.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_TKB.Size = new Size(1038, 291);
            dgv_TKB.TabIndex = 0;
            dgv_TKB.CellClick += dgv_TKB_CellClick;
            // 
            // flp_SearchBar
            // 
            flp_SearchBar.Controls.Add(lbl_DanhSachTitle);
            flp_SearchBar.Controls.Add(txt_TimKiem);
            flp_SearchBar.Controls.Add(cbo_LocThu);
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
            lbl_DanhSachTitle.Size = new Size(260, 32);
            lbl_DanhSachTitle.TabIndex = 0;
            lbl_DanhSachTitle.Text = "DANH SÁCH CA HỌC:";
            // 
            // txt_TimKiem
            // 
            txt_TimKiem.Font = new Font("Segoe UI", 9.5F);
            txt_TimKiem.Location = new Point(278, 4);
            txt_TimKiem.Margin = new Padding(0, 4, 10, 0);
            txt_TimKiem.Name = "txt_TimKiem";
            txt_TimKiem.PlaceholderText = "Tìm mã TKB, lớp, giáo viên, phòng...";
            txt_TimKiem.Size = new Size(275, 37);
            txt_TimKiem.TabIndex = 1;
            txt_TimKiem.TextChanged += BoLoc_Changed;
            // 
            // cbo_LocThu
            // 
            cbo_LocThu.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo_LocThu.Font = new Font("Segoe UI", 9.5F);
            cbo_LocThu.Items.AddRange(new object[] { "-- Tất cả thứ --", "Thứ 2", "Thứ 3", "Thứ 4", "Thứ 5", "Thứ 6", "Thứ 7", "Chủ nhật" });
            cbo_LocThu.Location = new Point(563, 4);
            cbo_LocThu.Margin = new Padding(0, 4, 18, 0);
            cbo_LocThu.Name = "cbo_LocThu";
            cbo_LocThu.Size = new Size(170, 38);
            cbo_LocThu.TabIndex = 2;
            cbo_LocThu.SelectedIndexChanged += BoLoc_Changed;
            // 
            // lbl_TongSo
            // 
            lbl_TongSo.AutoSize = true;
            lbl_TongSo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lbl_TongSo.ForeColor = Color.FromArgb(0, 120, 215);
            lbl_TongSo.Location = new Point(751, 10);
            lbl_TongSo.Margin = new Padding(0, 10, 0, 0);
            lbl_TongSo.Name = "lbl_TongSo";
            lbl_TongSo.Size = new Size(168, 31);
            lbl_TongSo.TabIndex = 3;
            lbl_TongSo.Text = "Tổng: 0 ca học";
            // 
            // frm_ThoiKhoaBieu
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1100, 640);
            Controls.Add(pnl_GridWrapper);
            Controls.Add(pnl_TopWrapper);
            Name = "frm_ThoiKhoaBieu";
            Text = "Quản lý Thời khóa biểu";
            Load += frm_ThoiKhoaBieu_Load;
            pnl_TopWrapper.ResumeLayout(false);
            pnl_FormCard.ResumeLayout(false);
            tlp_Fields.ResumeLayout(false);
            tlp_Fields.PerformLayout();
            flp_Buttons.ResumeLayout(false);
            pnl_GridWrapper.ResumeLayout(false);
            pnl_GridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_TKB).EndInit();
            flp_SearchBar.ResumeLayout(false);
            flp_SearchBar.PerformLayout();
            ResumeLayout(false);
        }
        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>


        #endregion
    }
}