using System;
using System.Collections.Generic;
using System.Text;

namespace ClasesTP.Models
{
    public class Libros
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public int AnioLanzamiento { get; set; }

        public int AutorId { get; set; }
    }
}
