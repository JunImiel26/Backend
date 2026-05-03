
using System;
using System.Collections.Generic;
using System.Text;

namespace Cinema.Domain.Entities
{
    public class Pelicula
    {
        public int Id { get; set; }
        public string Titulo { get; set; }= null!;
        public string Descripcion { get; set; } = null!;
        public DateOnly FechaLanzamiento { get; set; } 
        public int DuracionMinutos { get; set; } 
        public int CategoriaId { get; set; }    
        public Categoria Categoria { get; set; } = null!;
        public string ImagenUrl { get; set; } = null!;
        public DateOnly FechaRegistro { get; private set; } = DateOnly.FromDateTime(DateTime.Now);
    }
}
