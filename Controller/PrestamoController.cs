using Model;
using Service;
using System;
using System.Collections.Generic;

namespace Controller
{
    public class PrestamoController
    {
        private readonly PrestamoService _prestamoService = new PrestamoService();

        public List<PrestamoDetalle> GetAllPrestamosDetalle()
        {
            return _prestamoService.GetAllPrestamosDetalle();
        }

        // AÑADIMOS el parámetro idBibliotecario
        public void AddPrestamo(int idSocio, int idLibro, int idCopia, DateTime fechaPrestamo, DateTime fechaDevolucion, string observacion, int idBibliotecario)
        {
            var prestamo = new Prestamo
            {
                IdSocio = idSocio,
                IdLibro = idLibro,
                IdCopia = idCopia,
                FechaPrestamo = fechaPrestamo,
                FechaDevolucion = fechaDevolucion,
                Observacion = observacion,
                IdBibliotecario = idBibliotecario // Usamos el ID que viene de la vista
            };
            _prestamoService.AddPrestamo(prestamo);
        }

        public void RegistrarDevolucion(int idPrestamo, int idLibro, int idCopia)
        {
            _prestamoService.RegistrarDevolucion(idPrestamo, idLibro, idCopia);
        }
    }
}