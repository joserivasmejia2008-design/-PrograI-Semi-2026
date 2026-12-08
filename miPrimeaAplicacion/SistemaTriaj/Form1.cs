using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SistemaTriaje
{
    public partial class Form1 : Form
    {
        private TextBox txtNombre;
        private TextBox txtEdad;
        private ListBox lstPacientes;

        private Button btnPrioridad1;
        private Button btnPrioridad2;
        private Button btnPrioridad3;
        private Button btnAtender;
        private Button btnLimpiar;

        private List<Paciente> pacientes = new List<Paciente>();
        private int contadorLlegada = 0;

        public Form1()
        {
            CrearInterfaz();
        }

        private void CrearInterfaz()
        {
            this.Text = "Sistema de Triaje";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label titulo = new Label();
            titulo.Text = "SISTEMA DE TRIAJE";
            titulo.Font = new Font("Arial", 20, FontStyle.Bold);
            titulo.AutoSize = true;
            titulo.Location = new Point(280, 20);
            this.Controls.Add(titulo);

            Label lblNombre = new Label();
            lblNombre.Text = "Nombre del paciente:";
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(50, 80);
            this.Controls.Add(lblNombre);

            txtNombre = new TextBox();
            txtNombre.Location = new Point(50, 105);
            txtNombre.Size = new Size(300, 25);
            this.Controls.Add(txtNombre);

            Label lblEdad = new Label();
            lblEdad.Text = "Edad:";
            lblEdad.AutoSize = true;
            lblEdad.Location = new Point(380, 80);
            this.Controls.Add(lblEdad);

            txtEdad = new TextBox();
            txtEdad.Location = new Point(380, 105);
            txtEdad.Size = new Size(100, 25);
            this.Controls.Add(txtEdad);

            btnPrioridad1 = new Button();
            btnPrioridad1.Text = "Prioridad 1 - URGENTE";
            btnPrioridad1.Location = new Point(50, 160);
            btnPrioridad1.Size = new Size(200, 45);
            btnPrioridad1.Click += btnPrioridad1_Click;
            this.Controls.Add(btnPrioridad1);

            btnPrioridad2 = new Button();
            btnPrioridad2.Text = "Prioridad 2 - MEDIA";
            btnPrioridad2.Location = new Point(270, 160);
            btnPrioridad2.Size = new Size(200, 45);
            btnPrioridad2.Click += btnPrioridad2_Click;
            this.Controls.Add(btnPrioridad2);

            btnPrioridad3 = new Button();
            btnPrioridad3.Text = "Prioridad 3 - BAJA";
            btnPrioridad3.Location = new Point(490, 160);
            btnPrioridad3.Size = new Size(200, 45);
            btnPrioridad3.Click += btnPrioridad3_Click;
            this.Controls.Add(btnPrioridad3);

            lstPacientes = new ListBox();
            lstPacientes.Location = new Point(50, 240);
            lstPacientes.Size = new Size(640, 180);
            this.Controls.Add(lstPacientes);

            btnAtender = new Button();
            btnAtender.Text = "ATENDER PACIENTE";
            btnAtender.Location = new Point(200, 450);
            btnAtender.Size = new Size(180, 45);
            btnAtender.Click += btnAtender_Click;
            this.Controls.Add(btnAtender);

            btnLimpiar = new Button();
            btnLimpiar.Text = "LIMPIAR";
            btnLimpiar.Location = new Point(400, 450);
            btnLimpiar.Size = new Size(150, 45);
            btnLimpiar.Click += btnLimpiar_Click;
            this.Controls.Add(btnLimpiar);

            txtNombre.Focus();
        }

        private void RegistrarPaciente(int prioridad)
        {
            string nombre = txtNombre.Text.Trim();
            int edad;

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show(
                    "Ingrese el nombre del paciente.",
                    "Datos incompletos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtNombre.Focus();
                return;
            }

            if (!int.TryParse(txtEdad.Text.Trim(), out edad))
            {
                MessageBox.Show(
                    "Ingrese una edad válida.",
                    "Datos incorrectos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtEdad.Focus();
                return;
            }

            if (edad < 0 || edad > 120)
            {
                MessageBox.Show(
                    "La edad debe estar entre 0 y 120 años.",
                    "Edad incorrecta",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtEdad.Focus();
                return;
            }

            contadorLlegada++;

            Paciente nuevoPaciente = new Paciente(
                nombre,
                edad,
                prioridad,
                contadorLlegada);

            pacientes.Add(nuevoPaciente);

            pacientes = pacientes
                .OrderBy(p => p.Prioridad)
                .ThenBy(p => p.OrdenLlegada)
                .ToList();

            MostrarPacientes();

            txtNombre.Clear();
            txtEdad.Clear();
            txtNombre.Focus();
        }

        private void MostrarPacientes()
        {
            lstPacientes.Items.Clear();

            foreach (Paciente paciente in pacientes)
            {
                lstPacientes.Items.Add(paciente.ToString());
            }
        }

        private void btnPrioridad1_Click(object sender, EventArgs e)
        {
            RegistrarPaciente(1);
        }

        private void btnPrioridad2_Click(object sender, EventArgs e)
        {
            RegistrarPaciente(2);
        }

        private void btnPrioridad3_Click(object sender, EventArgs e)
        {
            RegistrarPaciente(3);
        }

        private void btnAtender_Click(object sender, EventArgs e)
        {
            if (pacientes.Count == 0)
            {
                MessageBox.Show(
                    "No hay pacientes en espera.",
                    "Cola vacía",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            Paciente pacienteAtendido = pacientes[0];

            pacientes.RemoveAt(0);

            MostrarPacientes();

            MessageBox.Show(
                "PACIENTE ATENDIDO\n\n" +
                "Nombre: " + pacienteAtendido.Nombre + "\n" +
                "Edad: " + pacienteAtendido.Edad + "\n" +
                "Prioridad: " +
                pacienteAtendido.ObtenerTextoPrioridad(),
                "Atención finalizada",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtEdad.Clear();
            txtNombre.Focus();
        }

        private class Paciente
        {
            public string Nombre { get; set; }
            public int Edad { get; set; }
            public int Prioridad { get; set; }
            public int OrdenLlegada { get; set; }

            public Paciente(
                string nombre,
                int edad,
                int prioridad,
                int ordenLlegada)
            {
                Nombre = nombre;
                Edad = edad;
                Prioridad = prioridad;
                OrdenLlegada = ordenLlegada;
            }

            public string ObtenerTextoPrioridad()
            {
                switch (Prioridad)
                {
                    case 1:
                        return "1 - Alta (Urgente)";

                    case 2:
                        return "2 - Media";

                    case 3:
                        return "3 - Baja";

                    default:
                        return "Desconocida";
                }
            }

            public override string ToString()
            {
                return Nombre +
                       " | Edad: " + Edad +
                       " | Prioridad: " +
                       ObtenerTextoPrioridad();
            }
        }
    }
}