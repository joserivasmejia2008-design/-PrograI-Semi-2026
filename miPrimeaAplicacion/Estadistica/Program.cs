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
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Ventana());
        }
    }

    public class Ventana : Form
    {
        readonly TextBox serie = new TextBox();
        readonly ListBox resultados = new ListBox();
        public Ventana()
        {
            Text = "Estadística descriptiva";
            ClientSize = new Size(620, 360);
            StartPosition = FormStartPosition.CenterScreen;
            var titulo = new Label { Text = "Ingrese números separados por comas", AutoSize = true, Location = new Point(24, 24) };
            serie.SetBounds(24, 52, 570, 28);
            var procesar = new Button { Text = "Procesar", Location = new Point(24, 95), Size = new Size(120, 32) };
            var limpiar = new Button { Text = "Limpiar", Location = new Point(154, 95), Size = new Size(120, 32) };
            resultados.SetBounds(24, 145, 570, 185);
            Controls.AddRange(new Control[] { titulo, serie, procesar, limpiar, resultados });
            procesar.Click += (s,e) => Calcular();
            limpiar.Click += (s,e) => { serie.Clear(); resultados.Items.Clear(); serie.Focus(); };
        }
        void Calcular()
        {
            resultados.Items.Clear();
            var partes = serie.Text.Split(',');
            var datos = new double[partes.Length];
            for (int i = 0; i < partes.Length; i++)
                if (!double.TryParse(partes[i].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out datos[i]) || double.IsNaN(datos[i]) || double.IsInfinity(datos[i]))
                { MessageBox.Show("Ingrese números válidos; use punto para decimales."); return; }
            double media = datos.Average();
            double varianza = datos.Select(x => (x-media)*(x-media)).Average();
            resultados.Items.Add("Media: " + media.ToString("G6"));
            resultados.Items.Add("Varianza poblacional: " + varianza.ToString("G6"));
            resultados.Items.Add("Desviación típica: " + Math.Sqrt(varianza).ToString("G6"));
            resultados.Items.Add(datos.All(x => x > 0) ? "Media armónica: " + (datos.Length / datos.Sum(x => 1/x)).ToString("G6") : "Media armónica: requiere números positivos");
        }
    }
}