using Model; // Necesario para usar la clase Socio
using Repository; // Necesario para usar SocioRepository
using System.Collections.Generic; // Necesario para usar List<>
using System.Text.RegularExpressions; // Necesario para validaciones de Email

namespace Service
{
    public class SocioService
    {
        // Creamos una instancia del Repository para poder acceder a sus métodos.
        private readonly SocioRepository _socioRepository = new SocioRepository();

        // --- Lógica de Negocio y Validaciones ---

        public void ValidarSocio(Socio socio)
        {
            if (string.IsNullOrWhiteSpace(socio.Nombres))
                throw new ArgumentException("El nombre del socio no puede estar vacío.");

            if (string.IsNullOrWhiteSpace(socio.Apellidos))
                throw new ArgumentException("El apellido del socio no puede estar vacío.");

            if (socio.IdSocio <= 0)
                throw new ArgumentException("El ID del socio no es válido.");

            if (!IsValidEmail(socio.Email))
                throw new ArgumentException("El formato del correo electrónico no es válido.");

            // Aquí irían otras reglas de negocio complejas en el futuro.
            // Por ejemplo: Verificar si el socio ya existe antes de agregarlo, etc.
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // Esta es una expresión regular simple para validar un email.
            // Para entornos de producción se usan validaciones más robustas.
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        // --- Métodos CRUD que llaman al Repository ---

        public List<Socio> GetAllSocios()
        {
            // Simplemente llamamos al método del repository.
            return _socioRepository.GetAllSocios();
        }

        public bool AddSocio(Socio socio)
        {
            // Antes de intentar agregar, validamos los datos.
            ValidarSocio(socio);
            return _socioRepository.AddSocio(socio);
        }

        public bool UpdateSocio(Socio socio)
        {
            // También validamos al actualizar.
            ValidarSocio(socio);
            return _socioRepository.UpdateSocio(socio);
        }

        public bool DeleteSocio(int idSocio)
        {
            if (idSocio <= 0)
                throw new ArgumentException("El ID del socio a eliminar no es válido.");

            // Aquí podríamos agregar una regla de negocio: "No eliminar socio si tiene préstamos activos".
            // Por ahora, simplemente lo pasamos al repository.

            return _socioRepository.DeleteSocio(idSocio);
        }
        public List<Socio> GetSociosByFilter(string filtro)
        {
            // Por ahora, solo pasamos la llamada al repository.
            // En el futuro, podríamos agregar lógica de negocio aquí si fuera necesario.
            return _socioRepository.GetSociosByFilter(filtro);
        }
    }
}