

using System.ComponentModel.DataAnnotations;

namespace Cinema.Aplicattion.DTos.Pelicula
{
    public class PeliculaActualizarDto
    {
        [Required(ErrorMessage = "El ID de la película es requerido.")]
        public int Id { get; set; }

        [Required(ErrorMessage = "El título de la película es requerido.")]
        [MaxLength(100, ErrorMessage = "El título no puede exceder los 100 caracteres.")]
        public string Titulo { get; set; } = null!;

        [Required(ErrorMessage = "La descripción es requerida.")]
        [MaxLength(500, ErrorMessage = "La descripción no puede exceder los 500 caracteres.")]
        public string Descripcion { get; set; } = null!;

        [Required(ErrorMessage = "La fecha de lanzamiento es requerida.")]
        public DateOnly FechaLanzamiento { get; set; }

        [Range(1, 500, ErrorMessage = "La duración debe estar entre 1 y 500 minutos.")]
        public int DuracionMinutos { get; set; }

        [Required(ErrorMessage = "La categoría es requerida.")]
        public int CategoriaId { get; set; }

        [Required(ErrorMessage = "La URL de la imagen es requerida.")]
        [MaxLength(300, ErrorMessage = "La URL no puede exceder los 300 caracteres.")]
        public string ImagenUrl { get; set; } = null!;

    }
}
