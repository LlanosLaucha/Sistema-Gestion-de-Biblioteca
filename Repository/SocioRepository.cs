using Model; // Para poder usar las clases Socio y Localidad
using MySql.Data.MySqlClient;
using System.Collections.Generic; // Para poder usar List<>

namespace Repository
{
    public class SocioRepository
    {
        // Obtenemos la instancia de nuestra conexión para usarla en los métodos
        private readonly Conexion _conexion = Conexion.getInstancia();

        public List<Socio> GetAllSocios()
        {
            var listaSocios = new List<Socio>();
            string query = "SELECT ID_SOCIO, NOMBRES, APELLIDOS, EMAIL, TELEFONO, ID_LOCALIDAD FROM socio;";

            // El bloque 'using' asegura que la conexión se cierre automáticamente
            using (MySqlConnection conexion = _conexion.CrearConexion())
            {
                using (var comando = new MySqlCommand(query, conexion))
                {
                    conexion.Open();
                    using (var reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var socio = new Socio
                            {
                                // Mapeamos las columnas de la BD a las propiedades del objeto Socio
                                IdSocio = reader.GetInt32("ID_SOCIO"),
                                Nombres = reader.GetString("NOMBRES"),
                                Apellidos = reader.GetString("APELLIDOS"),
                                Email = reader.GetString("EMAIL"),
                                Telefono = reader.GetString("TELEFONO"),
                                IdLocalidad = reader.GetInt32("ID_LOCALIDAD")
                            };
                            listaSocios.Add(socio);
                        }
                    }
                }
            }
            return listaSocios;
        }

        public List<Socio> GetSociosByFilter(string filtro)
        {
            var listaSocios = new List<Socio>();
            // La cláusula LIKE con '%' nos permite buscar coincidencias parciales.
            // CONCAT une los campos para que podamos buscar en todos ellos a la vez.
            string query = @"SELECT ID_SOCIO, NOMBRES, APELLIDOS, EMAIL, TELEFONO, ID_LOCALIDAD 
                     FROM socio 
                     WHERE CONCAT(ID_SOCIO, ' ', NOMBRES, ' ', APELLIDOS) LIKE @filtro;";

            using (MySqlConnection conexion = _conexion.CrearConexion())
            {
                using (var comando = new MySqlCommand(query, conexion))
                {
                    // Agregamos los '%' al valor del parámetro para buscar en cualquier parte del texto.
                    comando.Parameters.AddWithValue("@filtro", $"%{filtro}%");
                    conexion.Open();
                    using (var reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var socio = new Socio
                            {
                                IdSocio = reader.GetInt32("ID_SOCIO"),
                                Nombres = reader.GetString("NOMBRES"),
                                Apellidos = reader.GetString("APELLIDOS"),
                                Email = reader.GetString("EMAIL"),
                                Telefono = reader.GetString("TELEFONO"),
                                IdLocalidad = reader.GetInt32("ID_LOCALIDAD")
                            };
                            listaSocios.Add(socio);
                        }
                    }
                }
            }
            return listaSocios;
        }

        public bool AddSocio(Socio socio)
        {
            int filasAfectadas = 0;
            string query = @"INSERT INTO socio (ID_SOCIO, NOMBRES, APELLIDOS, EMAIL, TELEFONO, ID_LOCALIDAD) 
                             VALUES (@IdSocio, @Nombres, @Apellidos, @Email, @Telefono, @IdLocalidad);";

            using (MySqlConnection conexion = _conexion.CrearConexion())
            {
                using (var comando = new MySqlCommand(query, conexion))
                {
                    // Agregamos los parámetros para evitar inyección SQL
                    comando.Parameters.AddWithValue("@IdSocio", socio.IdSocio);
                    comando.Parameters.AddWithValue("@Nombres", socio.Nombres);
                    comando.Parameters.AddWithValue("@Apellidos", socio.Apellidos);
                    comando.Parameters.AddWithValue("@Email", socio.Email);
                    comando.Parameters.AddWithValue("@Telefono", socio.Telefono);
                    comando.Parameters.AddWithValue("@IdLocalidad", socio.IdLocalidad);

                    conexion.Open();
                    filasAfectadas = comando.ExecuteNonQuery();
                }
            }
            return filasAfectadas > 0;
        }

        public bool UpdateSocio(Socio socio)
        {
            int filasAfectadas = 0;
            string query = @"UPDATE socio SET 
                                NOMBRES = @Nombres, 
                                APELLIDOS = @Apellidos, 
                                EMAIL = @Email, 
                                TELEFONO = @Telefono, 
                                ID_LOCALIDAD = @IdLocalidad 
                             WHERE ID_SOCIO = @IdSocio;";

            using (MySqlConnection conexion = _conexion.CrearConexion())
            {
                using (var comando = new MySqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@Nombres", socio.Nombres);
                    comando.Parameters.AddWithValue("@Apellidos", socio.Apellidos);
                    comando.Parameters.AddWithValue("@Email", socio.Email);
                    comando.Parameters.AddWithValue("@Telefono", socio.Telefono);
                    comando.Parameters.AddWithValue("@IdLocalidad", socio.IdLocalidad);
                    comando.Parameters.AddWithValue("@IdSocio", socio.IdSocio);

                    conexion.Open();
                    filasAfectadas = comando.ExecuteNonQuery();
                }
            }
            return filasAfectadas > 0;
        }

        public bool DeleteSocio(int idSocio)
        {
            int filasAfectadas = 0;
            string query = "DELETE FROM socio WHERE ID_SOCIO = @IdSocio;";

            using (MySqlConnection conexion = _conexion.CrearConexion())
            {
                using (var comando = new MySqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@IdSocio", idSocio);

                    conexion.Open();
                    filasAfectadas = comando.ExecuteNonQuery();
                }
            }
            return filasAfectadas > 0;
        }
    }
}