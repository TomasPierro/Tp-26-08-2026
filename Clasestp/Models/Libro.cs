using System;
using System.Collections.Generic;
using System.Text;

namespace ClasesTP.Models
{
    public class Libro
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public int FechaLanzamiento { get; set; }
        public int CategoriaId { get; set; }
        public bool Disponible { get; set; } 
        public int AutorId { get; set; }
        public Autor Autor { get; set; }

    }
}
