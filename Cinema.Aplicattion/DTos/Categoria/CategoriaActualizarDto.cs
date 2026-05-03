using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Cinema.Aplicattion.DTos.Categoria
{
    public class CategoriaActualizarDto
    {

        [Required(ErrorMessage = "El nombre de la categoría es requerido.")]
        [MaxLength(40, ErrorMessage = "El nombre de la categoría no puede exceder los 40 caracteres.")]
        public string NombreCategoria { get; set; } = null!;

    }
}
