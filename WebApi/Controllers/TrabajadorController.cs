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
    public class TrabajadorController : ControllerBase
    {
        private ITrabajadorRepository _trabajadorRepository;
        private readonly CrearTrabajador _crearTrabajador;
        private readonly IMapper _mapper;

        public TrabajadorController(ITrabajadorRepository trabajador_repository, IMapper mapper, CrearTrabajador crearTrabajador)
        {
            this._trabajadorRepository = trabajador_repository;
            _mapper = mapper;
            _crearTrabajador = crearTrabajador;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var trabajador = await _trabajadorRepository.ObtenerId(id);
            if (trabajador == null) return NotFound(new { mensaje = "Trabajador no encontrado." });
            var trabajadorDto = _mapper.Map<TrabajadorDTOs>(trabajador);
            return Ok(trabajadorDto);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TrabajadorDTOs trabajadorDTO)
        {
            try
            {
                var trabajador = _mapper.Map<Trabajador>(trabajadorDTO);
                trabajador = await _crearTrabajador.EjecutarAsync(trabajador);
                return CreatedAtAction(nameof(GetById), new { id = trabajador.Id }, trabajadorDTO);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }





    }
}
