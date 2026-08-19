using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;

namespace Programacion_Basica
{
    public partial class Form2 : Form
    {
        private ListBox lstEstudiantes;
        private CheckBox chkPresente;
        private Button btnResumen;
        private Label lblTitulo;
        private Dictionary<string, bool> asistencia;

        public Form2()
        {
            InitializeComponent();
            CargarEstudiantes();
        }

        private void InitializeComponent()
        {
            this.Text = "Control de Asistencia";
            this.Width = 400;
            this.Height = 380;
            this.StartPosition = FormStartPosition.CenterScreen;

            lblTitulo = new Label();
            lblTitulo.Text = "Seleccione un estudiante y marque su asistencia:";
            lblTitulo.Location = new System.Drawing.Point(20, 15);
            lblTitulo.AutoSize = true;

            lstEstudiantes = new ListBox();
            lstEstudiantes.Location = new System.Drawing.Point(20, 45);
            lstEstudiantes.Width = 300;
            lstEstudiantes.Height = 180;
            lstEstudiantes.SelectedIndexChanged += LstEstudiantes_SelectedIndexChanged;

            chkPresente = new CheckBox();
            chkPresente.Text = "Presente";
            chkPresente.Location = new System.Drawing.Point(20, 235);
            chkPresente.CheckedChanged += ChkPresente_CheckedChanged;

            btnResumen = new Button();
            btnResumen.Text = "Generar Resumen";
            btnResumen.Location = new System.Drawing.Point(20, 270);
            btnResumen.Click += BtnResumen_Click;

            this.Controls.Add(lblTitulo);
            this.Controls.Add(lstEstudiantes);
            this.Controls.Add(chkPresente);
            this.Controls.Add(btnResumen);
        }

        private void CargarEstudiantes()
        {
            asistencia = new Dictionary<string, bool>();
            string[] estudiantes = {
                "Ana Garcia", "Luis Perez", "Maria Rodriguez",
                "Carlos Sanchez", "Sofia Martinez", "Jose Fernandez"
            };

            foreach (string nombre in estudiantes)
            {
                lstEstudiantes.Items.Add(nombre);
                asistencia[nombre] = false;
            }
        }

        private void LstEstudiantes_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstEstudiantes.SelectedItem == null) return;
            string nombre = lstEstudiantes.SelectedItem.ToString();
            chkPresente.CheckedChanged -= ChkPresente_CheckedChanged;
            chkPresente.Checked = asistencia[nombre];
            chkPresente.CheckedChanged += ChkPresente_CheckedChanged;
        }

        private void ChkPresente_CheckedChanged(object sender, EventArgs e)
        {
            if (lstEstudiantes.SelectedItem == null) return;
            string nombre = lstEstudiantes.SelectedItem.ToString();
            asistencia[nombre] = chkPresente.Checked;
        }

        private void BtnResumen_Click(object sender, EventArgs e)
        {
            StringBuilder resumen = new StringBuilder();
            int presentes = 0;
            int ausentes = 0;

            resumen.AppendLine("Resumen de Asistencia:");
            resumen.AppendLine("------------------------");

            foreach (var par in asistencia)
            {
                string estado = par.Value ? "Presente" : "Ausente";
                resumen.AppendLine($"{par.Key}: {estado}");
                if (par.Value) presentes++; else ausentes++;
            }

            resumen.AppendLine("------------------------");
            resumen.AppendLine($"Total presentes: {presentes}");
            resumen.AppendLine($"Total ausentes: {ausentes}");

            MessageBox.Show(resumen.ToString(), "Resumen de Asistencia", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
