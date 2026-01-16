using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Autor
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Apellido { get; set; }
        public string Nacionalidad { get; set; } = string.Empty;
        public ICollection<Libro> Libros { get; set; } = new List<Libro>();
    }
}
