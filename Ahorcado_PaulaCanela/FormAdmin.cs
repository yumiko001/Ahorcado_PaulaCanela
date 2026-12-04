using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Ahorcado_PaulaCanela
{
    public partial class FormAdmin : Form
    {
        private List<Usuario> listaUsuarios = new List<Usuario>();

        public FormAdmin()
        {
            InitializeComponent();
            InitializeComponent();
            CargarCategorias();
            CargarJugadores();
        }

        private void CargarCategorias()
        {
            cmbAdminCategorias.Items.Clear();
            cmbAdminCategorias.Items.AddRange(GestorDatos.ObtenerCategorias().ToArray());
            if (cmbAdminCategorias.Items.Count > 0)
                cmbAdminCategorias.SelectedIndex = 0;
        }

        private void cmbAdminCategorias_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarPalabrasDeCategoria();
        }

        private void CargarPalabrasDeCategoria()
        {
            lstPalabras.Items.Clear();
            if (cmbAdminCategorias.SelectedItem == null) return;

            string cat = cmbAdminCategorias.SelectedItem.ToString();
            XDocument doc = XDocument.Load("palabras.xml");
            var palabras = doc.Descendants("Categoria")
                .Where(c => c.Attribute("nombre")?.Value == cat)
                .Descendants("Palabra")
                .Select(p => $"{p.Value}  —  ({p.Attribute("pista")?.Value})")
                .ToArray();

            lstPalabras.Items.AddRange(palabras);
        }

        private void btnAddCategoria_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNuevaCategoria.Text)) return;
            GestorDatos.AgregarCategoria(txtNuevaCategoria.Text);
            txtNuevaCategoria.Text = "";
            CargarCategorias();
        }



        private void txtEditarPuntos_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnDelCategoria_Click(object sender, EventArgs e)
        {
            if (cmbAdminCategorias.SelectedItem == null) return;
            GestorDatos.EliminarCategoria(cmbAdminCategorias.SelectedItem.ToString());
            CargarCategorias();
            lstPalabras.Items.Clear();
        }

        private void btnAddPalabra_Click(object sender, EventArgs e)
        {
            if (cmbAdminCategorias.SelectedItem == null || string.IsNullOrWhiteSpace(txtNuevaPalabra.Text)) return;
            GestorDatos.AgregarPalabra(cmbAdminCategorias.SelectedItem.ToString(), txtNuevaPalabra.Text, txtNuevaPista.Text);
            txtNuevaPalabra.Text = "";
            txtNuevaPista.Text = "";
            CargarPalabrasDeCategoria();
        }

        private void btnDelPalabra_Click(object sender, EventArgs e)
        {
            if (cmbAdminCategorias.SelectedItem == null || lstPalabras.SelectedItem == null) return;
            string linea = lstPalabras.SelectedItem.ToString();
            string palabra = linea.Split('—')[0].Trim();
            GestorDatos.EliminarPalabra(cmbAdminCategorias.SelectedItem.ToString(), palabra);
            CargarPalabrasDeCategoria();
        }

        //segudna mitad de la ventana

        private void CargarJugadores(string filtro = "")
        {
            listaUsuarios = GestorDatos.ObtenerTodosLosUsuarios();
            var filtrados = listaUsuarios
                .Where(u => u.Nombre.IndexOf(filtro.Trim(), StringComparison.OrdinalIgnoreCase) >= 0)
                .Select(u => new { u.Nombre, u.EsAdmin, u.PuntuacionTotal })
                .ToList();

            dgvJugadores.DataSource = filtrados;
        }

        private void txtBuscarJugador_TextChanged(object sender, EventArgs e)
        {
            CargarJugadores(txtBuscarJugador.Text);
        }

        private void btnGuardarPuntos_Click(object sender, EventArgs e)
        {
            if (dgvJugadores.CurrentRow == null) return;
            string nombre = dgvJugadores.CurrentRow.Cells["Nombre"].Value.ToString();

            if (int.TryParse(txtEditarPuntos.Text, out int nuevosPuntos))
            {
                GestorDatos.ActualizarPuntuacionUsuario(nombre, nuevosPuntos);
                CargarJugadores(txtBuscarJugador.Text);
                txtEditarPuntos.Text = "";
                MessageBox.Show("Puntuación actualizada.");
            }
            else
            {
                MessageBox.Show("Introduce un número válido.");
            }
        }

        private void btnEliminarJugador_Click(object sender, EventArgs e)
        {
            if (dgvJugadores.CurrentRow == null) return;
            string nombre = dgvJugadores.CurrentRow.Cells["Nombre"].Value.ToString();

            if (nombre.Equals("admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("No se puede eliminar al administrador principal.");
                return;
            }


            GestorDatos.EliminarUsuario(nombre);
            CargarJugadores(txtBuscarJugador.Text);
        }
    }
}

