using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.UseCases
{
    public class CrearAutor
    {
        private readonly IAutor _autor;

        public CrearAutor(IAutor autor)
        {
            _autor = autor;
        }
        public async Task EjecutarAsync(Autor autor)
        {
            ValidarAutor(autor);
            await _autor.CrearAutor(autor);
        }
        private void ValidarAutor(Autor autor)
        {
            if (string.IsNullOrWhiteSpace(autor.Nombre))
            {
                throw new ArgumentException("Existe un error en el nombre");
            }
            if (string.IsNullOrWhiteSpace(autor.Apellido))
            {
                throw new ArgumentException("Existe un error en el apellido");
            }
            if (string.IsNullOrWhiteSpace(autor.Nacionalidad))
            {
                throw new ArgumentException("Existe un error en el nacionaldad");
            }
        }
    }
}
