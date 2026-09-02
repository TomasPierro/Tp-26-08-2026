using System;
using System.Collections.Generic;
using System.Text;

namespace ClasesTP.Models
{
    public class Categorias
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        List<Libros> Libros { get; set; } = new List<Libros>();
    }
}
