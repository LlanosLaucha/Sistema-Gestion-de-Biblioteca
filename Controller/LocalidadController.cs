using Model;
using Service;
using System.Collections.Generic;

namespace Controller
{
    public class LocalidadController
    {
        private readonly LocalidadService _localidadService = new LocalidadService();

        public List<Localidad> GetAllLocalidades()
        {
            return _localidadService.GetAllLocalidades();
        }
    }
}