
namespace ThienPhuc_EduCenter.GUI
{
    partial class frm_DangNhap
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
            lbl_TenDangNhap = new Label();
            lbl_MatKhau = new Label();
            txt_TenDangNhap = new TextBox();
            txt_MatKhau = new TextBox();
            btn_DangNhap = new Button();
            btn_Thoat = new Button();
            groupBox1 = new GroupBox();
            lnk_QuenMatKhau = new LinkLabel();
            lbl_NameHT = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lbl_TenDangNhap
            // 
            lbl_TenDangNhap.AutoSize = true;
            lbl_TenDangNhap.Location = new Point(25, 71);
            lbl_TenDangNhap.Margin = new Padding(4, 0, 4, 0);
            lbl_TenDangNhap.Name = "lbl_TenDangNhap";
            lbl_TenDangNhap.Size = new Size(156, 30);
            lbl_TenDangNhap.TabIndex = 0;
            lbl_TenDangNhap.Text = "Tên đăng nhập:";
            // 
            // lbl_MatKhau
            // 
            lbl_MatKhau.AutoSize = true;
            lbl_MatKhau.Location = new Point(76, 145);
            lbl_MatKhau.Margin = new Padding(4, 0, 4, 0);
            lbl_MatKhau.Name = "lbl_MatKhau";
            lbl_MatKhau.Size = new Size(106, 30);
            lbl_MatKhau.TabIndex = 1;
            lbl_MatKhau.Text = "Mật khẩu:";
            // 
            // txt_TenDangNhap
            // 
            txt_TenDangNhap.Location = new Point(192, 71);
            txt_TenDangNhap.Margin = new Padding(4);
            txt_TenDangNhap.Name = "txt_TenDangNhap";
            txt_TenDangNhap.Size = new Size(326, 35);
            txt_TenDangNhap.TabIndex = 2;
            // 
            // txt_MatKhau
            // 
            txt_MatKhau.Location = new Point(192, 145);
            txt_MatKhau.Margin = new Padding(4);
            txt_MatKhau.Name = "txt_MatKhau";
            txt_MatKhau.Size = new Size(326, 35);
            txt_MatKhau.TabIndex = 3;
            // 
            // btn_DangNhap
            // 
            btn_DangNhap.Location = new Point(101, 227);
            btn_DangNhap.Margin = new Padding(4);
            btn_DangNhap.Name = "btn_DangNhap";
            btn_DangNhap.Size = new Size(134, 41);
            btn_DangNhap.TabIndex = 4;
            btn_DangNhap.Text = "Đăng Nhập";
            btn_DangNhap.UseVisualStyleBackColor = true;
            btn_DangNhap.Click += btn_DangNhap_Click;
            // 
            // btn_Thoat
            // 
            btn_Thoat.Location = new Point(317, 227);
            btn_Thoat.Margin = new Padding(4);
            btn_Thoat.Name = "btn_Thoat";
            btn_Thoat.Size = new Size(134, 41);
            btn_Thoat.TabIndex = 5;
            btn_Thoat.Text = "Thoát";
            btn_Thoat.UseVisualStyleBackColor = true;
            btn_Thoat.Click += btn_Thoat_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lnk_QuenMatKhau);
            groupBox1.Controls.Add(btn_Thoat);
            groupBox1.Controls.Add(btn_DangNhap);
            groupBox1.Controls.Add(txt_MatKhau);
            groupBox1.Controls.Add(txt_TenDangNhap);
            groupBox1.Controls.Add(lbl_MatKhau);
            groupBox1.Controls.Add(lbl_TenDangNhap);
            groupBox1.Location = new Point(197, 167);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(556, 318);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin đăng nhập";
            // 
            // lnk_QuenMatKhau
            // 
            lnk_QuenMatKhau.AutoSize = true;
            lnk_QuenMatKhau.Location = new Point(192, 288);
            lnk_QuenMatKhau.Name = "lnk_QuenMatKhau";
            lnk_QuenMatKhau.Size = new Size(166, 30);
            lnk_QuenMatKhau.TabIndex = 5;
            lnk_QuenMatKhau.TabStop = true;
            lnk_QuenMatKhau.Text = "Quên mật khẩu?";
            lnk_QuenMatKhau.LinkClicked += lnk_QuenMatKhau_LinkClicked;
            // 
            // lbl_NameHT
            // 
            lbl_NameHT.FlatStyle = FlatStyle.System;
            lbl_NameHT.Font = new Font("Times New Roman", 16F, FontStyle.Bold, GraphicsUnit.Point, 163);
            lbl_NameHT.Location = new Point(95, 55);
            lbl_NameHT.Margin = new Padding(4, 0, 4, 0);
            lbl_NameHT.Name = "lbl_NameHT";
            lbl_NameHT.Size = new Size(770, 49);
            lbl_NameHT.TabIndex = 4;
            lbl_NameHT.Text = "HỆ THỐNG TRUNG TÂM THIỆN PHÚC";
            lbl_NameHT.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // frm_DangNhap
            // 
            AcceptButton = btn_DangNhap;
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btn_Thoat;
            ClientSize = new Size(960, 540);
            Controls.Add(lbl_NameHT);
            Controls.Add(groupBox1);
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frm_DangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng Nhập";
            FormClosing += frm_DangNhap_FormClosing;
            Load += frm_DangNhap_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lbl_TenDangNhap;
        private Label lbl_MatKhau;
        private TextBox txt_TenDangNhap;
        private TextBox txt_MatKhau;
        private Button btn_DangNhap;
        private Button btn_Thoat;
        private GroupBox groupBox1;
        private Label lbl_NameHT;
        private LinkLabel lnk_QuenMatKhau;
    }
}