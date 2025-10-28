using Model;
using Repository;
using System.Collections.Generic;

namespace Service
{
    public class BibliotecarioService
    {
        private readonly BibliotecarioRepository _bibliotecarioRepository = new BibliotecarioRepository();

        public List<Bibliotecario> GetAllBibliotecarios()
        {
            return _bibliotecarioRepository.GetAllBibliotecarios();
        }
    }
}