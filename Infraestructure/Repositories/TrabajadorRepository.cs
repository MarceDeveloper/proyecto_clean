using Domain.Entities;
using Domain.Interfaces;
using Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infraestructure.Repositories
{
    public class TrabajadorRepository : ITrabajadorRepository
    {
        private readonly AppDbContext _context;
        public TrabajadorRepository(AppDbContext context)
        {
            _context = context;
        }
        public Task Actualizar(Trabajador trabajador)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Trabajador>> All()
        {
            return await this._context.Trabajadores.ToListAsync();
        }

        public async Task CrearTrabajador(Trabajador trabajador)
        {
            this._context.Trabajadores.Add(trabajador);
            await this._context.SaveChangesAsync();
        }

        public Task<Trabajador> ObtenerId(Guid Id)
        {
            throw new NotImplementedException();
        }
    }
}
