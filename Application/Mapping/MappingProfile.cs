using Application.DTOs;
using Domain.Entities;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Mapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile() {
            CreateMap<Autor, AutorDTOs>().ReverseMap();
            CreateMap<Libro, LibroDTOs>().ForMember(dest => dest.Autor, opt => opt.MapFrom(src => src.Autor)).ReverseMap();
            CreateMap<Mascota, MascotaDTOs>().ReverseMap();
            CreateMap<Trabajador, TrabajadorDTOs>().ReverseMap();

        }
    }
}
