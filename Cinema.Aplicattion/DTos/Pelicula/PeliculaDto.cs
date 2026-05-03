

namespace Cinema.Aplicattion.DTos.Pelicula
{
    public class PeliculaDto
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = null!;

        public string Descripcion { get; set; } = null!;

        public int DuracionMinutos { get; set; }

        public int CategoriaId { get; set; }

    }
}
