using AutoMapper;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Application.DTOs;
using Application.UseCases;
using Domain.Interfaces;
using System.Linq;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MascotaController : ControllerBase
    {
        private readonly IMascota _mascota;
        private readonly IMapper _mapper;
        private readonly CrearMascota _crearMascota;

        public MascotaController(IMascota mascota, IMapper mapper, CrearMascota crearMascota)
        {
            _mascota = mascota;
            _mapper = mapper;
            _crearMascota = crearMascota;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var mascotas = await _mascota.All();
            if (!mascotas.Any()) return NotFound("No hay mascotas en la lista.");
            var mascotasDto = _mapper.Map<IEnumerable<MascotaDTOs>>(mascotas);
            return Ok(mascotasDto);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var mascota = await _mascota.ObtenerId(id);
            if (mascota == null) return NotFound(new { mensaje = "Mascota no encontrada." });
            var mascotaDto = _mapper.Map<MascotaDTOs>(mascota);
            return Ok(mascotaDto);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MascotaDTOs mascotaDto)
        {
            try
            {
                var mascota = _mapper.Map<Mascota>(mascotaDto);
                mascota = await _crearMascota.EjecutarAsync(mascota);
                return CreatedAtAction(nameof(GetById), new { id = mascota.Id }, mascotaDto);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }
    }
}