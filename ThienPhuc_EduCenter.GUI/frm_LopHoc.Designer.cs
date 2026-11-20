namespace ThienPhuc_EduCenter.GUI
{
    partial class frm_LopHoc
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnl_TopWrapper;
        private System.Windows.Forms.Panel pnl_FormCard;
        private System.Windows.Forms.TableLayoutPanel tlp_Fields;

        private System.Windows.Forms.Label lbl_MaLop;
        private System.Windows.Forms.TextBox txt_MaLop;
        private System.Windows.Forms.Label lbl_TenLop;
        private System.Windows.Forms.TextBox txt_TenLop;
        private System.Windows.Forms.Label lbl_MonHoc;
        private System.Windows.Forms.ComboBox cbo_MonHoc;

        private System.Windows.Forms.Label lbl_KhoiHoc;
        private System.Windows.Forms.ComboBox cbo_KhoiHoc;
        private System.Windows.Forms.Label lbl_GiaoVien;
        private System.Windows.Forms.TextBox txt_GiaoVien;
        private System.Windows.Forms.Label lbl_PhongHoc;
        private System.Windows.Forms.TextBox txt_PhongHoc;

        private System.Windows.Forms.Label lbl_MucHocPhi;
        private System.Windows.Forms.NumericUpDown nud_MucHocPhi;
        private System.Windows.Forms.Label lbl_SiSoToiDa;
        private System.Windows.Forms.NumericUpDown nud_SiSoToiDa;
        private System.Windows.Forms.Label lbl_SiSoHienTai;
        private System.Windows.Forms.TextBox txt_SiSoHienTai;

        private System.Windows.Forms.Label lbl_NgayKhaiGiang;
        private System.Windows.Forms.DateTimePicker dtp_NgayKhaiGiang;
        private System.Windows.Forms.Label lbl_NgayKetThuc;
        private System.Windows.Forms.DateTimePicker dtp_NgayKetThuc;
        private System.Windows.Forms.Label lbl_TrangThai;
        private System.Windows.Forms.ComboBox cbo_TrangThai;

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
        private System.Windows.Forms.DataGridView dgv_LopHoc;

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
            lbl_MaLop = new Label();
            txt_MaLop = new TextBox();
            lbl_TenLop = new Label();
            txt_TenLop = new TextBox();
            lbl_MonHoc = new Label();
            cbo_MonHoc = new ComboBox();
            lbl_KhoiHoc = new Label();
            cbo_KhoiHoc = new ComboBox();
            lbl_GiaoVien = new Label();
            txt_GiaoVien = new TextBox();
            lbl_PhongHoc = new Label();
            txt_PhongHoc = new TextBox();
            lbl_MucHocPhi = new Label();
            nud_MucHocPhi = new NumericUpDown();
            lbl_SiSoToiDa = new Label();
            nud_SiSoToiDa = new NumericUpDown();
            lbl_SiSoHienTai = new Label();
            txt_SiSoHienTai = new TextBox();
            lbl_NgayKhaiGiang = new Label();
            dtp_NgayKhaiGiang = new DateTimePicker();
            lbl_NgayKetThuc = new Label();
            dtp_NgayKetThuc = new DateTimePicker();
            lbl_TrangThai = new Label();
            cbo_TrangThai = new ComboBox();
            flp_Buttons = new FlowLayoutPanel();
            btn_Them = new Button();
            btn_Sua = new Button();
            btn_Xoa = new Button();
            btn_LamMoi = new Button();
            pnl_GridWrapper = new Panel();
            pnl_GridCard = new Panel();
            dgv_LopHoc = new DataGridView();
            flp_SearchBar = new FlowLayoutPanel();
            lbl_DanhSachTitle = new Label();
            txt_TimKiem = new TextBox();
            cbo_LocTrangThai = new ComboBox();
            lbl_TongSo = new Label();
            pnl_TopWrapper.SuspendLayout();
            pnl_FormCard.SuspendLayout();
            tlp_Fields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nud_MucHocPhi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nud_SiSoToiDa).BeginInit();
            flp_Buttons.SuspendLayout();
            pnl_GridWrapper.SuspendLayout();
            pnl_GridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_LopHoc).BeginInit();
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
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125F));
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlp_Fields.Controls.Add(lbl_MaLop, 0, 0);
            tlp_Fields.Controls.Add(txt_MaLop, 1, 0);
            tlp_Fields.Controls.Add(lbl_TenLop, 2, 0);
            tlp_Fields.Controls.Add(txt_TenLop, 3, 0);
            tlp_Fields.Controls.Add(lbl_MonHoc, 4, 0);
            tlp_Fields.Controls.Add(cbo_MonHoc, 5, 0);
            tlp_Fields.Controls.Add(lbl_KhoiHoc, 0, 1);
            tlp_Fields.Controls.Add(cbo_KhoiHoc, 1, 1);
            tlp_Fields.Controls.Add(lbl_GiaoVien, 2, 1);
            tlp_Fields.Controls.Add(txt_GiaoVien, 3, 1);
            tlp_Fields.Controls.Add(lbl_PhongHoc, 4, 1);
            tlp_Fields.Controls.Add(txt_PhongHoc, 5, 1);
            tlp_Fields.Controls.Add(lbl_MucHocPhi, 0, 2);
            tlp_Fields.Controls.Add(nud_MucHocPhi, 1, 2);
            tlp_Fields.Controls.Add(lbl_SiSoToiDa, 2, 2);
            tlp_Fields.Controls.Add(nud_SiSoToiDa, 3, 2);
            tlp_Fields.Controls.Add(lbl_SiSoHienTai, 4, 2);
            tlp_Fields.Controls.Add(txt_SiSoHienTai, 5, 2);
            tlp_Fields.Controls.Add(lbl_NgayKhaiGiang, 0, 3);
            tlp_Fields.Controls.Add(dtp_NgayKhaiGiang, 1, 3);
            tlp_Fields.Controls.Add(lbl_NgayKetThuc, 2, 3);
            tlp_Fields.Controls.Add(dtp_NgayKetThuc, 3, 3);
            tlp_Fields.Controls.Add(lbl_TrangThai, 4, 3);
            tlp_Fields.Controls.Add(cbo_TrangThai, 5, 3);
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
            // lbl_MaLop
            // 
            lbl_MaLop.Dock = DockStyle.Fill;
            lbl_MaLop.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_MaLop.Location = new Point(3, 0);
            lbl_MaLop.Name = "lbl_MaLop";
            lbl_MaLop.Size = new Size(114, 42);
            lbl_MaLop.TabIndex = 0;
            lbl_MaLop.Text = "Mã lớp (*):";
            lbl_MaLop.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_MaLop
            // 
            txt_MaLop.Dock = DockStyle.Fill;
            txt_MaLop.Font = new Font("Segoe UI", 9.5F);
            txt_MaLop.Location = new Point(123, 6);
            txt_MaLop.Margin = new Padding(3, 6, 16, 6);
            txt_MaLop.Name = "txt_MaLop";
            txt_MaLop.Size = new Size(205, 37);
            txt_MaLop.TabIndex = 1;
            // 
            // lbl_TenLop
            // 
            lbl_TenLop.Dock = DockStyle.Fill;
            lbl_TenLop.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_TenLop.Location = new Point(347, 0);
            lbl_TenLop.Name = "lbl_TenLop";
            lbl_TenLop.Size = new Size(114, 42);
            lbl_TenLop.TabIndex = 2;
            lbl_TenLop.Text = "Tên lớp (*):";
            lbl_TenLop.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_TenLop
            // 
            txt_TenLop.Dock = DockStyle.Fill;
            txt_TenLop.Font = new Font("Segoe UI", 9.5F);
            txt_TenLop.Location = new Point(467, 6);
            txt_TenLop.Margin = new Padding(3, 6, 16, 6);
            txt_TenLop.Name = "txt_TenLop";
            txt_TenLop.Size = new Size(205, 37);
            txt_TenLop.TabIndex = 3;
            // 
            // lbl_MonHoc
            // 
            lbl_MonHoc.Dock = DockStyle.Fill;
            lbl_MonHoc.Font = new Font("Segoe UI", 9F);
            lbl_MonHoc.Location = new Point(691, 0);
            lbl_MonHoc.Name = "lbl_MonHoc";
            lbl_MonHoc.Size = new Size(119, 42);
            lbl_MonHoc.TabIndex = 4;
            lbl_MonHoc.Text = "Môn học:";
            lbl_MonHoc.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cbo_MonHoc
            // 
            cbo_MonHoc.Dock = DockStyle.Fill;
            cbo_MonHoc.Font = new Font("Segoe UI", 9.5F);
            cbo_MonHoc.Items.AddRange(new object[] { "Toán học", "Vật lý", "Hóa học", "Sinh học", "Ngữ văn", "Tiếng Anh", "Tin học" });
            cbo_MonHoc.Location = new Point(816, 6);
            cbo_MonHoc.Margin = new Padding(3, 6, 3, 6);
            cbo_MonHoc.Name = "cbo_MonHoc";
            cbo_MonHoc.Size = new Size(219, 38);
            cbo_MonHoc.TabIndex = 5;
            // 
            // lbl_KhoiHoc
            // 
            lbl_KhoiHoc.Dock = DockStyle.Fill;
            lbl_KhoiHoc.Font = new Font("Segoe UI", 9F);
            lbl_KhoiHoc.Location = new Point(3, 42);
            lbl_KhoiHoc.Name = "lbl_KhoiHoc";
            lbl_KhoiHoc.Size = new Size(114, 42);
            lbl_KhoiHoc.TabIndex = 6;
            lbl_KhoiHoc.Text = "Khối học:";
            lbl_KhoiHoc.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cbo_KhoiHoc
            // 
            cbo_KhoiHoc.Dock = DockStyle.Fill;
            cbo_KhoiHoc.Font = new Font("Segoe UI", 9.5F);
            cbo_KhoiHoc.Items.AddRange(new object[] { "Khối 6", "Khối 7", "Khối 8", "Khối 9", "Khối 10", "Khối 11", "Khối 12", "Luyện thi ĐH" });
            cbo_KhoiHoc.Location = new Point(123, 48);
            cbo_KhoiHoc.Margin = new Padding(3, 6, 16, 6);
            cbo_KhoiHoc.Name = "cbo_KhoiHoc";
            cbo_KhoiHoc.Size = new Size(205, 38);
            cbo_KhoiHoc.TabIndex = 7;
            // 
            // lbl_GiaoVien
            // 
            lbl_GiaoVien.Dock = DockStyle.Fill;
            lbl_GiaoVien.Font = new Font("Segoe UI", 9F);
            lbl_GiaoVien.Location = new Point(347, 42);
            lbl_GiaoVien.Name = "lbl_GiaoVien";
            lbl_GiaoVien.Size = new Size(114, 42);
            lbl_GiaoVien.TabIndex = 8;
            lbl_GiaoVien.Text = "Giáo viên:";
            lbl_GiaoVien.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_GiaoVien
            // 
            txt_GiaoVien.Dock = DockStyle.Fill;
            txt_GiaoVien.Font = new Font("Segoe UI", 9.5F);
            txt_GiaoVien.Location = new Point(467, 48);
            txt_GiaoVien.Margin = new Padding(3, 6, 16, 6);
            txt_GiaoVien.Name = "txt_GiaoVien";
            txt_GiaoVien.Size = new Size(205, 37);
            txt_GiaoVien.TabIndex = 9;
            // 
            // lbl_PhongHoc
            // 
            lbl_PhongHoc.Dock = DockStyle.Fill;
            lbl_PhongHoc.Font = new Font("Segoe UI", 9F);
            lbl_PhongHoc.Location = new Point(691, 42);
            lbl_PhongHoc.Name = "lbl_PhongHoc";
            lbl_PhongHoc.Size = new Size(119, 42);
            lbl_PhongHoc.TabIndex = 10;
            lbl_PhongHoc.Text = "Phòng học:";
            lbl_PhongHoc.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_PhongHoc
            // 
            txt_PhongHoc.Dock = DockStyle.Fill;
            txt_PhongHoc.Font = new Font("Segoe UI", 9.5F);
            txt_PhongHoc.Location = new Point(816, 48);
            txt_PhongHoc.Margin = new Padding(3, 6, 3, 6);
            txt_PhongHoc.Name = "txt_PhongHoc";
            txt_PhongHoc.Size = new Size(219, 37);
            txt_PhongHoc.TabIndex = 11;
            // 
            // lbl_MucHocPhi
            // 
            lbl_MucHocPhi.Dock = DockStyle.Fill;
            lbl_MucHocPhi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_MucHocPhi.Location = new Point(3, 84);
            lbl_MucHocPhi.Name = "lbl_MucHocPhi";
            lbl_MucHocPhi.Size = new Size(114, 42);
            lbl_MucHocPhi.TabIndex = 12;
            lbl_MucHocPhi.Text = "Học phí (VNĐ) (*):";
            lbl_MucHocPhi.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nud_MucHocPhi
            // 
            nud_MucHocPhi.Dock = DockStyle.Fill;
            nud_MucHocPhi.Font = new Font("Segoe UI", 9.5F);
            nud_MucHocPhi.Increment = new decimal(new int[] { 50000, 0, 0, 0 });
            nud_MucHocPhi.Location = new Point(123, 90);
            nud_MucHocPhi.Margin = new Padding(3, 6, 16, 6);
            nud_MucHocPhi.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nud_MucHocPhi.Name = "nud_MucHocPhi";
            nud_MucHocPhi.Size = new Size(205, 37);
            nud_MucHocPhi.TabIndex = 13;
            nud_MucHocPhi.ThousandsSeparator = true;
            nud_MucHocPhi.Value = new decimal(new int[] { 500000, 0, 0, 0 });
            // 
            // lbl_SiSoToiDa
            // 
            lbl_SiSoToiDa.Dock = DockStyle.Fill;
            lbl_SiSoToiDa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_SiSoToiDa.Location = new Point(347, 84);
            lbl_SiSoToiDa.Name = "lbl_SiSoToiDa";
            lbl_SiSoToiDa.Size = new Size(114, 42);
            lbl_SiSoToiDa.TabIndex = 14;
            lbl_SiSoToiDa.Text = "Sĩ số tối đa (*):";
            lbl_SiSoToiDa.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nud_SiSoToiDa
            // 
            nud_SiSoToiDa.Dock = DockStyle.Fill;
            nud_SiSoToiDa.Font = new Font("Segoe UI", 9.5F);
            nud_SiSoToiDa.Location = new Point(467, 90);
            nud_SiSoToiDa.Margin = new Padding(3, 6, 16, 6);
            nud_SiSoToiDa.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
            nud_SiSoToiDa.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nud_SiSoToiDa.Name = "nud_SiSoToiDa";
            nud_SiSoToiDa.Size = new Size(205, 37);
            nud_SiSoToiDa.TabIndex = 15;
            nud_SiSoToiDa.Value = new decimal(new int[] { 25, 0, 0, 0 });
            // 
            // lbl_SiSoHienTai
            // 
            lbl_SiSoHienTai.Dock = DockStyle.Fill;
            lbl_SiSoHienTai.Font = new Font("Segoe UI", 9F);
            lbl_SiSoHienTai.Location = new Point(691, 84);
            lbl_SiSoHienTai.Name = "lbl_SiSoHienTai";
            lbl_SiSoHienTai.Size = new Size(119, 42);
            lbl_SiSoHienTai.TabIndex = 16;
            lbl_SiSoHienTai.Text = "Sĩ số hiện tại:";
            lbl_SiSoHienTai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_SiSoHienTai
            // 
            txt_SiSoHienTai.BackColor = Color.FromArgb(245, 247, 250);
            txt_SiSoHienTai.Dock = DockStyle.Fill;
            txt_SiSoHienTai.Enabled = false;
            txt_SiSoHienTai.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txt_SiSoHienTai.Location = new Point(816, 90);
            txt_SiSoHienTai.Margin = new Padding(3, 6, 3, 6);
            txt_SiSoHienTai.Name = "txt_SiSoHienTai";
            txt_SiSoHienTai.Size = new Size(219, 37);
            txt_SiSoHienTai.TabIndex = 17;
            txt_SiSoHienTai.Text = "0";
            // 
            // lbl_NgayKhaiGiang
            // 
            lbl_NgayKhaiGiang.Dock = DockStyle.Fill;
            lbl_NgayKhaiGiang.Font = new Font("Segoe UI", 9F);
            lbl_NgayKhaiGiang.Location = new Point(3, 126);
            lbl_NgayKhaiGiang.Name = "lbl_NgayKhaiGiang";
            lbl_NgayKhaiGiang.Size = new Size(114, 45);
            lbl_NgayKhaiGiang.TabIndex = 18;
            lbl_NgayKhaiGiang.Text = "Ngày khai giảng:";
            lbl_NgayKhaiGiang.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtp_NgayKhaiGiang
            // 
            dtp_NgayKhaiGiang.CustomFormat = "dd/MM/yyyy";
            dtp_NgayKhaiGiang.Dock = DockStyle.Fill;
            dtp_NgayKhaiGiang.Font = new Font("Segoe UI", 9.5F);
            dtp_NgayKhaiGiang.Format = DateTimePickerFormat.Custom;
            dtp_NgayKhaiGiang.Location = new Point(123, 132);
            dtp_NgayKhaiGiang.Margin = new Padding(3, 6, 16, 6);
            dtp_NgayKhaiGiang.Name = "dtp_NgayKhaiGiang";
            dtp_NgayKhaiGiang.Size = new Size(205, 37);
            dtp_NgayKhaiGiang.TabIndex = 19;
            // 
            // lbl_NgayKetThuc
            // 
            lbl_NgayKetThuc.Dock = DockStyle.Fill;
            lbl_NgayKetThuc.Font = new Font("Segoe UI", 9F);
            lbl_NgayKetThuc.Location = new Point(347, 126);
            lbl_NgayKetThuc.Name = "lbl_NgayKetThuc";
            lbl_NgayKetThuc.Size = new Size(114, 45);
            lbl_NgayKetThuc.TabIndex = 20;
            lbl_NgayKetThuc.Text = "Ngày kết thúc:";
            lbl_NgayKetThuc.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtp_NgayKetThuc
            // 
            dtp_NgayKetThuc.CustomFormat = "dd/MM/yyyy";
            dtp_NgayKetThuc.Dock = DockStyle.Fill;
            dtp_NgayKetThuc.Font = new Font("Segoe UI", 9.5F);
            dtp_NgayKetThuc.Format = DateTimePickerFormat.Custom;
            dtp_NgayKetThuc.Location = new Point(467, 132);
            dtp_NgayKetThuc.Margin = new Padding(3, 6, 16, 6);
            dtp_NgayKetThuc.Name = "dtp_NgayKetThuc";
            dtp_NgayKetThuc.ShowCheckBox = true;
            dtp_NgayKetThuc.Size = new Size(205, 37);
            dtp_NgayKetThuc.TabIndex = 21;
            // 
            // lbl_TrangThai
            // 
            lbl_TrangThai.Dock = DockStyle.Fill;
            lbl_TrangThai.Font = new Font("Segoe UI", 9F);
            lbl_TrangThai.Location = new Point(691, 126);
            lbl_TrangThai.Name = "lbl_TrangThai";
            lbl_TrangThai.Size = new Size(119, 45);
            lbl_TrangThai.TabIndex = 22;
            lbl_TrangThai.Text = "Trạng thái lớp:";
            lbl_TrangThai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cbo_TrangThai
            // 
            cbo_TrangThai.Dock = DockStyle.Fill;
            cbo_TrangThai.Font = new Font("Segoe UI", 9.5F);
            cbo_TrangThai.Items.AddRange(new object[] { "Đang tuyển sinh", "Đang học", "Đã kết thúc", "Tạm ngưng" });
            cbo_TrangThai.Location = new Point(816, 132);
            cbo_TrangThai.Margin = new Padding(3, 6, 3, 6);
            cbo_TrangThai.Name = "cbo_TrangThai";
            cbo_TrangThai.Size = new Size(219, 38);
            cbo_TrangThai.TabIndex = 23;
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
            btn_Them.Size = new Size(130, 36);
            btn_Them.TabIndex = 0;
            btn_Them.Text = "Thêm lớp học";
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
            btn_Sua.Location = new Point(140, 6);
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
            btn_Xoa.Location = new Point(265, 6);
            btn_Xoa.Margin = new Padding(0, 0, 10, 0);
            btn_Xoa.Name = "btn_Xoa";
            btn_Xoa.Size = new Size(110, 36);
            btn_Xoa.TabIndex = 2;
            btn_Xoa.Text = "Xóa lớp";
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
            btn_LamMoi.Location = new Point(385, 6);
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
            pnl_GridCard.Controls.Add(dgv_LopHoc);
            pnl_GridCard.Controls.Add(flp_SearchBar);
            pnl_GridCard.Dock = DockStyle.Fill;
            pnl_GridCard.Location = new Point(16, 0);
            pnl_GridCard.Name = "pnl_GridCard";
            pnl_GridCard.Padding = new Padding(14, 10, 14, 12);
            pnl_GridCard.Size = new Size(1068, 361);
            pnl_GridCard.TabIndex = 0;
            // 
            // dgv_LopHoc
            // 
            dgv_LopHoc.AllowUserToAddRows = false;
            dgv_LopHoc.AllowUserToDeleteRows = false;
            dgv_LopHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_LopHoc.BackgroundColor = Color.White;
            dgv_LopHoc.ColumnHeadersHeight = 40;
            dgv_LopHoc.Dock = DockStyle.Fill;
            dgv_LopHoc.Font = new Font("Segoe UI", 9F);
            dgv_LopHoc.Location = new Point(14, 56);
            dgv_LopHoc.MultiSelect = false;
            dgv_LopHoc.Name = "dgv_LopHoc";
            dgv_LopHoc.ReadOnly = true;
            dgv_LopHoc.RowHeadersVisible = false;
            dgv_LopHoc.RowHeadersWidth = 72;
            dgv_LopHoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_LopHoc.Size = new Size(1038, 291);
            dgv_LopHoc.TabIndex = 0;
            dgv_LopHoc.CellClick += dgv_LopHoc_CellClick;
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
            lbl_DanhSachTitle.Size = new Size(274, 32);
            lbl_DanhSachTitle.TabIndex = 0;
            lbl_DanhSachTitle.Text = "DANH SÁCH LỚP HỌC:";
            // 
            // txt_TimKiem
            // 
            txt_TimKiem.Font = new Font("Segoe UI", 9.5F);
            txt_TimKiem.Location = new Point(292, 4);
            txt_TimKiem.Margin = new Padding(0, 4, 10, 0);
            txt_TimKiem.Name = "txt_TimKiem";
            txt_TimKiem.PlaceholderText = "Tìm mã lớp, tên lớp, môn, giáo viên, phòng...";
            txt_TimKiem.Size = new Size(285, 37);
            txt_TimKiem.TabIndex = 1;
            txt_TimKiem.TextChanged += BoLoc_Changed;
            // 
            // cbo_LocTrangThai
            // 
            cbo_LocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo_LocTrangThai.Font = new Font("Segoe UI", 9.5F);
            cbo_LocTrangThai.Items.AddRange(new object[] { "-- Tất cả trạng thái --", "Đang tuyển sinh", "Đang học", "Đã kết thúc", "Tạm ngưng" });
            cbo_LocTrangThai.Location = new Point(587, 4);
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
            lbl_TongSo.Location = new Point(790, 10);
            lbl_TongSo.Margin = new Padding(0, 10, 0, 0);
            lbl_TongSo.Name = "lbl_TongSo";
            lbl_TongSo.Size = new Size(180, 31);
            lbl_TongSo.TabIndex = 3;
            lbl_TongSo.Text = "Tổng: 0 lớp học";
            // 
            // frm_LopHoc
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1100, 640);
            Controls.Add(pnl_GridWrapper);
            Controls.Add(pnl_TopWrapper);
            Name = "frm_LopHoc";
            Text = "Quản lý Lớp học";
            Load += frm_LopHoc_Load;
            pnl_TopWrapper.ResumeLayout(false);
            pnl_FormCard.ResumeLayout(false);
            tlp_Fields.ResumeLayout(false);
            tlp_Fields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nud_MucHocPhi).EndInit();
            ((System.ComponentModel.ISupportInitialize)nud_SiSoToiDa).EndInit();
            flp_Buttons.ResumeLayout(false);
            pnl_GridWrapper.ResumeLayout(false);
            pnl_GridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_LopHoc).EndInit();
            flp_SearchBar.ResumeLayout(false);
            flp_SearchBar.PerformLayout();
            ResumeLayout(false);
        }
    }
}