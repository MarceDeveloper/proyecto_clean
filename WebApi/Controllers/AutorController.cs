using Domain.Entities;
using Application.DTOs;
using Application.UseCases;
using AutoMapper;
using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutorController : ControllerBase
    {
        private readonly IAutor autor;
        private readonly IMapper _mapper;
        private readonly CrearAutor _crearAutor;
        public AutorController(IAutor autor, IMapper mapper, CrearAutor crearAutor)
        {
            this.autor = autor;
            _mapper = mapper;
            _crearAutor = crearAutor;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var autores = await autor.All();
            if (autores.Any()) return NotFound("No hay autores en la lista.");
            var autoresDto = _mapper.Map<IEnumerable<AutorDTOs>>(autores);
            return Ok(autoresDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var autores = await autor.ObtenerId(id); ;
            if (autores == null) return NotFound(new { mensaje = "Autor no encontrado." });
            var autorDTOs = _mapper.Map<AutorDTOs>(autor);
            return Ok(autorDTOs);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] AutorDTOs autorDTOs)
        {
            try
            {
                var autor = _mapper.Map<Autor>(autorDTOs);
                await _crearAutor.EjecutarAsync(autor);
                return CreatedAtAction(nameof(GetById), new { id = autor.Id }, autorDTOs);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

    }
}
