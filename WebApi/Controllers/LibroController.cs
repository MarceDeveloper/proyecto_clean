using Application.DTOs;
using Application.UseCases;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibroController : ControllerBase
    {
        private readonly ILibro libro;
        private readonly IMapper _mapper;
        private readonly CrearLibro _crearLibro;
        public LibroController(ILibro libro, IMapper mapper, CrearLibro crearLibro)
        {
            this.libro = libro;
            _mapper = mapper;
            _crearLibro = crearLibro;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var libros = await libro.All();
            if (libros.Any()) return NotFound("No hay libros en la lista.");
            var librosDto = _mapper.Map<IEnumerable<LibroDTOs>>(libros);
            return Ok(librosDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var libros = await libro.ObtenerId(id); ;
            if (libros == null) return NotFound(new { mensaje = "Libro no encontrado." });
            var libroDTOs = _mapper.Map<LibroDTOs>(libro);
            return Ok(libroDTOs);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LibroDTOs libroDTOs)
        {
            try
            {
                var libro = _mapper.Map<Libro>(libroDTOs);
                await _crearLibro.EjecutarAsync(libro);
                return CreatedAtAction(nameof(GetById), new { id = libro.Id }, libroDTOs);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

    }
}
