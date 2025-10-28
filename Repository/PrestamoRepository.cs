using Model;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace Repository
{
    public class PrestamoRepository
    {
        private readonly Conexion _conexion = Conexion.getInstancia();

        public List<PrestamoDetalle> GetAllPrestamosDetalle()
        {
            var listaPrestamos = new List<PrestamoDetalle>();
            // MODIFICAMOS LA CONSULTA para que también seleccione ID_LIBRO y ID_COPIA
            string query = @"
        SELECT 
            p.ID_PRESTAMO,
            p.ID_LIBRO,
            p.ID_COPIA,
            CONCAT(s.NOMBRES, ' ', s.APELLIDOS) AS NombreSocio,
            l.TITULO AS TituloLibro,
            p.FECHA_PRESTAMO,
            p.FECHA_DEVOLUCION,
            p.FECHA_REAL_DEVOLUCION
        FROM prestamo p
        LEFT JOIN socio s ON p.ID_SOCIO = s.ID_SOCIO
        LEFT JOIN libro l ON p.ID_LIBRO = l.ID_LIBRO;";

            using (MySqlConnection conexion = _conexion.CrearConexion())
            {
                using (var comando = new MySqlCommand(query, conexion))
                {
                    conexion.Open();
                    using (var reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime? fechaRealDev = reader["FECHA_REAL_DEVOLUCION"] == DBNull.Value ? null : (DateTime?)reader["FECHA_REAL_DEVOLUCION"];

                            var prestamo = new PrestamoDetalle
                            {
                                IdPrestamo = reader.GetInt32("ID_PRESTAMO"),
                                IdLibro = reader.GetInt32("ID_LIBRO"), // <-- NUEVA LÍNEA
                                IdCopia = reader.GetInt32("ID_COPIA"), // <-- NUEVA LÍNEA
                                NombreSocio = reader.GetString("NombreSocio"),
                                TituloLibro = reader.GetString("TituloLibro"),
                                FechaPrestamo = reader.GetDateTime("FECHA_PRESTAMO"),
                                FechaDevolucion = reader.GetDateTime("FECHA_DEVOLUCION"),
                                FechaRealDevolucion = fechaRealDev
                            };
                            listaPrestamos.Add(prestamo);
                        }
                    }
                }
            }
            return listaPrestamos;
        }

        public bool AddPrestamo(Prestamo prestamo)
        {
            int filasAfectadas = 0;
            string query = @"
                INSERT INTO prestamo (ID_SOCIO, ID_LIBRO, ID_COPIA, FECHA_PRESTAMO, FECHA_DEVOLUCION, OBSERVACION, ID_BIBLIOTECARIO) 
                VALUES (@IdSocio, @IdLibro, @IdCopia, @FechaPrestamo, @FechaDevolucion, @Observacion, @IdBibliotecario);";

            using (MySqlConnection conexion = _conexion.CrearConexion())
            {
                using (var comando = new MySqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@IdSocio", prestamo.IdSocio);
                    comando.Parameters.AddWithValue("@IdLibro", prestamo.IdLibro);
                    comando.Parameters.AddWithValue("@IdCopia", prestamo.IdCopia);
                    comando.Parameters.AddWithValue("@FechaPrestamo", prestamo.FechaPrestamo);
                    comando.Parameters.AddWithValue("@FechaDevolucion", prestamo.FechaDevolucion);
                    comando.Parameters.AddWithValue("@Observacion", prestamo.Observacion);
                    comando.Parameters.AddWithValue("@IdBibliotecario", prestamo.IdBibliotecario);

                    conexion.Open();
                    filasAfectadas = comando.ExecuteNonQuery();
                }
            }
            return filasAfectadas > 0;
        }

        public bool RegistrarDevolucion(int idPrestamo, DateTime fechaRealDevolucion)
        {
            int filasAfectadas = 0;
            string query = "UPDATE prestamo SET FECHA_REAL_DEVOLUCION = @FechaReal WHERE ID_PRESTAMO = @IdPrestamo;";

            using (MySqlConnection conexion = _conexion.CrearConexion())
            {
                using (var comando = new MySqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@FechaReal", fechaRealDevolucion);
                    comando.Parameters.AddWithValue("@IdPrestamo", idPrestamo);

                    conexion.Open();
                    filasAfectadas = comando.ExecuteNonQuery();
                }
            }
            return filasAfectadas > 0;
        }
        public int CountPrestamosActivosPorSocio(int idSocio)
        {
            int count = 0;
            // La consulta cuenta las filas donde el socio coincida y la fecha de devolución sea NULA.
            string query = "SELECT COUNT(*) FROM prestamo WHERE ID_SOCIO = @IdSocio AND FECHA_REAL_DEVOLUCION IS NULL;";

            using (var conexion = _conexion.CrearConexion())
            {
                using (var comando = new MySqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@IdSocio", idSocio);
                    conexion.Open();

                    // ExecuteScalar se usa para obtener un único valor (como un conteo) de una consulta.
                    object result = comando.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        count = Convert.ToInt32(result);
                    }
                }
            }
            return count;
        }
        public Prestamo GetPrestamoById(int idPrestamo)
        {
            Prestamo prestamo = null;
            string query = "SELECT * FROM prestamo WHERE ID_PRESTAMO = @IdPrestamo;";

            using (var conexion = _conexion.CrearConexion())
            {
                using (var comando = new MySqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@IdPrestamo", idPrestamo);
                    conexion.Open();
                    using (var reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            prestamo = new Prestamo
                            {
                                IdPrestamo = reader.GetInt32("ID_PRESTAMO"),
                                IdSocio = reader.GetInt32("ID_SOCIO"),
                                IdLibro = reader.GetInt32("ID_LIBRO"),
                                IdCopia = reader.GetInt32("ID_COPIA"),
                                FechaPrestamo = reader.GetDateTime("FECHA_PRESTAMO"),
                                FechaDevolucion = reader.GetDateTime("FECHA_DEVOLUCION"),
                                FechaRealDevolucion = reader["FECHA_REAL_DEVOLUCION"] == DBNull.Value ? null : (DateTime?)reader["FECHA_REAL_DEVOLUCION"],
                                Observacion = reader.GetString("OBSERVACION"),
                                IdBibliotecario = reader.GetInt32("ID_BIBLIOTECARIO")
                            };
                        }
                    }
                }
            }
            return prestamo;
        }
    }

}