using ThienPhuc_EduCenter.BLL;
using ThienPhuc_EduCenter.DTO;

namespace ThienPhuc_EduCenter.GUI;
public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void button1_Click(object sender, EventArgs e)
    {
        // BƯỚC 1: Tạo dữ liệu giả (Nhập vai người dùng gõ trên Form)
        HocVien hvTest = new HocVien();

        // Lần 1: Cố tình để trống tên để test lớp phòng thủ đầu tiên
        hvTest.TenHocVien = "Thien";
        hvTest.SoDienThoai = "0987654321";

        // BƯỚC 2: Gọi BLL ra xử lý
        HocVienBLL bll = new HocVienBLL();
        string thongBao = bll.KiemTraVaoThemHocVien(hvTest);

        // BƯỚC 3: Hiển thị kết quả
        MessageBox.Show(thongBao, "Kết quả Test BLL");
    }

    private void Form1_Load(object sender, EventArgs e)
    {

    }
}
