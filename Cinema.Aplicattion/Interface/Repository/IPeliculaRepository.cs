using Cinema.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema.Aplicattion.Interface.Repository
{
    public interface IPeliculaRepository
    {

        Task<Pelicula> CrearAsync(Pelicula pelicula);

        Task<IEnumerable<Pelicula>> ObtenerTodosAsync();

        Task<Pelicula?> ObtenerPorIdAsync(int id);

        Task<IEnumerable<Pelicula>> BuscarPeliculaAsync(string titulo);

        Task<bool> ExisteTituloAsync(string titulo);
   
        Task<bool> ActualizarAsync(Pelicula pelicula);

        Task<bool> EliminarAsync(int id);
    }
}
