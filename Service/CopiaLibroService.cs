using Model;
using Repository;
using System.Collections.Generic;

namespace Service
{
    public class CopiaLibroService
    {
        private readonly CopiaLibroRepository _copiaLibroRepository = new CopiaLibroRepository();

        public List<CopiaLibro> GetCopiasDisponiblesDeLibro(int idLibro)
        {
            return _copiaLibroRepository.GetCopiasDisponiblesDeLibro(idLibro);
        }
    }
}