namespace Model
{
    public class Libro
    {
        public int IdLibro { get; set; }
        public string Titulo { get; set; }
        public int CantPaginas { get; set; }
        public int IdAutor { get; set; }
        public int IdGenero { get; set; }
    }
}