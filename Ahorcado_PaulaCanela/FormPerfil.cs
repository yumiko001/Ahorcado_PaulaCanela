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
    public partial class FormPerfil : Form
    {

        private Usuario usuario;
        public FormPerfil(Usuario u)
        {
            InitializeComponent();
            usuario = u;

            lblNombrePerfil.Text = $"Perfil de {usuario.Nombre}  |  Puntos totales: {usuario.PuntuacionTotal}";
            dgvPartidasJugador.DataSource = GestorDatos.ObtenerHistorialJugador(usuario.Nombre);
        }

        private void btnCambiarPass_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNuevaPass.Text))
            {
                MessageBox.Show("Escribe una contraseña nueva.");
                return;
            }

            GestorDatos.CambiarPassword(usuario.Nombre, txtNuevaPass.Text.Trim());
            usuario.Password = txtNuevaPass.Text.Trim();
            txtNuevaPass.Text = "";
            MessageBox.Show("Contraseña actualizada correctamente.");
        }
    }
}
