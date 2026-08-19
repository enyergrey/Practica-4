using System;
using System.Drawing;
using System.Windows.Forms;

namespace Programacion_Basica
{
    public partial class Form1 : Form
    {
        private ComboBox cmbTipo;
        private TextBox txtValor;
        private Button btnConvertir;
        private Label lblResultado;
        private Label lblTitulo;
        private Label lblValor;

        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Conversor de Unidades";
            this.Width = 400;
            this.Height = 280;
            this.StartPosition = FormStartPosition.CenterScreen;

            lblTitulo = new Label();
            lblTitulo.Text = "Seleccione el tipo de conversion:";
            lblTitulo.Location = new Point(20, 20);
            lblTitulo.AutoSize = true;

            cmbTipo = new ComboBox();
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.Location = new Point(20, 45);
            cmbTipo.Width = 300;
            cmbTipo.Items.AddRange(new string[] {
                "Kilometros a Millas",
                "Millas a Kilometros",
                "Celsius a Fahrenheit",
                "Fahrenheit a Celsius"
            });
            cmbTipo.SelectedIndex = 0;

            lblValor = new Label();
            lblValor.Text = "Valor a convertir:";
            lblValor.Location = new Point(20, 85);
            lblValor.AutoSize = true;

            txtValor = new TextBox();
            txtValor.Location = new Point(20, 110);
            txtValor.Width = 300;

            btnConvertir = new Button();
            btnConvertir.Text = "Convertir";
            btnConvertir.Location = new Point(20, 145);
            btnConvertir.Click += BtnConvertir_Click;

            lblResultado = new Label();
            lblResultado.Text = "Resultado: ";
            lblResultado.Location = new Point(20, 185);
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font(lblResultado.Font, FontStyle.Bold);

            this.Controls.Add(lblTitulo);
            this.Controls.Add(cmbTipo);
            this.Controls.Add(lblValor);
            this.Controls.Add(txtValor);
            this.Controls.Add(btnConvertir);
            this.Controls.Add(lblResultado);
        }

        private void BtnConvertir_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtValor.Text, out double valor))
            {
                MessageBox.Show("Por favor ingrese un valor numerico valido.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double resultado = 0;
            string unidad = "";

            switch (cmbTipo.SelectedItem.ToString())
            {
                case "Kilometros a Millas":
                    resultado = valor * 0.621371;
                    unidad = "millas";
                    break;
                case "Millas a Kilometros":
                    resultado = valor * 1.60934;
                    unidad = "km";
                    break;
                case "Celsius a Fahrenheit":
                    resultado = (valor * 9 / 5) + 32;
                    unidad = "grados F";
                    break;
                case "Fahrenheit a Celsius":
                    resultado = (valor - 32) * 5 / 9;
                    unidad = "grados C";
                    break;
            }

            lblResultado.Text = $"Resultado: {resultado:F2} {unidad}";
        }
    }
}