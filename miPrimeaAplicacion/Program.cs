using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace miPrimeaAplicacion {
    internal static class Program {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main() {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            //Punto 5: el login es el primer formulario; si el acceso es denegado la aplicacion se cierra
            using (login frmLogin = new login())
            {
                if (frmLogin.ShowDialog() != DialogResult.OK) return;
            }
            Application.Run(new Form1());
        }
    }
}
