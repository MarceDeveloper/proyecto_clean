using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IAutor
    {
        Task<IEnumerable<Autor>> All();
        Task<Autor> ObtenerId(Guid Id);
        Task CrearAutor(Autor autor);
        Task Actualizar(Autor autor);
    }
}
