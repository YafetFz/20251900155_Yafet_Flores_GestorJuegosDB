using _20251900155_Yafet_Flores_Gestor_Juegos_DB.Entities;

namespace _20251900155_Yafet_Flores_Gestor_Juegos_DB.Repositories
{
    public interface IVideoJuegoRepository
    {
        Task<IEnumerable<VideoJuego>> GetAll();
        Task<VideoJuego> GetById(int id);
        Task Add(VideoJuego juego);
        void Update(VideoJuego juego);
        void Delete(VideoJuego juego);
        Task Save();
    }
}
