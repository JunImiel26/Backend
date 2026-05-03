using Cinema.Aplicattion.DTos.Pelicula;
using Cinema.Aplicattion.Interface.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Cinema.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PeliculaController : ControllerBase
    {
        
       
            private readonly IPeliculaService _peliculaService;

            public PeliculaController(IPeliculaService peliculaService)
            {
                _peliculaService = peliculaService;
            }

            [HttpGet]
            public async Task<ActionResult<ICollection<PeliculaDto>>> ObtenerTodos()
            {
                var peliculas = await _peliculaService.ObtenerTodasAsync();

                if (peliculas == null || !peliculas.Any())
                    return NotFound("No hay películas registradas");

                return Ok(peliculas);
            }

            [HttpGet("{id:int}", Name = "ObtenerPeliculaPorId")]
            public async Task<ActionResult<PeliculaDto>> ObtenerPorId(int id)
            {
                var pelicula = await _peliculaService.ObtenerPorId(id);

                if (pelicula == null)
                    return NotFound($"No se encontró la película con id {id}");

                return Ok(pelicula);
            }

            [HttpPost]
            public async Task<ActionResult<PeliculaDto>> Crear([FromBody] PeliculaCrearDto dto)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var nuevaPelicula = await _peliculaService.CrearAsync(dto);

                return CreatedAtRoute(
                    "ObtenerPeliculaPorId",
                    new { id = nuevaPelicula.Id },
                    nuevaPelicula
                );
            }

            [HttpPut("{id:int}")]
            public async Task<IActionResult> Actualizar(int id, [FromBody] PeliculaActualizarDto dto)
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                await _peliculaService.ActualizarAsync(id, dto);

                return NoContent();
            }

            [HttpDelete("{id:int}")]
            public async Task<IActionResult> Eliminar(int id)
            {
                await _peliculaService.EliminarAsync(id);
                return NoContent();
            }
    }


}

