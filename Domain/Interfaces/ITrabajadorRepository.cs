using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface ITrabajadorRepository
    {
        Task<IEnumerable<Trabajador>> All();
        Task<Trabajador> ObtenerId(Guid Id);
        Task CrearTrabajador(Trabajador trabajador);
        Task Actualizar(Trabajador trabajador);
    }
}
