namespace ThienPhuc_EduCenter.GUI
{
    partial class frm_HocPhi
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnl_TopWrapper;
        private System.Windows.Forms.Panel pnl_FormCard;
        private System.Windows.Forms.TableLayoutPanel tlp_Fields;

        private System.Windows.Forms.Label lbl_MaPT;
        private System.Windows.Forms.TextBox txt_MaPT;
        private System.Windows.Forms.Label lbl_LopHoc;
        private System.Windows.Forms.ComboBox cbo_MaLop;
        private System.Windows.Forms.Label lbl_HocVien;
        private System.Windows.Forms.ComboBox cbo_MaHocVien;

        private System.Windows.Forms.Label lbl_KyHoc;
        private System.Windows.Forms.ComboBox cbo_KyHoc;
        private System.Windows.Forms.Label lbl_SoTienThu;
        private System.Windows.Forms.NumericUpDown nud_SoTienThu;
        private System.Windows.Forms.Label lbl_PhuongThuc;
        private System.Windows.Forms.ComboBox cbo_PhuongThuc;

        private System.Windows.Forms.Label lbl_NgayThanhToan;
        private System.Windows.Forms.DateTimePicker dtp_NgayThanhToan;
        private System.Windows.Forms.Label lbl_HocPhiLop;
        private System.Windows.Forms.TextBox txt_HocPhiLop;
        private System.Windows.Forms.Label lbl_ConNo;
        private System.Windows.Forms.TextBox txt_ConNo;

        private System.Windows.Forms.Label lbl_ChiTietNoTitle;
        private System.Windows.Forms.Label lbl_ChiTietNo;

        private System.Windows.Forms.FlowLayoutPanel flp_Buttons;
        private System.Windows.Forms.Button btn_ThuTien;
        private System.Windows.Forms.Button btn_DienDuNo;
        private System.Windows.Forms.Button btn_LamMoi;

