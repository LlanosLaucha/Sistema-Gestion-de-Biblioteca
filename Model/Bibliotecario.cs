namespace Model
{
    public class Bibliotecario
    {
        public int IdBibliotecario { get; set; }
        public string Email { get; set; }
        public int Telefono { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }

        // Propiedad calculada para mostrar Nombre y Apellido juntos en el ComboBox
        public string NombreCompleto
        {
            get { return $"{Nombres} {Apellidos}"; }
        }
    }
}