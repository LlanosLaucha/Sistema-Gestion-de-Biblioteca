using System;

namespace Model
{
    // Esta clase combina datos de las tablas prestamo, socio y libro
    // para mostrarlos fácilmente en la grilla de la Vista.
    public class PrestamoDetalle
    {
        public int IdPrestamo { get; set; }
        public int IdLibro { get; set; }
        public int IdCopia { get; set; }
        public string NombreSocio { get; set; } // Nombre y Apellido del Socio
        public string TituloLibro { get; set; } // Título del Libro
        public DateTime FechaPrestamo { get; set; }
        public DateTime FechaDevolucion { get; set; }
        public DateTime? FechaRealDevolucion { get; set; }
    }
}