using System;

namespace Domain.Entities
{
    public class Mascota
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty; // Ej: Perro, Gato, etc.
        public int Edad { get; set; }
    }
}