using System;
using System.Windows.Forms;

namespace GestionEmpleados
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmBase());
        }
    }
}
