using System;
using System.Windows.Forms;
using OOP_Đề6.Data;
using OOP_Đề6.Forms;

namespace OOP_Đề6
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            DatabaseInitializer.KhoiTao();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmMain());
        }
    }
}