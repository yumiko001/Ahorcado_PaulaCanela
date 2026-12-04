using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Ahorcado_PaulaCanela
{
    public partial class Form1 : Form
    {
        private Usuario usuarioActual;

        public Form1() : this(new Usuario { Nombre = "Jugador 1", EsAdmin = false })
        {
        }

        public Form1(Usuario u)
        {
            InitializeComponent();
            usuarioActual = u;

            // Rellena el nombre automáticamente y bloquea la escritura
            txtJugador.Text = usuarioActual.Nombre;
            txtJugador.ReadOnly = true;

            // El botón de Admin solo aparece si es administrador
            btnAdmin.Visible = usuarioActual.EsAdmin;

            RecargarCategorias();

        }

        private void RecargarCategorias()
        {
            cmbCategorias.Items.Clear();
            cmbCategorias.Items.AddRange(GestorDatos.ObtenerCategorias().ToArray());
            if (cmbCategorias.Items.Count > 0)
                cmbCategorias.SelectedIndex = 0;
        }

        private void txtJugador_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnJugar_Click(object sender, EventArgs e)
        {
            
            
            if (cmbCategorias.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una categoría primero.");
                return;
            }

            string categoriaElegida = cmbCategorias.SelectedItem.ToString().Trim();
            string dificultadElegida = cmbDificultad.SelectedItem != null ? cmbDificultad.SelectedItem.ToString().Trim() : "Normal";

            Juego juegoahorcado = new Juego(categoriaElegida, usuarioActual.Nombre, dificultadElegida);

            if (!juegoahorcado.TienePalabras()) return;

            this.Hide();
            juegoahorcado.ShowDialog();
            this.Show();

            // Actualiza los datos del usuario por si sumó puntos
            usuarioActual = GestorDatos.IniciarSesion(usuarioActual.Nombre, usuarioActual.Password);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnPerfil_Click(object sender, EventArgs e)
        {
            FormPerfil perfil = new FormPerfil(usuarioActual);
            perfil.ShowDialog();
            usuarioActual = GestorDatos.IniciarSesion(usuarioActual.Nombre, usuarioActual.Password);
        }

        private void btnAdmin_Click(object sender, EventArgs e)
        {
            FormAdmin admin = new FormAdmin();
            admin.ShowDialog();
            RecargarCategorias();
        }
    }
}
