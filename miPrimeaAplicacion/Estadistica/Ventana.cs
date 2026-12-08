using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
namespace Estadistica {
public partial class Ventana : Form {
 public Ventana(){InitializeComponent();}
 private void Limpiar(object sender, EventArgs e){serie.Clear();resultados.Items.Clear();serie.Focus();}
 private void Procesar(object sender, EventArgs e){Calcular();}
        internal void PruebaBotones()
        {
            serie.Text = "2,4,6";
            procesar.PerformClick();
            if (resultados.Items.Count != 4 || resultados.Items[0].ToString() != "Media: 4")
                throw new InvalidOperationException("Fallo del botón Procesar");
            limpiar.PerformClick();
            if (resultados.Items.Count != 0 || serie.Text.Length != 0)
                throw new InvalidOperationException("Fallo del botón Limpiar");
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