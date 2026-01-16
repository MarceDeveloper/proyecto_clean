using Domain.Entities;
using Domain.Interfaces;
using Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infraestructure.Repositories
{
    public class LibroRepository : ILibro
    {
        private readonly AppDbContext _appDbContext;
        public LibroRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public Task Actualizar(Libro libro)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Libro>> All()
        {
            return await _appDbContext.Libros.ToListAsync();
        }

        public async Task CrearLibro(Libro libro)
        {
           _appDbContext.Libros.Add(libro);
            await _appDbContext.SaveChangesAsync();
        }

        public Task<Libro> ObtenerId(Guid Id)
        {
            throw new NotImplementedException();
        }
    }
}
