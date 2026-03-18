
using _20251900155_Yafet_Flores_Gestor_Juegos_DB.Entities;
using _20251900155_Yafet_Flores_Gestor_Juegos_DB.Service;
using Microsoft.AspNetCore.Mvc;

namespace _20251900155_Yafet_Flores_Gestor_Juegos_DB.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class VideoJuegosController : ControllerBase
    {
        private readonly VideoJuegoService _service;

        public VideoJuegosController(VideoJuegoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
            => Ok(await _service.ObtenerTodos());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
            => Ok(await _service.ObtenerPorId(id));

        [HttpPost]
        public async Task<IActionResult> Post(VideoJuego juego)
        {
            await _service.Crear(juego);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Put(VideoJuego juego)
        {
            await _service.Actualizar(juego);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.Eliminar(id);
            return Ok();
        }
    }
}
