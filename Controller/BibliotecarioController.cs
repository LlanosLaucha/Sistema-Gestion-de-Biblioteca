using Model;
using Service;
using System.Collections.Generic;

namespace Controller
{
    public class BibliotecarioController
    {
        private readonly BibliotecarioService _bibliotecarioService = new BibliotecarioService();

        public List<Bibliotecario> GetAllBibliotecarios()
        {
            return _bibliotecarioService.GetAllBibliotecarios();
        }
    }
}