using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public class AutorDTOs
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Apellido { get; set; }
        public string Nacionalidad { get; set; } = string.Empty;
    }
}
