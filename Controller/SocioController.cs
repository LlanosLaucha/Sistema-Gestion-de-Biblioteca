using Model;
using Service;
using System.Collections.Generic;

namespace Controller
{
    public class SocioController
    {
        // Creamos una instancia del Service para poder acceder a sus métodos.
        private readonly SocioService _socioService = new SocioService();

        /// <summary>
        /// Pide al servicio la lista completa de socios.
        /// </summary>
        /// <returns>Una lista de objetos Socio.</returns>
        public List<Socio> GetAllSocios()
        {
            return _socioService.GetAllSocios();
        }

        /// <summary>
        /// Recibe los datos de la Vista, crea un objeto Socio y se lo pasa al servicio para agregarlo.
        /// </summary>
        public void AddSocio(int idSocio, string nombres, string apellidos, string email, string telefono, int idLocalidad)
        {
            // 1. Empaquetamos los datos sueltos en un objeto del Modelo.
            var socio = new Socio
            {
                IdSocio = idSocio,
                Nombres = nombres,
                Apellidos = apellidos,
                Email = email,
                Telefono = telefono,
                IdLocalidad = idLocalidad
            };

            // 2. Le pasamos el objeto al Servicio.
            // Si el servicio lanza una excepción (por validación), este método la dejará pasar hacia la Vista.
            _socioService.AddSocio(socio);
        }

        /// <summary>
        /// Recibe los datos de la Vista, crea un objeto Socio y se lo pasa al servicio para actualizarlo.
        /// </summary>
        public void UpdateSocio(int idSocio, string nombres, string apellidos, string email, string telefono, int idLocalidad)
        {
            var socio = new Socio
            {
                IdSocio = idSocio,
                Nombres = nombres,
                Apellidos = apellidos,
                Email = email,
                Telefono = telefono,
                IdLocalidad = idLocalidad
            };

            _socioService.UpdateSocio(socio);
        }

        /// <summary>
        /// Recibe un ID de la Vista y se lo pasa al servicio para eliminar el socio correspondiente.
        /// </summary>
        public void DeleteSocio(int idSocio)
        {
            _socioService.DeleteSocio(idSocio);
        }
        public List<Socio> GetSociosByFilter(string filtro)
        {
            return _socioService.GetSociosByFilter(filtro);
        }
    }
}