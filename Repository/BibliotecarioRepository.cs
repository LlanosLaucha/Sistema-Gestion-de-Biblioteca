using Model;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace Repository
{
    public class BibliotecarioRepository
    {
        private readonly Conexion _conexion = Conexion.getInstancia();

        public List<Bibliotecario> GetAllBibliotecarios()
        {
            var listaBibliotecarios = new List<Bibliotecario>();
            string query = "SELECT ID_BIBLIOTECARIO, EMAIL, TELEFONO, NOMBRES, APELLIDOS FROM bibliotecario;";

            using (var conexion = _conexion.CrearConexion())
            {
                using (var comando = new MySqlCommand(query, conexion))
                {
                    conexion.Open();
                    using (var reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var bibliotecario = new Bibliotecario
                            {
                                IdBibliotecario = reader.GetInt32("ID_BIBLIOTECARIO"),
                                Email = reader.GetString("EMAIL"),
                                Telefono = reader.GetInt32("TELEFONO"),
                                Nombres = reader.GetString("NOMBRES"),
                                Apellidos = reader.GetString("APELLIDOS")
                            };
                            listaBibliotecarios.Add(bibliotecario);
                        }
                    }
                }
            }
            return listaBibliotecarios;
        }
    }
}