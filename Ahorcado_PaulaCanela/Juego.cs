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
    public partial class Juego : Form
    {
        // Clase auxiliar para guardar palabra + pista del XM
        private class PalabraInfo
        {
            public string Texto { get; set; }
            public string Pista { get; set; }
        } 

        // variables para guardar la categoria, las palabras del xml y el generador aleatorio
        private string categoria;
        private string jugador;
        private string dificultad;
        private List<PalabraInfo> palabrasCategoria = new List<PalabraInfo>();
        private Random random = new Random();


        // variables de la partida actual
        private string palabraSecreta = "";
        private string pistaActual = "";
        private char[] progresoPalabra;
        private int errores = 0;
        private int puntuacion = 0;
        private int ronda = 1;
        private const int MAX_RONDAS = 5;
        private bool juegoActivo = false;


        // arrays y listas para controlar las imagenes del ahorcado y las teclas del abecedario
        private PictureBox[] imagenesAhorcado;
        private List<Control> controlesLetras = new List<Control>();


        // comprueba si se ha cargado alguna palabra antes de abrir esta ventana
        public bool TienePalabras()
        {
            return palabrasCategoria.Count > 0;
        }
        public Juego() : this("Ciudades", "Jugador 1", "Normal")
        {
        }



        // constructor principal que recibe la categoria y el nombre desde el inicio
        public Juego(string categoriaSeleccionada, string nombreJugador, string dificultadSeleccionada)
        {
            InitializeComponent();
            categoria = categoriaSeleccionada;
            jugador = nombreJugador;
            dificultad = dificultadSeleccionada;

            // guardo los 6 picturebox de los fallos en un array para ir mostrandolos en orden
            imagenesAhorcado = new PictureBox[]
            {pbFallo1, pbFallo2, pbFallo3, pbFallo4, pbFallo5, pbFallo6};

            lblCategoria.Text = $"Categoría: {categoria} ({dificultadSeleccionada})";
            lblJugador.Text = "Jugador: " + nombreJugador;

            PrepararTeclado(this);
            CargarPalabrasCategoria();
            IniciarNuevaPartida(false);
        }

        // recorre los controles del formulario y asigna el evento click a las teclas usando su tag
        private void PrepararTeclado(Control contenedor)
        {
            foreach (Control c in contenedor.Controls)
            {
                if (c.Tag != null && c.Tag.ToString().Trim().Length == 1)
                {
                    c.Click += Letra_Click;
                    c.Cursor = Cursors.Hand;
                    controlesLetras.Add(c);
                }

                if (c.HasChildren)
                {
                    PrepararTeclado(c);
                }
            }
        }


        // quita tildes y espacios para comparar bien las categorias con el xml, anteriormente me daba fallos
        private string LimpiarTexto(string texto)
        {
            if (texto == null) return "";
            return texto.Trim().ToLower()
                .Replace("á", "a")
                .Replace("é", "e")
                .Replace("í", "i")
                .Replace("ó", "o")
                .Replace("ú", "u");
        }


        // lee el fichero palabras.xml y guarda las palabras de la categoria elegida
        private void CargarPalabrasCategoria()
        {
            try
            {
                XDocument doc = XDocument.Load("palabras.xml");
                string catBuscada = LimpiarTexto(categoria);

                palabrasCategoria = doc.Descendants("Categoria")
                    .Where(c => LimpiarTexto(c.Attribute("nombre")?.Value) == catBuscada)
                    .Descendants("Palabra")
                    .Select(p => new PalabraInfo
                    {
                        Texto = p.Value.Trim().ToUpper(),
                        Pista = p.Attribute("pista")?.Value ?? "No hay una pista disponible."
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo cargar palabras.xml: " + ex.Message);
            }
        }

        private void IniciarNuevaPartida(bool siguienteRonda)
        {
            if(palabrasCategoria.Count == 0)
    {
                MessageBox.Show("No hay palabras cargadas para esta categoría.");
                return;
            }

            // si pasa de ronda y llega al maximo, reinicia el contador y la puntuacion
            if (siguienteRonda)
            {
                ronda++;
                if (ronda > MAX_RONDAS)
                {
                    MessageBox.Show($"¡Has completado las {MAX_RONDAS} rondas!\nPuntuación final: {puntuacion}");
                    ronda = 1;
                    puntuacion = 0;
                }
            }

            // elige una palabra al azar y crea los guiones bajos segun su longitud
            PalabraInfo palabraSeleccionada = palabrasCategoria[random.Next(palabrasCategoria.Count)];
            palabraSecreta = palabraSeleccionada.Texto;
            pistaActual = palabraSeleccionada.Pista;
            lblPista.Text = "Pista: pulsa el botón";
            progresoPalabra = new string('_', palabraSecreta.Length).ToCharArray();
            errores = 0;
            juegoActivo = true;

            // bucle que oculta las imagenes del ahorcado
            foreach (PictureBox pb in imagenesAhorcado)
            {
                pb.Visible = false;
            }

            // vuelve a activar todas las teclas del teclado
            foreach (Control tecla in controlesLetras)
            {
                tecla.Enabled = true;
                tecla.BackColor = Color.Transparent;
            }

            // en modo facil regala la primera letra descubierta y la marca en verde
            if (LimpiarTexto(dificultad) == "facil" && palabraSecreta.Length > 0)
            {
                char letraRegalo = palabraSecreta[0];
                for (int i = 0; i < palabraSecreta.Length; i++)
                {
                    if (palabraSecreta[i] == letraRegalo)
                        progresoPalabra[i] = letraRegalo;
                }

                Control btnRegalo = controlesLetras.FirstOrDefault(b => b.Tag.ToString().Trim().ToUpper()[0] == letraRegalo);
                if (btnRegalo != null)
                {
                    btnRegalo.Enabled = false;
                    btnRegalo.BackColor = Color.LightGreen;
                }
            }

            txtResolver.Text = "";
            txtResolver.Enabled = true;
            btnResolver.Enabled = true;
            btnPista.Enabled = true;

            ActualizarInterfaz();
        }


        private void btnNuevaPartida_Click(object sender, EventArgs e)
        {
            IniciarNuevaPartida(true);
        }

        private void btnResolver_Click(object sender, EventArgs e)
        {
            if (!juegoActivo || string.IsNullOrWhiteSpace(txtResolver.Text)) return;

            string intento = txtResolver.Text.Trim().ToUpper();

            if (intento == palabraSecreta)
            {
                progresoPalabra = palabraSecreta.ToCharArray();
                ActualizarInterfaz();
                FinalizarPartida(true);
            }
            else
            {
                // si falla al resolver se muestran todas las fotos del ahorcado y pierde la ronda
                foreach (PictureBox pb in imagenesAhorcado)
                {
                    pb.Visible = true;
                    pb.BringToFront();
                }
                errores = imagenesAhorcado.Length;
                ActualizarInterfaz();
                FinalizarPartida(false);
            }

        }


        //evento que salta al pulsar cualquiera de las letras del abecedario
        private void Letra_Click(object sender, EventArgs e)
        {
            int multiplicador = (dificultad == "dificil") ? 2 : 1;
            int incrementoFallo = (dificultad == "dificil") ? 2 : 1;

            if (!juegoActivo) return;

            Control tecla = (Control)sender;
            char letra = tecla.Tag.ToString().Trim().ToUpper()[0];

            tecla.Enabled = false;

            if (palabraSecreta.Contains(letra))
            {
                tecla.BackColor = Color.LightGreen;
                puntuacion += 2;

                for (int i = 0; i < palabraSecreta.Length; i++)
                {
                    if (palabraSecreta[i] == letra)
                        progresoPalabra[i] = letra;
                }

                ActualizarInterfaz();

                if (!progresoPalabra.Contains('_'))
                {
                    FinalizarPartida(true);
                }
            }
            else
            {
                tecla.BackColor = Color.IndianRed;
                puntuacion -= 1;
                errores++;

                if (errores <= imagenesAhorcado.Length)
                {
                    imagenesAhorcado[errores - 1].Visible = true;
                    imagenesAhorcado[errores - 1].BringToFront();
                }

                ActualizarInterfaz();

                if (errores >= imagenesAhorcado.Length)
                {
                    FinalizarPartida(false);
                }
            }
        }

        private void FinalizarPartida(bool ganada)
        {
            juegoActivo = false;
            txtResolver.Enabled = false;
            btnResolver.Enabled = false;
            btnPista.Enabled = false;

            int multiplicador = (dificultad == "dificil") ? 2 : 1;
            int incrementoFallo = (dificultad == "dificil") ? 2 : 1;

            foreach (Control tecla in controlesLetras)
            {
                tecla.Enabled = false;
            }

            if (ganada)
            {
                puntuacion += 10;
                ActualizarInterfaz();
                // Guarda la partida y suma los puntos al perfil del jugador
                GestorDatos.GuardarPartida(jugador, categoria, puntuacion);
                MessageBox.Show($"¡Has acertado! La palabra era {palabraSecreta}.", "Victoria");
            }
            else
            {
                puntuacion -= 5;
                ActualizarInterfaz();
                // Guarda la partida aunque haya perdido
                GestorDatos.GuardarPartida(jugador, categoria, puntuacion);
                MessageBox.Show($"Has perdido esta ronda. La palabra era {palabraSecreta}.", "Derrota");
            }
        }

        private void ActualizarInterfaz()
        {
            lblPalabra.Text = string.Join(" ", progresoPalabra);
            lblErrores.Text = $"Errores: {errores}";
            lblPuntuacion.Text = $"Puntuación: {puntuacion}";
            lblRonda.Text = $"Ronda: {ronda} / {MAX_RONDAS}";
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void btnPista_Click(object sender, EventArgs e)
        {
            if (juegoActivo)
            {
                lblPista.Visible = true;
                lblPista.Text = "Pista: " + pistaActual;
            }
        }

        private void lblPista_Click(object sender, EventArgs e)
        {

        }
    }
}
