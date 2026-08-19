using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Programacion_Basica
{
    public partial class Form4 : Form
    {
        private ComboBox cmbProductos;
        private TextBox txtCantidad;
        private RadioButton rbEfectivo;
        private RadioButton rbTarjeta;
        private Button btnCalcular;
        private Label lblTotal;
        private Dictionary<string, decimal> productos;

        public Form4()
        {
            InitializeComponent();
            CargarProductos();
        }

        private void InitializeComponent()
        {
            this.Text = "Menu del Colmado";
            this.Width = 400;
            this.Height = 340;
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblProducto = new Label();
            lblProducto.Text = "Producto:";
            lblProducto.Location = new System.Drawing.Point(20, 20);
            lblProducto.AutoSize = true;

            cmbProductos = new ComboBox();
            cmbProductos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProductos.Location = new System.Drawing.Point(20, 45);
            cmbProductos.Width = 300;

            Label lblCantidad = new Label();
            lblCantidad.Text = "Cantidad:";
            lblCantidad.Location = new System.Drawing.Point(20, 85);
            lblCantidad.AutoSize = true;

            txtCantidad = new TextBox();
            txtCantidad.Location = new System.Drawing.Point(20, 110);
            txtCantidad.Width = 300;

            Label lblPago = new Label();
            lblPago.Text = "Forma de pago:";
            lblPago.Location = new System.Drawing.Point(20, 150);
            lblPago.AutoSize = true;

            rbEfectivo = new RadioButton();
            rbEfectivo.Text = "Efectivo";
            rbEfectivo.Location = new System.Drawing.Point(20, 175);
            rbEfectivo.Checked = true;
            rbEfectivo.AutoSize = true;

            rbTarjeta = new RadioButton();
            rbTarjeta.Text = "Tarjeta (+5% recargo)";
            rbTarjeta.Location = new System.Drawing.Point(120, 175);
            rbTarjeta.AutoSize = true;

            btnCalcular = new Button();
            btnCalcular.Text = "Calcular Total";
            btnCalcular.Location = new System.Drawing.Point(20, 210);
            btnCalcular.Click += BtnCalcular_Click;

            lblTotal = new Label();
            lblTotal.Text = "Total: RD$0.00";
            lblTotal.Location = new System.Drawing.Point(20, 250);
            lblTotal.AutoSize = true;
            lblTotal.Font = new System.Drawing.Font(lblTotal.Font, System.Drawing.FontStyle.Bold);

            this.Controls.Add(lblProducto);
            this.Controls.Add(cmbProductos);
            this.Controls.Add(lblCantidad);
            this.Controls.Add(txtCantidad);
            this.Controls.Add(lblPago);
            this.Controls.Add(rbEfectivo);
            this.Controls.Add(rbTarjeta);
            this.Controls.Add(btnCalcular);
            this.Controls.Add(lblTotal);
        }

        private void CargarProductos()
        {
            productos = new Dictionary<string, decimal>
            {
                { "Arroz (lb)", 35.00m },
                { "Habichuelas (lb)", 60.00m },
                { "Pollo (lb)", 90.00m },
                { "Leche (carton)", 85.00m },
                { "Refresco (botella)", 75.00m },
                { "Pan (unidad)", 20.00m }
            };

            foreach (var producto in productos)
            {
                cmbProductos.Items.Add(producto.Key);
            }
            cmbProductos.SelectedIndex = 0;
        }

        private void BtnCalcular_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingrese una cantidad valida.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string productoSeleccionado = cmbProductos.SelectedItem.ToString();
            decimal precioUnitario = productos[productoSeleccionado];
            decimal total = precioUnitario * cantidad;

            if (rbTarjeta.Checked)
            {
                total *= 1.05m;
            }

            lblTotal.Text = $"Total: RD${total:F2}";
        }
    }
}
