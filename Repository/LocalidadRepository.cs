using Model;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace Repository
{
    public class LocalidadRepository
    {
        private readonly Conexion _conexion = Conexion.getInstancia();

        public List<Localidad> GetAllLocalidades()
        {
            var listaLocalidades = new List<Localidad>();
            string query = "SELECT ID_LOCALIDAD, NOMBRE_LOCALIDAD FROM localidad;";

            using (MySqlConnection conexion = _conexion.CrearConexion())
            {
                using (var comando = new MySqlCommand(query, conexion))
                {
                    conexion.Open();
                    using (var reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var localidad = new Localidad
                            {
                                IdLocalidad = reader.GetInt32("ID_LOCALIDAD"),
                                NombreLocalidad = reader.GetString("NOMBRE_LOCALIDAD")
                            };
                            listaLocalidades.Add(localidad);
                        }
                    }
                }
            }
            return listaLocalidades;
        }
    }
}