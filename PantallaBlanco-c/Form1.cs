using System;
using System.Drawing;
using System.Windows.Forms;

namespace PantallaBlanco_c
{
    public partial class Form1 : Form
    {
        private TextBox txtNombre;
        private Label lblTitulo;
        private Label lblSaludo;

        public Form1()
        {
            InitializeComponent();

            // Configuración general del formulario
            this.Text = "Pantalla Elegante";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.Black;
            this.BackgroundImageLayout = ImageLayout.Stretch;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Size = new Size(600, 400);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Título
            lblTitulo = new Label();
            lblTitulo.Text = "Ingrese su Nombre";
            lblTitulo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point((this.Width - lblTitulo.Width) / 3, 30);
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblTitulo);

            // Caja de texto para el nombre
            txtNombre = new TextBox();
            txtNombre.Font = new Font("Segoe UI", 12, FontStyle.Regular);
            txtNombre.Location = new Point(180, 100);
            txtNombre.Width = 250;
            txtNombre.Text = "";
            txtNombre.BackColor = Color.White;
            txtNombre.ForeColor = Color.Black;
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(txtNombre);

            // Botón Aceptar
            Button btnAceptar = new Button();
            btnAceptar.Text = "Aceptar";
            btnAceptar.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnAceptar.ForeColor = Color.White;
            btnAceptar.BackColor = Color.SeaGreen;
            btnAceptar.FlatStyle = FlatStyle.Flat;
            btnAceptar.FlatAppearance.BorderSize = 0;
            btnAceptar.Size = new Size(120, 40);
            btnAceptar.Location = new Point(150, 170);
            btnAceptar.Click += BtnAceptar_Click;
            this.Controls.Add(btnAceptar);

            // Botón Cancelar
            Button btnCancelar = new Button();
            btnCancelar.Text = "Cancelar";
            btnCancelar.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.BackColor = Color.IndianRed;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Size = new Size(120, 40);
            btnCancelar.Location = new Point(310, 170);
            btnCancelar.Click += BtnCancelar_Click;
            this.Controls.Add(btnCancelar);

            // Label de saludo (se actualizará al dar Aceptar)
            lblSaludo = new Label();
            lblSaludo.Text = "";
            lblSaludo.Font = new Font("Segoe UI", 18, FontStyle.Bold | FontStyle.Italic);
            lblSaludo.ForeColor = Color.LightSkyBlue;
            lblSaludo.AutoSize = true;
            lblSaludo.Location = new Point(200, 250);
            lblSaludo.TextAlign = ContentAlignment.MiddleCenter;
            this.Controls.Add(lblSaludo);
        }

        // Evento botón Aceptar
        private void BtnAceptar_Click(object sender, EventArgs e)
        {
            string nombreIngresado = txtNombre.Text.Trim();

            if (string.IsNullOrEmpty(nombreIngresado))
            {
                MessageBox.Show("Por favor, escribe tu nombre.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                lblSaludo.Text = $"¡Bienvenido, {nombreIngresado}!";
                lblSaludo.Left = (this.ClientSize.Width - lblSaludo.Width) / 2; // Centrar el saludo
            }
        }

        // Evento botón Cancelar
        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("¿Seguro que deseas salir?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
