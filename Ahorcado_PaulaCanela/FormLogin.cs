using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ahorcado_PaulaCanela
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            GestorDatos.Inicializar();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            Usuario u = GestorDatos.IniciarSesion(txtUsuario.Text, txtPassword.Text);
            if (u == null)
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Error de acceso");
                return;
            }

            
            Form1 menu = new Form1(u);
            this.Hide();
            menu.ShowDialog();
            this.Show();
            txtPassword.Text = "";
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Escribe un usuario y una contraseña.");
                return;
            }

            if (GestorDatos.RegistrarJugador(txtUsuario.Text, txtPassword.Text))
            {
                MessageBox.Show("¡Registrado! Ya puedes darle a Entrar.");
            }
            else
            {
                MessageBox.Show("Ese nombre de usuario ya existe.");
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
