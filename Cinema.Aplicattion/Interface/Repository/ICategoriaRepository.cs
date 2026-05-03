
using Cinema.Aplicattion.DTos.Categoria;
using Cinema.Domain.Entities;

namespace Cinema.Aplicattion.Interface.Repository
{
    public interface ICategoriaRepository
    {


        Task<Categoria?> ObterPorIdAsync(int id);
        Task<IEnumerable<Categoria>> ObtenerTodasAsync();
        Task<IEnumerable<Categoria>> BuscarCategoriaAsync(string nombre);
        Task<bool> ExisteNombreAsync(string nombre);

        Task CrearAsync(Categoria categoria);
        Task ActualizarAsync(Categoria categoria);
        Task EliminarAsync(int id);


    }
}