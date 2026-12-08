using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Estadistica
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (Array.IndexOf(args, "--prueba") >= 0)
            {
                using (var ventana = new Ventana())
                {
                    ventana.Show();
                    ventana.PruebaBotones();
                    ventana.Close();
                }
                return;
            }
            Application.Run(new Ventana());
        }
    }

}
