using Model;
using Repository;
using System;
using System.Collections.Generic;

namespace Service
{
    public class PrestamoService
    {
        private readonly PrestamoRepository _prestamoRepository = new PrestamoRepository();
        private readonly CopiaLibroRepository _copiaLibroRepository = new CopiaLibroRepository();
        private readonly SuspensionRepository _suspensionRepository = new SuspensionRepository(); // <-- NUEVO

        public List<PrestamoDetalle> GetAllPrestamosDetalle()
        {
            return _prestamoRepository.GetAllPrestamosDetalle();
        }

        public void AddPrestamo(Prestamo prestamo)
        {
            // REGLA 1 (NUEVA): Verificar si el socio está suspendido.
            var suspensionActiva = _suspensionRepository.GetActiveSuspensionForSocio(prestamo.IdSocio);
            if (suspensionActiva != null)
            {
                throw new InvalidOperationException($"El socio está suspendido hasta el {suspensionActiva.FechaHasta.ToShortDateString()}.");
            }

            // REGLA 2: La fecha de devolución no puede ser anterior a la de préstamo.
            if (prestamo.FechaDevolucion.Date < prestamo.FechaPrestamo.Date)
            {
                throw new ArgumentException("La fecha de devolución no puede ser anterior a la fecha del préstamo.");
            }

            // REGLA 3: Un socio no puede tener más de 3 préstamos activos.
            int prestamosActivos = _prestamoRepository.CountPrestamosActivosPorSocio(prestamo.IdSocio);
            if (prestamosActivos >= 3)
            {
                throw new InvalidOperationException("El socio ya ha alcanzado el límite de 3 préstamos activos.");
            }

            // --- ACCIONES ---
            bool prestamoAgregado = _prestamoRepository.AddPrestamo(prestamo);
            if (prestamoAgregado)
            {
                _copiaLibroRepository.UpdateEstadoCopia(prestamo.IdLibro, prestamo.IdCopia, "Prestado");
            }
            else
            {
                throw new Exception("No se pudo registrar el préstamo.");
            }
        }

        public void RegistrarDevolucion(int idPrestamo, int idLibro, int idCopia)
        {
            DateTime fechaRealDevolucion = DateTime.Now;

            // Primero, obtenemos los datos originales del préstamo para compararlos.
            var prestamoOriginal = _prestamoRepository.GetPrestamoById(idPrestamo);
            if (prestamoOriginal == null)
            {
                throw new KeyNotFoundException("No se encontró el préstamo original.");
            }

            // ACCIÓN 1: Registrar la devolución.
            bool devolucionRegistrada = _prestamoRepository.RegistrarDevolucion(idPrestamo, fechaRealDevolucion);

            // ACCIÓN 2: Si fue exitosa, liberar la copia.
            if (devolucionRegistrada)
            {
                _copiaLibroRepository.UpdateEstadoCopia(idLibro, idCopia, "Disponible");

                // ACCIÓN 3 (NUEVA): Verificar si la devolución fue tardía y generar suspensión.
                if (fechaRealDevolucion.Date > prestamoOriginal.FechaDevolucion.Date)
                {
                    // La consigna menciona una tabla de parámetros. Por ahora, fijamos la suspensión en 7 días.
                    int diasDeSuspension = 7;
                    DateTime fechaHasta = DateTime.Now.AddDays(diasDeSuspension);

                    var nuevaSuspension = new Suspension
                    {
                        // El ID de suspensión no es autoincremental en el script.
                        // Usaremos el ID del préstamo como ID único, lo cual es una simplificación aceptable.
                        IdSuspension = idPrestamo,
                        IdPrestamo = idPrestamo,
                        FechaHasta = fechaHasta
                    };
                    _suspensionRepository.AddSuspension(nuevaSuspension);
                }
            }
            else
            {
                throw new Exception("No se pudo registrar la devolución.");
            }
        }
    }
}