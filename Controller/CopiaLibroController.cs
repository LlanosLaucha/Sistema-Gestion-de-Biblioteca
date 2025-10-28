using Model;
using Service;
using System.Collections.Generic;

namespace Controller
{
    public class CopiaLibroController
    {
        private readonly CopiaLibroService _copiaLibroService = new CopiaLibroService();

        public List<CopiaLibro> GetCopiasDisponiblesDeLibro(int idLibro)
        {
            return _copiaLibroService.GetCopiasDisponiblesDeLibro(idLibro);
        }
    }
}