using Model;
using Repository;
using System.Collections.Generic;

namespace Service
{
    public class LibroService
    {
        private readonly LibroRepository _libroRepository = new LibroRepository();

        public List<Libro> GetAllLibros()
        {
            return _libroRepository.GetAllLibros();
        }
    }
}