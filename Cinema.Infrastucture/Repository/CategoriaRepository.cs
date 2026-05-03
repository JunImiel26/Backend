using Cinema.Aplicattion.Interface.Repository;
using Cinema.Domain.Entities;
using Cinema.Infrastucture.Data;
using Microsoft.EntityFrameworkCore;

namespace Cinema.Infrastucture.Repository
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoriaRepository (ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task ActualizarAsync(Categoria categoria)
        {
           _context.Categorias.Update(categoria);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Categoria>> BuscarCategoriaAsync(string nombre)
        {
            var query = _context.Categorias
                 .AsNoTracking().
                  AsQueryable();

            if (!string.IsNullOrWhiteSpace(nombre))
            {

                var busqueda = nombre.Trim().ToLower();
                query = query.Where(c => c.NombreCategoria.ToLower().Contains(busqueda));


            }
            return await _context.Categorias
                .OrderBy(c => c.NombreCategoria)
                .ToListAsync();


        }

        public async Task CrearAsync(Categoria categoria)
        {
            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();
        }

        public async Task EliminarAsync(int id)
        {
            await _context.Categorias.Where(c => c.Id == id).ExecuteDeleteAsync();
            
        }

        public Task<bool> ExisteNombreAsync(string nombre)
        {
            var nombreNormalizado = nombre.Trim().ToLower();

            return _context.Categorias.AnyAsync(c => c.NombreCategoria.Trim().ToLower() == nombreNormalizado);
        }

        public async Task<IEnumerable<Categoria>> ObtenerTodasAsync()
        {
            return await _context.Categorias.ToListAsync();
        }

        public async Task<Categoria?> ObterPorIdAsync(int id)
        {
            return await _context.Categorias.FirstOrDefaultAsync(c => c.Id == id);
        }

        
    }
}
