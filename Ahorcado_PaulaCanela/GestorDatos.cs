using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace Ahorcado_PaulaCanela
{
    public class Usuario
    {
        public string Nombre { get; set; }
        public string Password { get; set; }
        public bool EsAdmin { get; set; }
        public int PuntuacionTotal { get; set; }
    }

    public class PartidaRegistro
    {
        public string Fecha { get; set; }
        public string Categoria { get; set; }
        public int Puntos { get; set; }
    }

    public static class GestorDatos
    {
        private static string rutaUsuarios = "usuarios.xml";
        private static string rutaPalabras = "palabras.xml";

        // Crea el archivo de usuarios con un administrador por defecto si no existe.
        //Usuario: admin, password: 1234
        public static void Inicializar()
        {
            if (!File.Exists(rutaUsuarios))
            {
                XDocument doc = new XDocument(
                    new XElement("Usuarios",
                        new XElement("Usuario",
                            new XAttribute("nombre", "admin"),
                            new XAttribute("password", "1234"), 
                            new XAttribute("esAdmin", "true"),
                            new XAttribute("puntuacionTotal", "0"),
                            new XElement("Partidas")
                        )
                    )
                );
                doc.Save(rutaUsuarios);
            }
        }

        // Valida login y devuelve el Usuario si es correcto, o null si falla
        public static Usuario IniciarSesion(string nombre, string password)
        {
            Inicializar();
            XDocument doc = XDocument.Load(rutaUsuarios);
            var u = doc.Descendants("Usuario")
                .FirstOrDefault(x => x.Attribute("nombre")?.Value.Equals(nombre.Trim(), StringComparison.OrdinalIgnoreCase) == true
                                  && x.Attribute("password")?.Value == password);

            if (u == null) return null;

            return new Usuario
            {
                Nombre = u.Attribute("nombre").Value,
                Password = u.Attribute("password").Value,
                EsAdmin = bool.Parse(u.Attribute("esAdmin")?.Value ?? "false"),
                PuntuacionTotal = int.Parse(u.Attribute("puntuacionTotal")?.Value ?? "0")
            };
        }

        // Registra un jugador nuevo si no existe ya ese nombre
        public static bool RegistrarJugador(string nombre, string password)
        {
            Inicializar();
            XDocument doc = XDocument.Load(rutaUsuarios);
            bool existe = doc.Descendants("Usuario")
                .Any(x => x.Attribute("nombre")?.Value.Equals(nombre.Trim(), StringComparison.OrdinalIgnoreCase) == true);

            if (existe) return false;

            doc.Root.Add(
                new XElement("Usuario",
                    new XAttribute("nombre", nombre.Trim()),
                    new XAttribute("password", password),
                    new XAttribute("esAdmin", "false"),
                    new XAttribute("puntuacionTotal", "0"),
                    new XElement("Partidas")
                )
            );
            doc.Save(rutaUsuarios);
            return true;
        }

        // Cambia la contraseña de un jugador
        public static void CambiarPassword(string nombre, string nuevaPassword)
        {
            XDocument doc = XDocument.Load(rutaUsuarios);
            var u = doc.Descendants("Usuario")
                .FirstOrDefault(x => x.Attribute("nombre")?.Value.Equals(nombre, StringComparison.OrdinalIgnoreCase) == true);

            if (u != null)
            {
                u.SetAttributeValue("password", nuevaPassword);
                doc.Save(rutaUsuarios);
            }
        }

        // Guarda una partida terminada y suma los puntos al total del jugador
        public static void GuardarPartida(string nombre, string categoria, int puntos)
        {
            XDocument doc = XDocument.Load(rutaUsuarios);
            var u = doc.Descendants("Usuario")
                .FirstOrDefault(x => x.Attribute("nombre")?.Value.Equals(nombre, StringComparison.OrdinalIgnoreCase) == true);

            if (u != null)
            {
                int actual = int.Parse(u.Attribute("puntuacionTotal")?.Value ?? "0");
                u.SetAttributeValue("puntuacionTotal", actual + puntos);

                XElement partidas = u.Element("Partidas");
                if (partidas == null)
                {
                    partidas = new XElement("Partidas");
                    u.Add(partidas);
                }

                partidas.Add(new XElement("Partida",
                    new XAttribute("fecha", DateTime.Now.ToString("dd/MM/yyyy HH:mm")),
                    new XAttribute("categoria", categoria),
                    new XAttribute("puntos", puntos)
                ));

                doc.Save(rutaUsuarios);
            }
        }

        // Devuelve el historial de partidas de un jugador concreto
        public static List<PartidaRegistro> ObtenerHistorialJugador(string nombre)
        {
            Inicializar();
            XDocument doc = XDocument.Load(rutaUsuarios);
            var u = doc.Descendants("Usuario")
                .FirstOrDefault(x => x.Attribute("nombre")?.Value.Equals(nombre, StringComparison.OrdinalIgnoreCase) == true);

            if (u == null) return new List<PartidaRegistro>();

            return u.Descendants("Partida")
                .Select(p => new PartidaRegistro
                {
                    Fecha = p.Attribute("fecha")?.Value ?? "",
                    Categoria = p.Attribute("categoria")?.Value ?? "",
                    Puntos = int.Parse(p.Attribute("puntos")?.Value ?? "0")
                })
                .ToList();
        }

        // --- MÉTODOS PARA ADMINISTRACIÓN ---

        public static List<Usuario> ObtenerTodosLosUsuarios()
        {
            Inicializar();
            XDocument doc = XDocument.Load(rutaUsuarios);
            return doc.Descendants("Usuario")
                .Select(u => new Usuario
                {
                    Nombre = u.Attribute("nombre")?.Value ?? "",
                    Password = u.Attribute("password")?.Value ?? "",
                    EsAdmin = bool.Parse(u.Attribute("esAdmin")?.Value ?? "false"),
                    PuntuacionTotal = int.Parse(u.Attribute("puntuacionTotal")?.Value ?? "0")
                })
                .ToList();
        }

        public static void ActualizarPuntuacionUsuario(string nombre, int nuevaPuntuacion)
        {
            XDocument doc = XDocument.Load(rutaUsuarios);
            var u = doc.Descendants("Usuario")
                .FirstOrDefault(x => x.Attribute("nombre")?.Value == nombre);
            if (u != null)
            {
                u.SetAttributeValue("puntuacionTotal", nuevaPuntuacion);
                doc.Save(rutaUsuarios);
            }
        }

        public static void EliminarUsuario(string nombre)
        {
            XDocument doc = XDocument.Load(rutaUsuarios);
            var u = doc.Descendants("Usuario")
                .FirstOrDefault(x => x.Attribute("nombre")?.Value == nombre);
            if (u != null)
            {
                u.Remove();
                doc.Save(rutaUsuarios);
            }
        }

        public static List<string> ObtenerCategorias()
        {
            XDocument doc = XDocument.Load(rutaPalabras);
            return doc.Descendants("Categoria")
                .Select(c => c.Attribute("nombre")?.Value)
                .Where(n => !string.IsNullOrEmpty(n))
                .ToList();
        }

        public static void AgregarCategoria(string nombreCategoria)
        {
            XDocument doc = XDocument.Load(rutaPalabras);
            bool existe = doc.Descendants("Categoria")
                .Any(c => c.Attribute("nombre")?.Value.Equals(nombreCategoria.Trim(), StringComparison.OrdinalIgnoreCase) == true);

            if (!existe)
            {
                doc.Root.Add(new XElement("Categoria", new XAttribute("nombre", nombreCategoria.Trim())));
                doc.Save(rutaPalabras);
            }
        }

        public static void EliminarCategoria(string nombreCategoria)
        {
            XDocument doc = XDocument.Load(rutaPalabras);
            var cat = doc.Descendants("Categoria")
                .FirstOrDefault(c => c.Attribute("nombre")?.Value == nombreCategoria);
            if (cat != null)
            {
                cat.Remove();
                doc.Save(rutaPalabras);
            }
        }

        public static void AgregarPalabra(string nombreCategoria, string palabra, string pista)
        {
            XDocument doc = XDocument.Load(rutaPalabras);
            var cat = doc.Descendants("Categoria")
                .FirstOrDefault(c => c.Attribute("nombre")?.Value == nombreCategoria);

            if (cat != null)
            {
                cat.Add(new XElement("Palabra",
                    new XAttribute("pista", pista.Trim()),
                    palabra.Trim().ToUpper()));
                doc.Save(rutaPalabras);
            }
        }

        public static void EliminarPalabra(string nombreCategoria, string palabra)
        {
            XDocument doc = XDocument.Load(rutaPalabras);
            var p = doc.Descendants("Categoria")
                .Where(c => c.Attribute("nombre")?.Value == nombreCategoria)
                .Descendants("Palabra")
                .FirstOrDefault(x => x.Value.Trim().ToUpper() == palabra.Trim().ToUpper());

            if (p != null)
            {
                p.Remove();
                doc.Save(rutaPalabras);
            }
        }
    }
}