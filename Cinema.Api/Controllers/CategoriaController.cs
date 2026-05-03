using Cinema.Aplicattion.DTos.Categoria;
using Cinema.Aplicattion.Interface.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.ObjectModel;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Cinema.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriaController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet]
        public async Task<ActionResult<ICollection<CategoriaDto>>> Obtenertodos()
        {
            var categorias = await _categoriaService.ObtenerTodasAsync();
            if (categorias == null || !categorias.Any())
                return NotFound("No hay categorias registradas");

            return Ok(categorias);
        }
        [HttpGet("{id:int}", Name = "ObtenerPorId")]
        public async Task<ActionResult<CategoriaDto>> ObtenerPorId(int id)
        {
            var categoria = await _categoriaService.ObterPorId(id);
            return Ok(categoria);
        }

        [HttpPost]
        public async Task<ActionResult<CategoriaDto>> Crear([FromBody] CategoriaCrearDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var nuevaCategoria = await _categoriaService.CrearAsync(dto);
            return CreatedAtAction("ObtenerPorId", new { id = nuevaCategoria.Id }, nuevaCategoria);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<CategoriaDto>> Actualizar(int id, [FromBody] CategoriaActualizarDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            await _categoriaService.ActualizarAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _categoriaService.EliminarAsync(id);
            return NoContent();
        }
    }
}
