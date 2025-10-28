using Model;
using Service;
using System.Collections.Generic;

namespace Controller
{
    public class LibroController
    {
        private readonly LibroService _libroService = new LibroService();

        public List<Libro> GetAllLibros()
        {
            return _libroService.GetAllLibros();
        }
    }
}