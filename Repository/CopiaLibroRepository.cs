using Model;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace Repository
{
    public class CopiaLibroRepository
    {
        private readonly Conexion _conexion = Conexion.getInstancia();

        // Obtiene solo las copias con estado "Disponible" para un libro específico.
        public List<CopiaLibro> GetCopiasDisponiblesDeLibro(int idLibro)
        {
            var listaCopias = new List<CopiaLibro>();
            string query = "SELECT ID_LIBRO, ID_COPIA, ESTADO FROM copia_libro WHERE ID_LIBRO = @IdLibro AND ESTADO = 'Disponible';";

            using (var conexion = _conexion.CrearConexion())
            {
                using (var comando = new MySqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@IdLibro", idLibro);
                    conexion.Open();
                    using (var reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var copia = new CopiaLibro
                            {
                                IdLibro = reader.GetInt32("ID_LIBRO"),
                                IdCopia = reader.GetInt32("ID_COPIA"),
                                Estado = reader.GetString("ESTADO")
                            };
                            listaCopias.Add(copia);
                        }
                    }
                }
            }
            return listaCopias;
        }

        // Actualiza el estado de una copia específica (ej. a "Prestado" o "Disponible").
        public bool UpdateEstadoCopia(int idLibro, int idCopia, string nuevoEstado)
        {
            int filasAfectadas = 0;
            string query = "UPDATE copia_libro SET ESTADO = @NuevoEstado WHERE ID_LIBRO = @IdLibro AND ID_COPIA = @IdCopia;";

            using (var conexion = _conexion.CrearConexion())
            {
                using (var comando = new MySqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@NuevoEstado", nuevoEstado);
                    comando.Parameters.AddWithValue("@IdLibro", idLibro);
                    comando.Parameters.AddWithValue("@IdCopia", idCopia);
                    conexion.Open();
                    filasAfectadas = comando.ExecuteNonQuery();
                }
            }
            return filasAfectadas > 0;
        }
    }
}