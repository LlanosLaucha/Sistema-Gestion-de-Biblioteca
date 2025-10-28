using Model;
using Repository;
using System.Collections.Generic;

namespace Service
{
    public class LocalidadService
    {
        private readonly LocalidadRepository _localidadRepository = new LocalidadRepository();

        public List<Localidad> GetAllLocalidades()
        {
            return _localidadRepository.GetAllLocalidades();
        }
    }
}