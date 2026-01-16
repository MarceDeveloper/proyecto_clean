using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface ILibro
    {
        Task<IEnumerable<Libro>> All();
        Task<Libro> ObtenerId(Guid Id);
        Task CrearLibro(Libro libro);
        Task Actualizar(Libro libro);
    }
}
