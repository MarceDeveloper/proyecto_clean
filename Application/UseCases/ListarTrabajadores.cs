using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.UseCases
{
    public class ListarTrabajadores
    {
        private readonly ITrabajadorRepository _trabajador_repository;
        public ListarTrabajadores(ITrabajadorRepository trabajador)
        {
            _trabajador_repository = trabajador;
        }
        public async Task<IEnumerable<Domain.Entities.Trabajador>> EjecutarAsync()
        {
            return await _trabajador_repository.All();
        }

    }
}
