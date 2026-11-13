using ThienPhuc_EduCenter.BLL;
using ThienPhuc_EduCenter.DAL;
using ThienPhuc_EduCenter.DTO;

namespace ThienPhuc_EduCenter.GUI;
public partial class frm_Login : Form
{
    public frm_Login()
    {
        InitializeComponent();
    }

    private void button1_Click(object sender, EventArgs e)
    {
        try
        {
            // 1. Gọi ông "Thủ kho" ra
            DataProvider provider = new DataProvider();

            // 2. Viết 1 câu lệnh SQL nháp để đút thẳng vào Database
            // Dùng N'' để viết tiếng Việt có dấu
            string query = "INSERT INTO HocVien(MaHocVien, HoTen, SoDienThoai, TrangThai) " +
                           "VALUES ('HV001', N'Đào Chí Thiện', '0987654321', N'Đang học')";

            // 3. Thực thi câu lệnh
            int soDongThanhCong = provider.ExecuteNonQuery(query);

            // 4. Kiểm tra kết quả
            if (soDongThanhCong > 0)
            {
                MessageBox.Show("Ngon lành! Đã đâm xuyên qua Database và thêm được 1 dòng!", "Thành công");
            }
        }
        catch (Exception ex)
        {
            // Nếu sai chuỗi kết nối hoặc sập DB, nó sẽ báo lỗi đỏ lòm ở đây
            MessageBox.Show("Toang rồi, lỗi: " + ex.Message, "Thất bại");
        }
    }

    private void Form1_Load(object sender, EventArgs e)
    {

    }

    private void frm_Login_FormClosing(object sender, FormClosingEventArgs e)
    {
        DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
        if (result == DialogResult.Cancel)
        {
            e.Cancel = true;
        }
    }

    private void btn_Thoat_Click(object sender, EventArgs e)
    {
            Application.Exit();
    }
}