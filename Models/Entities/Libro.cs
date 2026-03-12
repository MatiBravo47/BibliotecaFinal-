namespace BibliotecaFinal.Models.Entities
{
    public enum CategoriaLibro
    {
        Ficcion,
        Maravilloso,
        Tecnico,
        Infantil
    }

    public class Libro
    {
        public string ISBN { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public CategoriaLibro Categoria { get; set; }
        public bool Disponible { get; set; }

        public Libro() { }

        public Libro(string isbn, string titulo, string autor, CategoriaLibro categoria)
        {
            ISBN = isbn;
            Titulo = titulo;
            Autor = autor;
            Categoria = categoria;
            Disponible = true;
        }

        public override string ToString()
        {
            return $"[{ISBN}] {Titulo} - {Autor} ({Categoria}) - {(Disponible ? "Disponible" : "No disponible")}";
        }
    }
}
