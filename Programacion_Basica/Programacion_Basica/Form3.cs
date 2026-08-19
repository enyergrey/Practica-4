using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Programacion_Basica
{
    public partial class Form3 : Form
    {
        private TextBox txtNombre;
        private TextBox txtTelefono;
        private TextBox txtCorreo;
        private Button btnRegistrar;
        private ListBox lstClientes;

        public Form3()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Registro de Clientes";
            this.Width = 420;
            this.Height = 450;
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblNombre = new Label();
            lblNombre.Text = "Nombre:";
            lblNombre.Location = new System.Drawing.Point(20, 20);
            lblNombre.AutoSize = true;

            txtNombre = new TextBox();
            txtNombre.Location = new System.Drawing.Point(20, 45);
            txtNombre.Width = 350;

            Label lblTelefono = new Label();
            lblTelefono.Text = "Telefono (ej. 809-555-1234):";
            lblTelefono.Location = new System.Drawing.Point(20, 80);
            lblTelefono.AutoSize = true;

            txtTelefono = new TextBox();
            txtTelefono.Location = new System.Drawing.Point(20, 105);
            txtTelefono.Width = 350;

            Label lblCorreo = new Label();
            lblCorreo.Text = "Correo electronico:";
            lblCorreo.Location = new System.Drawing.Point(20, 140);
            lblCorreo.AutoSize = true;

            txtCorreo = new TextBox();
            txtCorreo.Location = new System.Drawing.Point(20, 165);
            txtCorreo.Width = 350;

            btnRegistrar = new Button();
            btnRegistrar.Text = "Registrar Cliente";
            btnRegistrar.Location = new System.Drawing.Point(20, 200);
            btnRegistrar.Click += BtnRegistrar_Click;

            Label lblLista = new Label();
            lblLista.Text = "Clientes registrados:";
            lblLista.Location = new System.Drawing.Point(20, 240);
            lblLista.AutoSize = true;

            lstClientes = new ListBox();
            lstClientes.Location = new System.Drawing.Point(20, 265);
            lstClientes.Width = 350;
            lstClientes.Height = 130;

            this.Controls.Add(lblNombre);
            this.Controls.Add(txtNombre);
            this.Controls.Add(lblTelefono);
            this.Controls.Add(txtTelefono);
            this.Controls.Add(lblCorreo);
            this.Controls.Add(txtCorreo);
            this.Controls.Add(btnRegistrar);
            this.Controls.Add(lblLista);
            this.Controls.Add(lstClientes);
        }

        private void BtnRegistrar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            string correo = txtCorreo.Text.Trim();

            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("El nombre es obligatorio.", "Error de validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (!Regex.IsMatch(telefono, @"^\d{3}-\d{3}-\d{4}$"))
            {
                MessageBox.Show("El telefono debe tener el formato 809-555-1234.", "Error de validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return;
            }

            if (!Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Ingrese un correo electronico valido.", "Error de validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCorreo.Focus();
                return;
            }

            lstClientes.Items.Add($"{nombre} | {telefono} | {correo}");

            txtNombre.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtNombre.Focus();
        }
    }
}
