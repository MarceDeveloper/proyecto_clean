# Guía para Agregar Funcionalidad: Crear Mascotas

Esta guía explica paso a paso cómo agregar una nueva funcionalidad para crear mascotas en el proyecto ArquitecturaClean, siguiendo la arquitectura limpia (Clean Architecture).

## Arquitectura Actual

El proyecto sigue Clean Architecture con las siguientes capas:

- **Domain**: Entidades e interfaces de negocio.
- **Application**: Casos de uso, DTOs y lógica de aplicación.
- **Infraestructure**: Implementaciones de repositorios, DbContext y acceso a datos.
- **WebApi**: Controladores y configuración de la API.

## Pasos para Agregar la Funcionalidad de Mascotas

### 1. Definir la Entidad Mascota en el Dominio

Crea la entidad `Mascota` en `Domain/Entities/Mascota.cs`:

```csharp
using System;

namespace Domain.Entities
{
    public class Mascota
    {
        public Guid Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty; // Ej: Perro, Gato, etc.
        public int Edad { get; set; }
    }
}
```

### 2. Actualizar el DbContext para Incluir Mascota

Modifica `Infraestructure/Data/AppDbContext.cs` para agregar el DbSet:

```csharp
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infraestructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Autor> Autores { get; set; }
        public DbSet<Libro> Libros { get; set; }
        public DbSet<Mascota> Mascotas { get; set; } // Nueva línea
    }
}
```

### 3. Crear Migración de Base de Datos

Ejecuta el comando para crear la migración:

```
dotnet ef migrations add AgregarMascota --project Infraestructure --startup-project WebApi
```

Luego, aplica la migración:

```
dotnet ef database update --project Infraestructure --startup-project WebApi
```

### 4. Definir la Interfaz de Repositorio en Domain

Crea `Domain/Interfaces/IMascota.cs`:

```csharp
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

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
```

### 5. Implementar el Repositorio en Infraestructure

Crea `Infraestructure/Repositories/MascotaRepository.cs`:

```csharp
using Domain.Entities;
using Domain.Interfaces;
using Infraestructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Infraestructure.Repositories
{
    public class MascotaRepository : IMascota
    {
        private readonly AppDbContext _appDbContext;

        public MascotaRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task Actualizar(Mascota mascota)
        {
            _appDbContext.Mascotas.Update(mascota);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<Mascota>> All()
        {
            return await _appDbContext.Mascotas.ToListAsync();
        }

        public async Task CrearMascota(Mascota mascota)
        {
            _appDbContext.Mascotas.Add(mascota);
            await _appDbContext.SaveChangesAsync();
        }

        public async Task<Mascota> ObtenerId(Guid Id)
        {
            return await _appDbContext.Mascotas.FindAsync(Id);
        }
    }
}
```

### 6. Crear DTOs para Mascota en Application

Crea `Application/DTOs/MascotaDTOs.cs`:

```csharp
using System;

namespace Application.DTOs
{
    public class MascotaDTOs
    {
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public int Edad { get; set; }
    }
}
```

### 7. Implementar el Caso de Uso para Crear Mascota

Crea `Application/UseCases/CrearMascota.cs`:

```csharp
using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Threading.Tasks;

namespace Application.UseCases
{
    public class CrearMascota
    {
        private readonly IMascota _mascota;

        public CrearMascota(IMascota mascota)
        {
            _mascota = mascota;
        }

        public async Task<Mascota> EjecutarAsync(Mascota mascota)
        {
            ValidarMascota(mascota);
            await _mascota.CrearMascota(mascota);
            return mascota;
        }

        private void ValidarMascota(Mascota mascota)
        {
            if (string.IsNullOrWhiteSpace(mascota.Nombre))
            {
                throw new ArgumentException("El nombre de la mascota es obligatorio");
            }
            if (string.IsNullOrWhiteSpace(mascota.Tipo))
            {
                throw new ArgumentException("El tipo de mascota es obligatorio");
            }
            if (mascota.Edad < 0)
            {
                throw new ArgumentException("La edad debe ser un número positivo");
            }
        }
    }
}
```

### 8. Actualizar el Perfil de Mapeo

Modifica `Application/Mapping/MappingProfile.cs` para incluir el mapeo de Mascota:

```csharp
using Application.DTOs;
using Domain.Entities;
using AutoMapper;

namespace Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Autor, AutorDTOs>().ReverseMap();
            CreateMap<Libro, LibroDTOs>().ForMember(dest => dest.Autor, opt => opt.MapFrom(src => src.Autor)).ReverseMap();
            CreateMap<Mascota, MascotaDTOs>().ReverseMap(); // Nueva línea
        }
    }
}
```

### 9. Crear el Controlador en WebApi

Crea `WebApi/Controllers/MascotaController.cs`:

```csharp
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
```

### 10. Registrar Dependencias en Program.cs

Asegúrate de que las dependencias estén registradas en `WebApi/Program.cs`. Deberían estar incluidas automáticamente si sigues el patrón existente, pero verifica que el repositorio y el caso de uso estén registrados.

Ejemplo de registro (si no está):

```csharp
builder.Services.AddScoped<IMascota, MascotaRepository>();
builder.Services.AddScoped<CrearMascota>();
```

## Pruebas

Después de implementar todos los pasos:

1. Ejecuta la aplicación WebApi.
2. Usa una herramienta como Postman para probar el endpoint POST `/api/Mascota` con un JSON como:

```json
{
  "nombre": "Firulais",
  "tipo": "Perro",
  "edad": 3
}
```

3. Verifica que la mascota se cree en la base de datos y que los endpoints GET funcionen.

## Notas Adicionales

- Asegúrate de que todas las dependencias estén correctamente inyectadas.
- Si encuentras errores de compilación, verifica los namespaces y referencias entre proyectos.
- Para funcionalidades adicionales (actualizar, eliminar), implementa los métodos faltantes en el repositorio y controlador siguiendo el mismo patrón.
- Mantén la consistencia con la arquitectura limpia separando responsabilidades en cada capa.