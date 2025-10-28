using System;

namespace Model
{
    public class Prestamo
    {
        public int IdPrestamo { get; set; }
        public int IdSocio { get; set; }
        public int IdLibro { get; set; }
        public int IdCopia { get; set; }
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaDevolucion { get; set; }

        // Usamos 'DateTime?' (con ?) para permitir que la fecha sea nula,
        // ya que un préstamo recién creado no tiene fecha de devolución real.
        public DateTime? FechaRealDevolucion { get; set; }

        public string Observacion { get; set; }
        public int IdBibliotecario { get; set; }
    }
}