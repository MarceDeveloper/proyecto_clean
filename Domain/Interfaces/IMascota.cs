using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IMascota
    {
        Task<IEnumerable<Mascota>> All();
        Task<Mascota> ObtenerId(Guid Id);
        Task CrearMascota(Mascota mascota);
        Task Actualizar(Mascota mascota);
    }
}
