

using System;
using System.Drawing;
using System.Windows.Forms;
using VinkEdu.Infrastructure.Data;

namespace VinkEdu_JS
{
    public partial class LoginForm : Form
    {
        private readonly VinkEduDbContext _contexto;

        public LoginForm(VinkEduDbContext contexto)
        {
            InitializeComponent();

            _contexto = contexto;

            ConfigurarVentana();
        }

        private void ConfigurarVentana()
        {
            Text = "VinkEdu | Fundación Educar para la Vida";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.Honeydew;

            txtContrasena.UseSystemPasswordChar = true;
        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text;

            if (string.IsNullOrWhiteSpace(usuario) ||
                string.IsNullOrWhiteSpace(contrasena))
            {
                MessageBox.Show("Completa todos los campos.");
                return;
            }

            if (usuario == "admin" && contrasena == "VinkEdu2026*")
            {
                MessageBox.Show("Bienvenido al sistema VinkEdu.");
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.");
                txtContrasena.Clear();
                txtContrasena.Focus();
            }
        }

        private void Form1_Load(object sender, EventArgs e) { }
        private void txtContrasena_TextChanged(object sender, EventArgs e) { }
        private void label1_Click_1(object sender, EventArgs e) { }
        private void lblDescripcion_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }
}
