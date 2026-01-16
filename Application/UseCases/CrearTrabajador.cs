using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.UseCases
{
    public class CrearTrabajador
    {
        private readonly ITrabajadorRepository _trabajador_repository;
        public CrearTrabajador(ITrabajadorRepository trabajador)
        {
            _trabajador_repository = trabajador;
        }
        public async Task<Domain.Entities.Trabajador> EjecutarAsync(Domain.Entities.Trabajador trabajador)
        {
            ValidarTrabajador(trabajador);
            await _trabajador_repository.CrearTrabajador(trabajador);
            return trabajador;
        }
        private void ValidarTrabajador(Domain.Entities.Trabajador trabajador)
        {
            if (string.IsNullOrWhiteSpace(trabajador.Nombre))
            {
                throw new ArgumentException("El nombre del trabajador es obligatorio");
            }
           
           
        }
    }
}
