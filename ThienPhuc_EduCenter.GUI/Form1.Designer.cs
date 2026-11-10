namespace ThienPhuc_EduCenter.GUI;

partial class frm_Login
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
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
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lbl_NameHT = new Label();
        groupBox1 = new GroupBox();
        btn_Thoat = new Button();
        btn_DangNhap = new Button();
        txt_MatKhau = new TextBox();
        txt_TenDangNhap = new TextBox();
        lbl_MatKhau = new Label();
        lbl_TenDangNhap = new Label();
        contextMenuStrip1 = new ContextMenuStrip(components);
        groupBox1.SuspendLayout();
        SuspendLayout();
        // 
        // lbl_NameHT
        // 
        lbl_NameHT.FlatStyle = FlatStyle.System;
        lbl_NameHT.Font = new Font("Times New Roman", 16F, FontStyle.Bold, GraphicsUnit.Point, 163);
        lbl_NameHT.Location = new Point(94, 44);
        lbl_NameHT.Name = "lbl_NameHT";
        lbl_NameHT.Size = new Size(642, 41);
        lbl_NameHT.TabIndex = 2;
        lbl_NameHT.Text = "HỆ THỐNG TRUNG TÂM THIỆN PHÚC";
        lbl_NameHT.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // groupBox1
        // 
        groupBox1.Controls.Add(btn_Thoat);
        groupBox1.Controls.Add(btn_DangNhap);
        groupBox1.Controls.Add(txt_MatKhau);
        groupBox1.Controls.Add(txt_TenDangNhap);
        groupBox1.Controls.Add(lbl_MatKhau);
        groupBox1.Controls.Add(lbl_TenDangNhap);
        groupBox1.Location = new Point(179, 137);
        groupBox1.Name = "groupBox1";
        groupBox1.Size = new Size(463, 265);
        groupBox1.TabIndex = 0;
        groupBox1.TabStop = false;
        groupBox1.Text = "Thông tin đăng nhập";
        // 
        // btn_Thoat
        // 
        btn_Thoat.Location = new Point(264, 189);
        btn_Thoat.Name = "btn_Thoat";
        btn_Thoat.Size = new Size(112, 34);
        btn_Thoat.TabIndex = 5;
        btn_Thoat.Text = "Thoát";
        btn_Thoat.UseVisualStyleBackColor = true;
        btn_Thoat.Click += btn_Thoat_Click;
        // 
        // btn_DangNhap
        // 
        btn_DangNhap.Location = new Point(84, 189);
        btn_DangNhap.Name = "btn_DangNhap";
        btn_DangNhap.Size = new Size(112, 34);
        btn_DangNhap.TabIndex = 4;
        btn_DangNhap.Text = "Đăng Nhập";
        btn_DangNhap.UseVisualStyleBackColor = true;
        // 
        // txt_MatKhau
        // 
        txt_MatKhau.Location = new Point(160, 121);
        txt_MatKhau.Name = "txt_MatKhau";
        txt_MatKhau.Size = new Size(272, 31);
        txt_MatKhau.TabIndex = 3;
        // 
        // txt_TenDangNhap
        // 
        txt_TenDangNhap.Location = new Point(160, 59);
        txt_TenDangNhap.Name = "txt_TenDangNhap";
        txt_TenDangNhap.Size = new Size(272, 31);
        txt_TenDangNhap.TabIndex = 2;
        // 
        // lbl_MatKhau
        // 
        lbl_MatKhau.AutoSize = true;
        lbl_MatKhau.Location = new Point(63, 121);
        lbl_MatKhau.Name = "lbl_MatKhau";
        lbl_MatKhau.Size = new Size(90, 25);
        lbl_MatKhau.TabIndex = 1;
        lbl_MatKhau.Text = "Mật khẩu:";
        // 
        // lbl_TenDangNhap
        // 
        lbl_TenDangNhap.AutoSize = true;
        lbl_TenDangNhap.Location = new Point(21, 59);
        lbl_TenDangNhap.Name = "lbl_TenDangNhap";
        lbl_TenDangNhap.Size = new Size(133, 25);
        lbl_TenDangNhap.TabIndex = 0;
        lbl_TenDangNhap.Text = "Tên đăng nhập:";
        // 
        // contextMenuStrip1
        // 
        contextMenuStrip1.ImageScalingSize = new Size(24, 24);
        contextMenuStrip1.Name = "contextMenuStrip1";
        contextMenuStrip1.Size = new Size(61, 4);
        // 
        // frm_Login
        // 
        AutoScaleDimensions = new SizeF(10F, 25F);
        AutoScaleMode = AutoScaleMode.Font;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        ClientSize = new Size(845, 467);
        Controls.Add(lbl_NameHT);
        Controls.Add(groupBox1);
        Margin = new Padding(2);
        MaximizeBox = false;
        MdiChildrenMinimizedAnchorBottom = false;
        MinimizeBox = false;
        Name = "frm_Login";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Đăng Nhập";
        FormClosing += frm_Login_FormClosing;
        Load += Form1_Load;
        groupBox1.ResumeLayout(false);
        groupBox1.PerformLayout();
        ResumeLayout(false);
    }

    #endregion
    private Label lbl_NameHT;
    private GroupBox groupBox1;
    private Button btn_Thoat;
    private Button btn_DangNhap;
    private TextBox txt_MatKhau;
    private TextBox txt_TenDangNhap;
    private Label lbl_MatKhau;
    private Label lbl_TenDangNhap;
    private ContextMenuStrip contextMenuStrip1;
}
