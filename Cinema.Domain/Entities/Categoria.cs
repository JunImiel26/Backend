

namespace Cinema.Domain.Entities
{
    public class Categoria
    {
        public int Id { get; set; }
        public string NombreCategoria { get; set; }= null!;
        public DateOnly FechaRegistro { get; private set; }=DateOnly.FromDateTime(DateTime.Now);

        //propiedad de navegación
        public virtual ICollection<Pelicula> Peliculas { get; set; } = new List<Pelicula>();
    }
}
