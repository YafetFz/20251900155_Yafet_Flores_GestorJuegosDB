
using _20251900155_Yafet_Flores_Gestor_Juegos_DB.Entities;
using _20251900155_Yafet_Flores_Gestor_Juegos_DB.Service;
using Microsoft.AspNetCore.Mvc;

namespace _20251900155_Yafet_Flores_Gestor_Juegos_DB.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly CategoriaService _service;

        public CategoriasController(CategoriaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
            => Ok(await _service.ObtenerTodas());

        [HttpPost]
        public async Task<IActionResult> Post(Categoria categoria)
        {
            await _service.Crear(categoria);
            return Ok(categoria);
        }
    }
}
