using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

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

    public class PalabraInfo
    {
        public string Texto { get; set; }
        public string Pista { get; set; }
    }

    public static class GestorDatos
    {
        private static string cadenaConexion =
            ConfigurationManager.ConnectionStrings["ConexionAhorcado"].ConnectionString;

        // Comprueba que el usuario admin existe en la BD; si no, lo crea
        public static void Inicializar()
        {
            string sql = @"
                IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE Nombre = 'admin')
                INSERT INTO Usuarios (Nombre, Password, EsAdmin, PuntuacionTotal)
                VALUES ('admin', '1234', 1, 0);";

            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Valida login y devuelve el Usuario si es correcto, o null si falla
        public static Usuario IniciarSesion(string nombre, string password)
        {
            Inicializar();
            string sql = "SELECT Nombre, Password, EsAdmin, PuntuacionTotal FROM Usuarios WHERE Nombre = @nombre";

            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@nombre", nombre.Trim());
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string passBD = reader.GetString(1);
                        // Comparación exacta para que distinga mayúsculas/minúsculas en la contraseña
                        if (passBD != password) return null;

                        return new Usuario
                        {
                            Nombre = reader.GetString(0),
                            Password = passBD,
                            EsAdmin = reader.GetBoolean(2),
                            PuntuacionTotal = reader.GetInt32(3)
                        };
                    }
                }
            }
            return null;
        }

        // Registra un jugador nuevo si no existe ya ese nombre
        public static bool RegistrarJugador(string nombre, string password)
        {
            Inicializar();
            string sqlCheck = "SELECT COUNT(*) FROM Usuarios WHERE Nombre = @nombre";
            string sqlInsert = @"
                INSERT INTO Usuarios (Nombre, Password, EsAdmin, PuntuacionTotal)
                VALUES (@nombre, @password, 0, 0)";

            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();

                using (SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn))
                {
                    cmdCheck.Parameters.AddWithValue("@nombre", nombre.Trim());
                    int existe = (int)cmdCheck.ExecuteScalar();
                    if (existe > 0) return false;
                }

                using (SqlCommand cmdInsert = new SqlCommand(sqlInsert, conn))
                {
                    cmdInsert.Parameters.AddWithValue("@nombre", nombre.Trim());
                    cmdInsert.Parameters.AddWithValue("@password", password);
                    cmdInsert.ExecuteNonQuery();
                }
            }
            return true;
        }

        // Cambia la contraseña de un jugador
        public static void CambiarPassword(string nombre, string nuevaPassword)
        {
            string sql = "UPDATE Usuarios SET Password = @password WHERE Nombre = @nombre";

            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@password", nuevaPassword);
                cmd.Parameters.AddWithValue("@nombre", nombre.Trim());
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Guarda una partida terminada y suma los puntos al total del jugador
        public static void GuardarPartida(string nombre, string categoria, int puntos)
        {
            string sqlUpdate = "UPDATE Usuarios SET PuntuacionTotal = PuntuacionTotal + @puntos WHERE Nombre = @nombre";
            string sqlInsert = @"
                INSERT INTO Partidas (IdUsuario, Fecha, Categoria, Puntos)
                SELECT IdUsuario, GETDATE(), @categoria, @puntos
                FROM Usuarios WHERE Nombre = @nombre";

            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            {
                conn.Open();

                using (SqlCommand cmdUpdate = new SqlCommand(sqlUpdate, conn))
                {
                    cmdUpdate.Parameters.AddWithValue("@puntos", puntos);
                    cmdUpdate.Parameters.AddWithValue("@nombre", nombre.Trim());
                    cmdUpdate.ExecuteNonQuery();
                }

                using (SqlCommand cmdInsert = new SqlCommand(sqlInsert, conn))
                {
                    cmdInsert.Parameters.AddWithValue("@categoria", categoria);
                    cmdInsert.Parameters.AddWithValue("@puntos", puntos);
                    cmdInsert.Parameters.AddWithValue("@nombre", nombre.Trim());
                    cmdInsert.ExecuteNonQuery();
                }
            }
        }

        // Devuelve el historial de partidas de un jugador concreto
        public static List<PartidaRegistro> ObtenerHistorialJugador(string nombre)
        {
            Inicializar();
            var historial = new List<PartidaRegistro>();
            string sql = @"
                SELECT p.Fecha, p.Categoria, p.Puntos
                FROM Partidas p
                INNER JOIN Usuarios u ON p.IdUsuario = u.IdUsuario
                WHERE u.Nombre = @nombre
                ORDER BY p.Fecha DESC";

            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@nombre", nombre.Trim());
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        historial.Add(new PartidaRegistro
                        {
                            Fecha = reader.GetDateTime(0).ToString("dd/MM/yyyy HH:mm"),
                            Categoria = reader.GetString(1),
                            Puntos = reader.GetInt32(2)
                        });
                    }
                }
            }
            return historial;
        }

        //administracion

        public static List<Usuario> ObtenerTodosLosUsuarios()
        {
            Inicializar();
            var usuarios = new List<Usuario>();
            string sql = "SELECT Nombre, Password, EsAdmin, PuntuacionTotal FROM Usuarios";

            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        usuarios.Add(new Usuario
                        {
                            Nombre = reader.GetString(0),
                            Password = reader.GetString(1),
                            EsAdmin = reader.GetBoolean(2),
                            PuntuacionTotal = reader.GetInt32(3)
                        });
                    }
                }
            }
            return usuarios;
        }

        public static void ActualizarPuntuacionUsuario(string nombre, int nuevaPuntuacion)
        {
            string sql = "UPDATE Usuarios SET PuntuacionTotal = @puntos WHERE Nombre = @nombre";

            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@puntos", nuevaPuntuacion);
                cmd.Parameters.AddWithValue("@nombre", nombre);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void EliminarUsuario(string nombre)
        {
            string sql = "DELETE FROM Usuarios WHERE Nombre = @nombre";

            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@nombre", nombre);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static List<string> ObtenerCategorias()
        {
            var categorias = new List<string>();
            string sql = "SELECT Nombre FROM Categorias ORDER BY Nombre";

            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categorias.Add(reader.GetString(0));
                    }
                }
            }
            return categorias;
        }

        public static List<PalabraInfo> ObtenerPalabrasPorCategoria(string nombreCategoria)
        {
            var palabras = new List<PalabraInfo>();
            string sql = @"
                SELECT p.Texto, p.Pista
                FROM Palabras p
                INNER JOIN Categorias c ON p.IdCategoria = c.IdCategoria
                WHERE c.Nombre = @categoria";

            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@categoria", nombreCategoria);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        palabras.Add(new PalabraInfo
                        {
                            Texto = reader.GetString(0),
                            Pista = reader.GetString(1)
                        });
                    }
                }
            }
            return palabras;
        }

        public static void AgregarCategoria(string nombreCategoria)
        {
            string sql = @"
                IF NOT EXISTS (SELECT 1 FROM Categorias WHERE Nombre = @nombre)
                INSERT INTO Categorias (Nombre) VALUES (@nombre)";

            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@nombre", nombreCategoria.Trim());
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void EliminarCategoria(string nombreCategoria)
        {
            string sql = "DELETE FROM Categorias WHERE Nombre = @nombre";

            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@nombre", nombreCategoria);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void AgregarPalabra(string nombreCategoria, string palabra, string pista)
        {
            string sql = @"
                INSERT INTO Palabras (IdCategoria, Texto, Pista)
                SELECT IdCategoria, @texto, @pista
                FROM Categorias WHERE Nombre = @categoria";

            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@categoria", nombreCategoria);
                cmd.Parameters.AddWithValue("@texto", palabra.Trim().ToUpper());
                cmd.Parameters.AddWithValue("@pista", pista.Trim());
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static void EliminarPalabra(string nombreCategoria, string palabra)
        {
            string sql = @"
                DELETE p
                FROM Palabras p
                INNER JOIN Categorias c ON p.IdCategoria = c.IdCategoria
                WHERE c.Nombre = @categoria AND p.Texto = @texto";

            using (SqlConnection conn = new SqlConnection(cadenaConexion))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@categoria", nombreCategoria);
                cmd.Parameters.AddWithValue("@texto", palabra.Trim().ToUpper());
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}