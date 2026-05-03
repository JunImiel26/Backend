using Cinema.Aplicattion.Interface.Repository;
using Cinema.Domain.Entities;
using Cinema.Infrastucture.Data;
using Microsoft.EntityFrameworkCore;

public class PeliculaRepository : IPeliculaRepository
{
    private readonly ApplicationDbContext _context;

    public PeliculaRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Pelicula> CrearAsync(Pelicula pelicula)
    {
        _context.Peliculas.Add(pelicula);
        await _context.SaveChangesAsync();
        return pelicula;
    }

    public async Task<IEnumerable<Pelicula>> ObtenerTodosAsync()
    {
        return await _context.Peliculas
            .Include(p => p.Categoria) // importante para AutoMapper
            .ToListAsync();
    }

    public async Task<Pelicula?> ObtenerPorIdAsync(int id)
    {
        return await _context.Peliculas
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Pelicula>> BuscarPeliculaAsync(string titulo)
    {
        var query = _context.Peliculas
            .Include(p => p.Categoria)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(titulo))
        {
            var busqueda = titulo.Trim().ToLower();
            query = query.Where(p => p.Titulo.ToLower().Contains(busqueda));
        }

        return await query
            .OrderBy(p => p.Titulo)
            .ToListAsync();
    }

    public Task<bool> ExisteTituloAsync(string titulo)
    {
        var tituloNormalizado = titulo.Trim().ToLower();

        return _context.Peliculas
            .AnyAsync(p => p.Titulo.Trim().ToLower() == tituloNormalizado);
    }

    public async Task<bool> ActualizarAsync(Pelicula pelicula)
    {
        _context.Peliculas.Update(pelicula);
        return await _context.SaveChangesAsync() > 0;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var filas = await _context.Peliculas
            .Where(p => p.Id == id)
            .ExecuteDeleteAsync();

        return filas > 0;
    }
}
