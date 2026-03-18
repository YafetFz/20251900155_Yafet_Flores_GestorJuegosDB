using _20251900155_Yafet_Flores_Gestor_Juegos_DB.Entities;
using _20251900155_Yafet_Flores_Gestor_Juegos_DB.Repositories;

namespace _20251900155_Yafet_Flores_Gestor_Juegos_DB.Service
{
    public class VideoJuegoService
    {
        private readonly IVideoJuegoRepository _repo;

        public VideoJuegoService(IVideoJuegoRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<VideoJuego>> ObtenerTodos()
        {
            return await _repo.GetAll();
        }

        public async Task<VideoJuego> ObtenerPorId(int id)
        {
            return await _repo.GetById(id);
        }

        public async Task Crear(VideoJuego juego)
        {
            if (string.IsNullOrWhiteSpace(juego.Titulo))
                throw new Exception("El título es obligatorio");

            await _repo.Add(juego);
            await _repo.Save();
        }

        public async Task Actualizar(VideoJuego juego)
        {
            _repo.Update(juego);
            await _repo.Save();
        }

        public async Task Eliminar(int id)
        {
            var juego = await _repo.GetById(id);
            if (juego != null)
            {
                _repo.Delete(juego);
                await _repo.Save();
            }
        }
    }
}
