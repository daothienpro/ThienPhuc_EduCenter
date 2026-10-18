using ThienPhuc_EduCenter.BLL;

namespace ThienPhuc_EduCenter.GUI;
public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void button1_Click(object sender, EventArgs e)
    {
        HocVienBLL test = new HocVienBLL();
        string KQ = test.LayLoiChaoTuBLL();
        MessageBox.Show(KQ);

    }

    private void Form1_Load(object sender, EventArgs e)
    {

    }
}
