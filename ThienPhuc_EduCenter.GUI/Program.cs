using System;
using System.Windows.Forms;
using ThienPhuc_EduCenter.GUI;

namespace ThienPhuc_EduCenter
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frm_DangNhap());
        }
    }
}