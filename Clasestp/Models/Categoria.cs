using System;
using System.Collections.Generic;
using System.Text;

namespace ClasesTP.Models
{
    public class Categoria
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        List<Libro> Libros { get; set; } = new List<Libro>();
    }
}
