
using Cinema.Aplicattion.DTos.Categoria;
using Cinema.Domain.Entities;

namespace Cinema.Aplicattion.Interface.Service
{
    public interface ICategoriaService
    {


        Task<CategoriaDto?> ObterPorId(int id);
        Task<IEnumerable<CategoriaDto>> ObtenerTodasAsync();
        Task<IEnumerable<CategoriaDto>> BuscarCategoriaAsync(string nombre);


        Task<CategoriaDto> CrearAsync(CategoriaCrearDto dto);
        Task<CategoriaDto> ActualizarAsync(int id,CategoriaActualizarDto dto);
        Task EliminarAsync(int id);


       
    }
}
