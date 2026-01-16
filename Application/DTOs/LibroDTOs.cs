using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public class LibroDTOs
    {

        public string Titulo { get; set; } = string.Empty;
        public bool Estado { get; set; } = false;
        public Guid IdAutor { get; set; }
        public Autor? Autor { get; set; }
    }
}
