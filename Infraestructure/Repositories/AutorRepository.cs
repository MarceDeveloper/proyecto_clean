using Domain.Entities;
using Domain.Interfaces;
using Infraestructure.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infraestructure.Repositories
{
    public class AutorRepository : IAutor
    {
        private readonly AppDbContext _appDbContext;
        public AutorRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public Task Actualizar(Autor autor)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Autor>> All()
        {
             return await _appDbContext.Autores.ToListAsync();
        }

        public async Task CrearAutor(Autor autor)
        {
            _appDbContext.Autores.Add(autor);
            await _appDbContext.SaveChangesAsync();
        }

        public Task<Autor> ObtenerId(Guid Id)
        {
            throw new NotImplementedException();
        }
    }
}
