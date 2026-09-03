namespace ClasesTP.Models
{
    public class Autores
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public List<Libros> Libros { get; set; } = new List<Libros>();
       
    }
}
