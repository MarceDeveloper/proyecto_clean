using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Libro
    {
        public Guid Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public bool Estado { get; set; } = false;
        public Guid IdAutor { get; set; }
        public Autor? Autor { get; set; }

    }
}