        private System.Windows.Forms.Panel pnl_GridWrapper;
        private System.Windows.Forms.Panel pnl_GridCard;
        private System.Windows.Forms.FlowLayoutPanel flp_SearchBar;
        private System.Windows.Forms.Label lbl_DanhSachTitle;
        private System.Windows.Forms.TextBox txt_TimKiem;
        private System.Windows.Forms.ComboBox cbo_LocTrangThai;
        private System.Windows.Forms.Label lbl_TongSo;
        private System.Windows.Forms.DataGridView dgv_PhieuThu;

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
            lbl_MaPT = new Label();
            txt_MaPT = new TextBox();
            lbl_LopHoc = new Label();
            cbo_MaLop = new ComboBox();
            lbl_HocVien = new Label();
            cbo_MaHocVien = new ComboBox();
            lbl_KyHoc = new Label();
            cbo_KyHoc = new ComboBox();
            lbl_SoTienThu = new Label();
            nud_SoTienThu = new NumericUpDown();
            lbl_PhuongThuc = new Label();
            cbo_PhuongThuc = new ComboBox();
            lbl_NgayThanhToan = new Label();
            dtp_NgayThanhToan = new DateTimePicker();
            lbl_HocPhiLop = new Label();
            txt_HocPhiLop = new TextBox();
            lbl_ConNo = new Label();
            txt_ConNo = new TextBox();
            lbl_ChiTietNoTitle = new Label();
            lbl_ChiTietNo = new Label();
            flp_Buttons = new FlowLayoutPanel();
            btn_ThuTien = new Button();
            btn_DienDuNo = new Button();
            btn_LamMoi = new Button();
            pnl_GridWrapper = new Panel();
            pnl_GridCard = new Panel();
            dgv_PhieuThu = new DataGridView();
            flp_SearchBar = new FlowLayoutPanel();
            lbl_DanhSachTitle = new Label();
            txt_TimKiem = new TextBox();
            cbo_LocTrangThai = new ComboBox();
            lbl_TongSo = new Label();
            pnl_TopWrapper.SuspendLayout();
            pnl_FormCard.SuspendLayout();
            tlp_Fields.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nud_SoTienThu).BeginInit();
            flp_Buttons.SuspendLayout();
            pnl_GridWrapper.SuspendLayout();
            pnl_GridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_PhieuThu).BeginInit();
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
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 125F));
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlp_Fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
            tlp_Fields.Controls.Add(lbl_MaPT, 0, 0);
            tlp_Fields.Controls.Add(txt_MaPT, 1, 0);
            tlp_Fields.Controls.Add(lbl_LopHoc, 2, 0);
            tlp_Fields.Controls.Add(cbo_MaLop, 3, 0);
            tlp_Fields.Controls.Add(lbl_HocVien, 4, 0);
            tlp_Fields.Controls.Add(cbo_MaHocVien, 5, 0);
            tlp_Fields.Controls.Add(lbl_KyHoc, 0, 1);
            tlp_Fields.Controls.Add(cbo_KyHoc, 1, 1);
            tlp_Fields.Controls.Add(lbl_SoTienThu, 2, 1);
            tlp_Fields.Controls.Add(nud_SoTienThu, 3, 1);
            tlp_Fields.Controls.Add(lbl_PhuongThuc, 4, 1);
            tlp_Fields.Controls.Add(cbo_PhuongThuc, 5, 1);
            tlp_Fields.Controls.Add(lbl_NgayThanhToan, 0, 2);
            tlp_Fields.Controls.Add(dtp_NgayThanhToan, 1, 2);
            tlp_Fields.Controls.Add(lbl_HocPhiLop, 2, 2);
            tlp_Fields.Controls.Add(txt_HocPhiLop, 3, 2);
            tlp_Fields.Controls.Add(lbl_ConNo, 4, 2);
            tlp_Fields.Controls.Add(txt_ConNo, 5, 2);
            tlp_Fields.Controls.Add(lbl_ChiTietNoTitle, 0, 3);
            tlp_Fields.Controls.Add(lbl_ChiTietNo, 1, 3);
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
            // lbl_MaPT
            // 
            lbl_MaPT.Dock = DockStyle.Fill;
            lbl_MaPT.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_MaPT.Location = new Point(3, 0);
            lbl_MaPT.Name = "lbl_MaPT";
            lbl_MaPT.Size = new Size(119, 42);
            lbl_MaPT.TabIndex = 0;
            lbl_MaPT.Text = "Mã phiếu thu (*):";
            lbl_MaPT.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_MaPT
            // 
            txt_MaPT.Dock = DockStyle.Fill;
            txt_MaPT.Font = new Font("Segoe UI", 9.5F);
            txt_MaPT.Location = new Point(128, 6);
            txt_MaPT.Margin = new Padding(3, 6, 16, 6);
            txt_MaPT.Name = "txt_MaPT";
            txt_MaPT.Size = new Size(201, 37);
            txt_MaPT.TabIndex = 1;
            // 
            // lbl_LopHoc
            // 
            lbl_LopHoc.Dock = DockStyle.Fill;
            lbl_LopHoc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_LopHoc.Location = new Point(348, 0);
            lbl_LopHoc.Name = "lbl_LopHoc";
            lbl_LopHoc.Size = new Size(114, 42);
            lbl_LopHoc.TabIndex = 2;
            lbl_LopHoc.Text = "Lớp học (*):";
            lbl_LopHoc.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cbo_MaLop
            // 
            cbo_MaLop.Dock = DockStyle.Fill;
            cbo_MaLop.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo_MaLop.Font = new Font("Segoe UI", 9.5F);
            cbo_MaLop.Location = new Point(468, 6);
            cbo_MaLop.Margin = new Padding(3, 6, 16, 6);
            cbo_MaLop.Name = "cbo_MaLop";
            cbo_MaLop.Size = new Size(201, 38);
            cbo_MaLop.TabIndex = 3;
            cbo_MaLop.SelectedIndexChanged += cbo_MaLop_SelectedIndexChanged;
            // 
            // lbl_HocVien
            // 
            lbl_HocVien.Dock = DockStyle.Fill;
            lbl_HocVien.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_HocVien.Location = new Point(688, 0);
            lbl_HocVien.Name = "lbl_HocVien";
            lbl_HocVien.Size = new Size(124, 42);
            lbl_HocVien.TabIndex = 4;
            lbl_HocVien.Text = "Học viên (*):";
            lbl_HocVien.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cbo_MaHocVien
            // 
            cbo_MaHocVien.Dock = DockStyle.Fill;
            cbo_MaHocVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo_MaHocVien.Font = new Font("Segoe UI", 9.5F);
            cbo_MaHocVien.Location = new Point(818, 6);
            cbo_MaHocVien.Margin = new Padding(3, 6, 3, 6);
            cbo_MaHocVien.Name = "cbo_MaHocVien";
            cbo_MaHocVien.Size = new Size(217, 38);
            cbo_MaHocVien.TabIndex = 5;
            cbo_MaHocVien.SelectedIndexChanged += cbo_MaHocVien_SelectedIndexChanged;
            // 
            // lbl_KyHoc
            // 
            lbl_KyHoc.Dock = DockStyle.Fill;
            lbl_KyHoc.Font = new Font("Segoe UI", 9F);
            lbl_KyHoc.Location = new Point(3, 42);
            lbl_KyHoc.Name = "lbl_KyHoc";
            lbl_KyHoc.Size = new Size(119, 42);
            lbl_KyHoc.TabIndex = 6;
            lbl_KyHoc.Text = "Kỳ học / Đợt thu:";
            lbl_KyHoc.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cbo_KyHoc
            // 
            cbo_KyHoc.Dock = DockStyle.Fill;
            cbo_KyHoc.Font = new Font("Segoe UI", 9.5F);
            cbo_KyHoc.Items.AddRange(new object[] { "Học kỳ 1 (2026-2027)", "Học kỳ 2 (2026-2027)", "Khóa Hè 2026", "Đợt 1 - Trọn khóa", "Đợt 2 - Trọn khóa" });
            cbo_KyHoc.Location = new Point(128, 48);
            cbo_KyHoc.Margin = new Padding(3, 6, 16, 6);
            cbo_KyHoc.Name = "cbo_KyHoc";
            cbo_KyHoc.Size = new Size(201, 38);
            cbo_KyHoc.TabIndex = 7;
            // 
            // lbl_SoTienThu
            // 
            lbl_SoTienThu.Dock = DockStyle.Fill;
            lbl_SoTienThu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_SoTienThu.Location = new Point(348, 42);
            lbl_SoTienThu.Name = "lbl_SoTienThu";
            lbl_SoTienThu.Size = new Size(114, 42);
            lbl_SoTienThu.TabIndex = 8;
            lbl_SoTienThu.Text = "Số tiền thu (*):";
            lbl_SoTienThu.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nud_SoTienThu
            // 
            nud_SoTienThu.Dock = DockStyle.Fill;
            nud_SoTienThu.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            nud_SoTienThu.Increment = new decimal(new int[] { 50000, 0, 0, 0 });
            nud_SoTienThu.Location = new Point(468, 48);
            nud_SoTienThu.Margin = new Padding(3, 6, 16, 6);
            nud_SoTienThu.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nud_SoTienThu.Name = "nud_SoTienThu";
            nud_SoTienThu.Size = new Size(201, 37);
            nud_SoTienThu.TabIndex = 9;
            nud_SoTienThu.ThousandsSeparator = true;
            // 
            // lbl_PhuongThuc
            // 
            lbl_PhuongThuc.Dock = DockStyle.Fill;
            lbl_PhuongThuc.Font = new Font("Segoe UI", 9F);
            lbl_PhuongThuc.Location = new Point(688, 42);
            lbl_PhuongThuc.Name = "lbl_PhuongThuc";
            lbl_PhuongThuc.Size = new Size(124, 42);
            lbl_PhuongThuc.TabIndex = 10;
            lbl_PhuongThuc.Text = "Hình thức TT:";
            lbl_PhuongThuc.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cbo_PhuongThuc
            // 
            cbo_PhuongThuc.Dock = DockStyle.Fill;
            cbo_PhuongThuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo_PhuongThuc.Font = new Font("Segoe UI", 9.5F);
            cbo_PhuongThuc.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Quét mã QR" });
            cbo_PhuongThuc.Location = new Point(818, 48);
            cbo_PhuongThuc.Margin = new Padding(3, 6, 3, 6);
            cbo_PhuongThuc.Name = "cbo_PhuongThuc";
            cbo_PhuongThuc.Size = new Size(217, 38);
            cbo_PhuongThuc.TabIndex = 11;
            // 
            // lbl_NgayThanhToan
            // 
            lbl_NgayThanhToan.Dock = DockStyle.Fill;
            lbl_NgayThanhToan.Font = new Font("Segoe UI", 9F);
            lbl_NgayThanhToan.Location = new Point(3, 84);
            lbl_NgayThanhToan.Name = "lbl_NgayThanhToan";
            lbl_NgayThanhToan.Size = new Size(119, 42);
            lbl_NgayThanhToan.TabIndex = 12;
            lbl_NgayThanhToan.Text = "Ngày thanh toán:";
            lbl_NgayThanhToan.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtp_NgayThanhToan
            // 
            dtp_NgayThanhToan.CustomFormat = "dd/MM/yyyy";
            dtp_NgayThanhToan.Dock = DockStyle.Fill;
            dtp_NgayThanhToan.Font = new Font("Segoe UI", 9.5F);
            dtp_NgayThanhToan.Format = DateTimePickerFormat.Custom;
            dtp_NgayThanhToan.Location = new Point(128, 90);
            dtp_NgayThanhToan.Margin = new Padding(3, 6, 16, 6);
            dtp_NgayThanhToan.Name = "dtp_NgayThanhToan";
            dtp_NgayThanhToan.Size = new Size(201, 37);
            dtp_NgayThanhToan.TabIndex = 13;
            // 
            // lbl_HocPhiLop
            // 
            lbl_HocPhiLop.Dock = DockStyle.Fill;
            lbl_HocPhiLop.Font = new Font("Segoe UI", 9F);
            lbl_HocPhiLop.Location = new Point(348, 84);
            lbl_HocPhiLop.Name = "lbl_HocPhiLop";
            lbl_HocPhiLop.Size = new Size(114, 42);
            lbl_HocPhiLop.TabIndex = 14;
            lbl_HocPhiLop.Text = "Học phí lớp:";
            lbl_HocPhiLop.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_HocPhiLop
            // 
            txt_HocPhiLop.BackColor = Color.FromArgb(245, 247, 250);
            txt_HocPhiLop.Dock = DockStyle.Fill;
            txt_HocPhiLop.Enabled = false;
            txt_HocPhiLop.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txt_HocPhiLop.Location = new Point(468, 90);
            txt_HocPhiLop.Margin = new Padding(3, 6, 16, 6);
            txt_HocPhiLop.Name = "txt_HocPhiLop";
            txt_HocPhiLop.Size = new Size(201, 37);
            txt_HocPhiLop.TabIndex = 15;
            txt_HocPhiLop.Text = "0 VNĐ";
            // 
            // lbl_ConNo
            // 
            lbl_ConNo.Dock = DockStyle.Fill;
            lbl_ConNo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_ConNo.Location = new Point(688, 84);
            lbl_ConNo.Name = "lbl_ConNo";
            lbl_ConNo.Size = new Size(124, 42);
            lbl_ConNo.TabIndex = 16;
            lbl_ConNo.Text = "Còn nợ hiện tại:";
            lbl_ConNo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txt_ConNo
            // 
            txt_ConNo.BackColor = Color.FromArgb(255, 248, 246);
            txt_ConNo.Dock = DockStyle.Fill;
            txt_ConNo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            txt_ConNo.ForeColor = Color.Firebrick;
            txt_ConNo.Location = new Point(818, 90);
            txt_ConNo.Margin = new Padding(3, 6, 3, 6);
            txt_ConNo.Name = "txt_ConNo";
            txt_ConNo.ReadOnly = true;
            txt_ConNo.Size = new Size(217, 37);
            txt_ConNo.TabIndex = 17;
            txt_ConNo.Text = "0 VNĐ";
            // 
            // lbl_ChiTietNoTitle
            // 
            lbl_ChiTietNoTitle.Dock = DockStyle.Fill;
            lbl_ChiTietNoTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_ChiTietNoTitle.ForeColor = Color.FromArgb(0, 120, 215);
            lbl_ChiTietNoTitle.Location = new Point(3, 126);
            lbl_ChiTietNoTitle.Name = "lbl_ChiTietNoTitle";
            lbl_ChiTietNoTitle.Size = new Size(119, 45);
            lbl_ChiTietNoTitle.TabIndex = 18;
            lbl_ChiTietNoTitle.Text = "Tình trạng công nợ:";
            lbl_ChiTietNoTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbl_ChiTietNo
            // 
            tlp_Fields.SetColumnSpan(lbl_ChiTietNo, 5);
            lbl_ChiTietNo.Dock = DockStyle.Fill;
            lbl_ChiTietNo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl_ChiTietNo.ForeColor = Color.FromArgb(24, 38, 62);
            lbl_ChiTietNo.Location = new Point(128, 126);
            lbl_ChiTietNo.Name = "lbl_ChiTietNo";
            lbl_ChiTietNo.Size = new Size(907, 45);
            lbl_ChiTietNo.TabIndex = 19;
            lbl_ChiTietNo.Text = "Chọn lớp học và học viên đã ghi danh để tra cứu công nợ.";
            lbl_ChiTietNo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // flp_Buttons
            // 
            flp_Buttons.Controls.Add(btn_ThuTien);
            flp_Buttons.Controls.Add(btn_DienDuNo);
            flp_Buttons.Controls.Add(btn_LamMoi);
            flp_Buttons.Dock = DockStyle.Bottom;
            flp_Buttons.Location = new Point(14, 183);
            flp_Buttons.Name = "flp_Buttons";
            flp_Buttons.Padding = new Padding(0, 6, 0, 0);
            flp_Buttons.Size = new Size(1038, 46);
            flp_Buttons.TabIndex = 1;
            // 
            // btn_ThuTien
            // 
            btn_ThuTien.BackColor = Color.FromArgb(16, 137, 62);
            btn_ThuTien.Cursor = Cursors.Hand;
            btn_ThuTien.FlatAppearance.BorderSize = 0;
            btn_ThuTien.FlatStyle = FlatStyle.Flat;
            btn_ThuTien.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn_ThuTien.ForeColor = Color.White;
            btn_ThuTien.Location = new Point(0, 6);
            btn_ThuTien.Margin = new Padding(0, 0, 10, 0);
            btn_ThuTien.Name = "btn_ThuTien";
            btn_ThuTien.Size = new Size(145, 36);
            btn_ThuTien.TabIndex = 0;
            btn_ThuTien.Text = "Lập phiếu thu";
            btn_ThuTien.UseVisualStyleBackColor = false;
            btn_ThuTien.Click += btn_ThuTien_Click;
            // 
            // btn_DienDuNo
            // 
            btn_DienDuNo.BackColor = Color.FromArgb(0, 120, 215);
            btn_DienDuNo.Cursor = Cursors.Hand;
            btn_DienDuNo.FlatAppearance.BorderSize = 0;
            btn_DienDuNo.FlatStyle = FlatStyle.Flat;
            btn_DienDuNo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn_DienDuNo.ForeColor = Color.White;
            btn_DienDuNo.Location = new Point(155, 6);
            btn_DienDuNo.Margin = new Padding(0, 0, 10, 0);
            btn_DienDuNo.Name = "btn_DienDuNo";
            btn_DienDuNo.Size = new Size(140, 36);
            btn_DienDuNo.TabIndex = 1;
            btn_DienDuNo.Text = "Điền đủ số nợ";
            btn_DienDuNo.UseVisualStyleBackColor = false;
            btn_DienDuNo.Click += btn_DienDuNo_Click;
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
            pnl_GridCard.Controls.Add(dgv_PhieuThu);
            pnl_GridCard.Controls.Add(flp_SearchBar);
            pnl_GridCard.Dock = DockStyle.Fill;
            pnl_GridCard.Location = new Point(16, 0);
            pnl_GridCard.Name = "pnl_GridCard";
            pnl_GridCard.Padding = new Padding(14, 10, 14, 12);
            pnl_GridCard.Size = new Size(1068, 361);
            pnl_GridCard.TabIndex = 0;
            // 
            // dgv_PhieuThu
            // 
            dgv_PhieuThu.AllowUserToAddRows = false;
            dgv_PhieuThu.AllowUserToDeleteRows = false;
            dgv_PhieuThu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_PhieuThu.BackgroundColor = Color.White;
            dgv_PhieuThu.ColumnHeadersHeight = 40;
            dgv_PhieuThu.Dock = DockStyle.Fill;
            dgv_PhieuThu.Font = new Font("Segoe UI", 9F);
            dgv_PhieuThu.Location = new Point(14, 56);
            dgv_PhieuThu.MultiSelect = false;
            dgv_PhieuThu.Name = "dgv_PhieuThu";
            dgv_PhieuThu.ReadOnly = true;
            dgv_PhieuThu.RowHeadersVisible = false;
            dgv_PhieuThu.RowHeadersWidth = 72;
            dgv_PhieuThu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_PhieuThu.Size = new Size(1038, 291);
            dgv_PhieuThu.TabIndex = 0;
            dgv_PhieuThu.CellClick += dgv_PhieuThu_CellClick;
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
            lbl_DanhSachTitle.Margin = new Padding(0, 9, 14, 0);
            lbl_DanhSachTitle.Name = "lbl_DanhSachTitle";
            lbl_DanhSachTitle.Size = new Size(247, 32);
            lbl_DanhSachTitle.TabIndex = 0;
            lbl_DanhSachTitle.Text = "LỊCH SỬ PHIẾU THU:";
            // 
            // txt_TimKiem
            // 
            txt_TimKiem.Font = new Font("Segoe UI", 9.5F);
            txt_TimKiem.Location = new Point(261, 4);
            txt_TimKiem.Margin = new Padding(0, 4, 10, 0);
            txt_TimKiem.Name = "txt_TimKiem";
            txt_TimKiem.PlaceholderText = "Tìm mã phiếu, mã HV, họ tên, mã lớp...";
            txt_TimKiem.Size = new Size(260, 37);
            txt_TimKiem.TabIndex = 1;
            txt_TimKiem.TextChanged += BoLoc_Changed;
            // 
            // cbo_LocTrangThai
            // 
            cbo_LocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cbo_LocTrangThai.Font = new Font("Segoe UI", 9.5F);
            cbo_LocTrangThai.Items.AddRange(new object[] { "-- Tất cả trạng thái --", "Đã hoàn thành", "Đóng một phần" });
            cbo_LocTrangThai.Location = new Point(531, 4);
            cbo_LocTrangThai.Margin = new Padding(0, 4, 14, 0);
            cbo_LocTrangThai.Name = "cbo_LocTrangThai";
            cbo_LocTrangThai.Size = new Size(175, 38);
            cbo_LocTrangThai.TabIndex = 2;
            cbo_LocTrangThai.SelectedIndexChanged += BoLoc_Changed;
            // 
            // lbl_TongSo
            // 
            lbl_TongSo.AutoSize = true;
            lbl_TongSo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lbl_TongSo.ForeColor = Color.FromArgb(16, 137, 62);
            lbl_TongSo.Location = new Point(720, 10);
            lbl_TongSo.Margin = new Padding(0, 10, 0, 0);
            lbl_TongSo.Name = "lbl_TongSo";
            lbl_TongSo.Size = new Size(358, 31);
            lbl_TongSo.TabIndex = 3;
            lbl_TongSo.Text = "Tổng: 0 phiếu | Thực thu: 0 VNĐ";
            // 
            // frm_HocPhi
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1100, 640);
            Controls.Add(pnl_GridWrapper);
            Controls.Add(pnl_TopWrapper);
            Name = "frm_HocPhi";
            Text = "Quản lý Học phí";
            Load += frm_HocPhi_Load;
            pnl_TopWrapper.ResumeLayout(false);
            pnl_FormCard.ResumeLayout(false);
            tlp_Fields.ResumeLayout(false);
            tlp_Fields.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nud_SoTienThu).EndInit();
            flp_Buttons.ResumeLayout(false);
            pnl_GridWrapper.ResumeLayout(false);
            pnl_GridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_PhieuThu).EndInit();
            flp_SearchBar.ResumeLayout(false);
            flp_SearchBar.PerformLayout();
            ResumeLayout(false);
        }
        #region Windows Form Designer generated code


        #endregion
    }
}