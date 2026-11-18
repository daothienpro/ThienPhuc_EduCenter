using System;
using System.Windows.Forms;

namespace ThienPhuc_EduCenter.GUI
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new frm_Test());
        }
    }
}