namespace ThienPhuc_EduCenter.GUI
{
    partial class frm_DashBoard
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
            tc_DashBoard = new TabControl();
            tb_TrangChu = new TabPage();
            tb_TKB = new TabPage();
            tb_QLHV = new TabPage();
            tb_HocPhi = new TabPage();
            tc_DashBoard.SuspendLayout();
            SuspendLayout();
            // 
            // tc_DashBoard
            // 
            tc_DashBoard.Controls.Add(tb_TrangChu);
            tc_DashBoard.Controls.Add(tb_TKB);
            tc_DashBoard.Controls.Add(tb_QLHV);
            tc_DashBoard.Controls.Add(tb_HocPhi);
            tc_DashBoard.Location = new Point(12, 12);
            tc_DashBoard.Name = "tc_DashBoard";
            tc_DashBoard.SelectedIndex = 0;
            tc_DashBoard.Size = new Size(2008, 1207);
            tc_DashBoard.TabIndex = 0;
            // 
            // tb_TrangChu
            // 
            tb_TrangChu.Location = new Point(4, 34);
            tb_TrangChu.Name = "tb_TrangChu";
            tb_TrangChu.Padding = new Padding(3);
            tb_TrangChu.Size = new Size(2000, 1169);
            tb_TrangChu.TabIndex = 0;
            tb_TrangChu.Text = "Trang Chủ";
            tb_TrangChu.UseVisualStyleBackColor = true;
            // 
            // tb_TKB
            // 
            tb_TKB.Location = new Point(4, 34);
            tb_TKB.Name = "tb_TKB";
            tb_TKB.Padding = new Padding(3);
            tb_TKB.Size = new Size(2000, 1169);
            tb_TKB.TabIndex = 1;
            tb_TKB.Text = "Thời Khóa Biểu";
            tb_TKB.UseVisualStyleBackColor = true;
            // 
            // tb_QLHV
            // 
            tb_QLHV.Location = new Point(4, 34);
            tb_QLHV.Name = "tb_QLHV";
            tb_QLHV.Padding = new Padding(3);
            tb_QLHV.Size = new Size(2000, 1169);
            tb_QLHV.TabIndex = 2;
            tb_QLHV.Text = "Quản Lý Học Viên";
            tb_QLHV.UseVisualStyleBackColor = true;
            // 
            // tb_HocPhi
            // 
            tb_HocPhi.Location = new Point(4, 34);
            tb_HocPhi.Name = "tb_HocPhi";
            tb_HocPhi.Padding = new Padding(3);
            tb_HocPhi.Size = new Size(2000, 1169);
            tb_HocPhi.TabIndex = 3;
            tb_HocPhi.Text = "Quản Lý Học Phí";
            tb_HocPhi.UseVisualStyleBackColor = true;
            // 
            // frm_DashBoard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2032, 1231);
            Controls.Add(tc_DashBoard);
            Name = "frm_DashBoard";
            Text = "Hệ thống Trung Tâm Thiện Phúc";
            tc_DashBoard.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tc_DashBoard;
        private TabPage tb_TrangChu;
        private TabPage tb_TKB;
        private TabPage tb_QLHV;
        private TabPage tb_HocPhi;
    }
}