using System;
using System.Windows.Forms;
using TasitYonetimSistemi;

namespace TasitKontrolSistemiClass
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new AnaForm());
        }
    }
}