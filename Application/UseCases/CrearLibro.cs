using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.UseCases
{
    public class CrearLibro
    {
        private readonly ILibro _libro;

        public CrearLibro(ILibro libro)
        {
            _libro = libro;
        }
        public async Task EjecutarAsync(Libro libro)
        {
            ValidarLibro(libro);
            await _libro.CrearLibro(libro);
        }
        private void ValidarLibro(Libro libro)
        {
            if (libro == null) throw new ArgumentNullException(nameof(libro), "El libro esta vacio");
            if (string.IsNullOrWhiteSpace(libro.Titulo))
            {
                throw new ArgumentException("Existe un error en el titulo");
            }
            if (libro.IdAutor == Guid.Empty) throw new ArgumentException("Existe un error en el ir Autor");
            //if (libro.Autor is not null && libro.Autor.ID != libro.IdAutor) throw new ArgumentException("El autor de navegacion no")
        }
    }
}
