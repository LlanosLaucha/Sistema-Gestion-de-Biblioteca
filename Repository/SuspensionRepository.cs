using Model;
using MySql.Data.MySqlClient;
using System;

namespace Repository
{
    public class SuspensionRepository
    {
        private readonly Conexion _conexion = Conexion.getInstancia();

        public bool AddSuspension(Suspension suspension)
        {
            int filasAfectadas = 0;
            string query = "INSERT INTO suspencion (ID_SUSPENCION, FECHA_HASTA, ID_PRESTAMO) VALUES (@IdSuspension, @FechaHasta, @IdPrestamo);";

            using (var conexion = _conexion.CrearConexion())
            {
                using (var comando = new MySqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@IdSuspension", suspension.IdSuspension);
                    comando.Parameters.AddWithValue("@FechaHasta", suspension.FechaHasta);
                    comando.Parameters.AddWithValue("@IdPrestamo", suspension.IdPrestamo);
                    conexion.Open();
                    filasAfectadas = comando.ExecuteNonQuery();
                }
            }
            return filasAfectadas > 0;
        }

        public Suspension GetActiveSuspensionForSocio(int idSocio)
        {
            Suspension suspension = null;
            // Esta consulta busca si existe una suspensión para un socio (a través del ID del préstamo)
            // cuya fecha de finalización sea mayor o igual a la fecha actual.
            string query = @"
                SELECT s.ID_SUSPENCION, s.FECHA_HASTA, s.ID_PRESTAMO
                FROM suspencion s
                JOIN prestamo p ON s.ID_PRESTAMO = p.ID_PRESTAMO
                WHERE p.ID_SOCIO = @IdSocio AND s.FECHA_HASTA >= CURDATE()
                ORDER BY s.FECHA_HASTA DESC
                LIMIT 1;";

            using (var conexion = _conexion.CrearConexion())
            {
                using (var comando = new MySqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@IdSocio", idSocio);
                    conexion.Open();
                    using (var reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            suspension = new Suspension
                            {
                                IdSuspension = reader.GetInt32("ID_SUSPENCION"),
                                FechaHasta = reader.GetDateTime("FECHA_HASTA"),
                                IdPrestamo = reader.GetInt32("ID_PRESTAMO")
                            };
                        }
                    }
                }
            }
            return suspension;
        }
    }
}