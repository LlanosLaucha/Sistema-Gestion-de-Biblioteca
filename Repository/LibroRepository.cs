using Model;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace Repository
{
    public class LibroRepository
    {
        private readonly Conexion _conexion = Conexion.getInstancia();

        public List<Libro> GetAllLibros()
        {
            var listaLibros = new List<Libro>();
            string query = "SELECT ID_LIBRO, TITULO, CANT_PAGINAS, ID_AUTOR, ID_GENERO FROM libro;";

            using (MySqlConnection conexion = _conexion.CrearConexion())
            {
                using (var comando = new MySqlCommand(query, conexion))
                {
                    conexion.Open();
                    using (var reader = comando.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var libro = new Libro
                            {
                                IdLibro = reader.GetInt32("ID_LIBRO"),
                                Titulo = reader.GetString("TITULO"),
                                CantPaginas = reader.GetInt32("CANT_PAGINAS"),
                                IdAutor = reader.GetInt32("ID_AUTOR"),
                                IdGenero = reader.GetInt32("ID_GENERO")
                            };
                            listaLibros.Add(libro);
                        }
                    }
                }
            }
            return listaLibros;
        }
    }
}