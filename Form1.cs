using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Practica_4_C__IA_
{
    public partial class Form1 : Form
    {
        TextBox txtNombre, txtApellido, txtTelefono, txtEstatura, txtEdad;
        RadioButton rbHombre, rbMujer;

        public Form1()
        {
            InitializeComponent();
            CrearInterfaz();
        }

        private void CrearInterfaz()
        {
            this.Text = "Formulario Registro";
            this.Size = new Size(600, 600);
            this.BackColor = Color.Crimson;

            Label lblNombre = new Label()
            {
                Text = "NOMBRE:",
                ForeColor = Color.White,
                Location = new Point(70, 40),
                AutoSize = true
            };
            this.Controls.Add(lblNombre);

            txtNombre = new TextBox()
            {
                Location = new Point(180, 35),
                Width = 280
            };
            this.Controls.Add(txtNombre);

            Label lblApellido = new Label()
            {
                Text = "APELLIDO:",
                ForeColor = Color.White,
                Location = new Point(70, 80),
                AutoSize = true
            };
            this.Controls.Add(lblApellido);

            txtApellido = new TextBox()
            {
                Location = new Point(180, 75),
                Width = 280
            };
            this.Controls.Add(txtApellido);

            Label lblTelefono = new Label()
            {
                Text = "TELEFONO:",
                ForeColor = Color.White,
                Location = new Point(70, 120),
                AutoSize = true
            };
            this.Controls.Add(lblTelefono);

            txtTelefono = new TextBox()
            {
                Location = new Point(180, 115),
                Width = 280
            };
            this.Controls.Add(txtTelefono);

            Label lblEstatura = new Label()
            {
                Text = "ESTATURA:",
                ForeColor = Color.White,
                Location = new Point(70, 160),
                AutoSize = true
            };
            this.Controls.Add(lblEstatura);

            txtEstatura = new TextBox()
            {
                Location = new Point(180, 155),
                Width = 100
            };
            this.Controls.Add(txtEstatura);

            Label lblEdad = new Label()
            {
                Text = "EDAD:",
                ForeColor = Color.White,
                Location = new Point(70, 200),
                AutoSize = true
            };
            this.Controls.Add(lblEdad);

            txtEdad = new TextBox()
            {
                Location = new Point(180, 195),
                Width = 100
            };
            this.Controls.Add(txtEdad);

            GroupBox grupoGenero = new GroupBox()
            {
                Text = "GENERO",
                ForeColor = Color.White,
                Location = new Point(70, 240),
                Size = new Size(400, 120)
            };
            this.Controls.Add(grupoGenero);

            rbHombre = new RadioButton()
            {
                Text = "HOMBRE",
                ForeColor = Color.White,
                Location = new Point(60, 50)
            };
            grupoGenero.Controls.Add(rbHombre);

            rbMujer = new RadioButton()
            {
                Text = "MUJER",
                ForeColor = Color.White,
                Location = new Point(220, 50)
            };
            grupoGenero.Controls.Add(rbMujer);

            Button btnGuardar = new Button()
            {
                Text = "GUARDAR",
                Location = new Point(100, 400),
                Size = new Size(140, 50)
            };
            btnGuardar.Click += GuardarDatos;
            this.Controls.Add(btnGuardar);

            Button btnLimpiar = new Button()
            {
                Text = "LIMPIAR",
                Location = new Point(280, 400),
                Size = new Size(140, 50)
            };
            btnLimpiar.Click += LimpiarDatos;
            this.Controls.Add(btnLimpiar);
        }

        private void GuardarDatos(object sender, EventArgs e)
        {
            string genero = "";

            if (rbHombre.Checked) genero = "Hombre";
            else if (rbMujer.Checked) genero = "Mujer";
            else
            {
                MessageBox.Show("Seleccione un genero");
                return;
            }

            if (txtNombre.Text == "" ||
                txtApellido.Text == "" ||
                txtTelefono.Text == "" ||
                txtEstatura.Text == "" ||
                txtEdad.Text == "")
            {
                MessageBox.Show("Complete todos los campos");
                return;
            }

            string datos =
                $"Nombre: {txtNombre.Text}\r\n" +
                $"Apellido: {txtApellido.Text}\r\n" +
                $"Telefono: {txtTelefono.Text}\r\n" +
                $"Estatura: {txtEstatura.Text}\r\n" +
                $"Edad: {txtEdad.Text}\r\n" +
                $"Genero: {genero}\r\n";

            File.AppendAllText("DatosFormulario.txt", datos + "\r\n");

            MessageBox.Show("Datos guardados correctamente");
        }

        private void LimpiarDatos(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            txtEstatura.Clear();
            txtEdad.Clear();
            rbHombre.Checked = false;
            rbMujer.Checked = false;
        }
    }
}
