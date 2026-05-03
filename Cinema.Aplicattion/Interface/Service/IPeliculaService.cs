using Cinema.Aplicattion.DTos.Pelicula;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema.Aplicattion.Interface.Service
{
   public interface IPeliculaService
    {
        Task<PeliculaDto?> ObtenerPorId(int id);

        Task<IEnumerable<PeliculaDto>> ObtenerTodasAsync();

        Task<IEnumerable<PeliculaDto>> BuscarPeliculaAsync(string titulo);

        Task<PeliculaDto> CrearAsync(PeliculaCrearDto dto);

        Task<PeliculaDto> ActualizarAsync(int id, PeliculaActualizarDto dto);

        Task EliminarAsync(int id);
    }
}

