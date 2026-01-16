using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.UseCases
{
    public class CrearMascota
    {
        private readonly IMascota _mascota_repository;
        public CrearMascota(IMascota mascota)
        {
            _mascota_repository = mascota;
        }


        public async Task<Mascota> EjecutarAsync(Mascota mascota)
        {
            ValidarMascota(mascota);
            await _mascota_repository.CrearMascota(mascota);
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

