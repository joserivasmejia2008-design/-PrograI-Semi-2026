using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace BaseAcademica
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
                using (var ventana = new ConsultaAcademica())
                {
                    ventana.Show();
                    ventana.PruebaConsulta();
                    ventana.Close();
                }
                return;
            }
            Application.Run(new ConsultaAcademica());
        }
    }

    public class ConsultaAcademica : Form
    {
        private readonly ComboBox tablas = new ComboBox();
        private readonly DataGridView grid = new DataGridView();
        private readonly DataSet datos = new DataSet();
        public ConsultaAcademica()
        {
            Text = "Consulta académica";
            ClientSize = new Size(850, 480);
            StartPosition = FormStartPosition.CenterScreen;
            tablas.DropDownStyle = ComboBoxStyle.DropDownList;
            tablas.Items.AddRange(new object[] {"alumnos", "materias", "periodos", "docentes", "matriculas"});
            tablas.SetBounds(20,20,200,30);
            var actualizar = new Button { Text = "Consultar" };
            actualizar.SetBounds(235,20,130,30);
            grid.SetBounds(20,65,810,390);
            grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Controls.AddRange(new Control[] { tablas, actualizar, grid });
            tablas.SelectedIndex = 0;
            actualizar.Click += (s,e) => Cargar();
        }
        internal void PruebaConsulta()
        {
            var boton = Controls.OfType<Button>().First();
            foreach (var tabla in tablas.Items)
            {
                tablas.SelectedItem = tabla;
                grid.DataSource = null;
                boton.PerformClick();
                var resultado = grid.DataSource as DataTable;
                if (resultado == null || resultado.TableName != tabla.ToString())
                    throw new InvalidOperationException("Falló la consulta de " + tabla);
            }
        }
        private void Cargar()
        {
            try
            {
                datos.Reset();
                datos.ReadXmlSchema(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"AcademicaDataSet.xsd"));
                string tabla = (string)tablas.SelectedItem;
                if (!datos.Tables.Contains(tabla)) return;
                using (var cn = new SqlConnection(@"Server=(localdb)\MSSQLLocalDB;Database=db_academica;Integrated Security=True"))
                using (var ad = new SqlDataAdapter("SELECT * FROM dbo.[" + tabla + "]", cn))
                    ad.Fill(datos,tabla);
                grid.DataSource = datos.Tables[tabla];
            }
            catch (Exception ex) { MessageBox.Show(ex.Message,"Error al consultar"); }
        }
    }
}