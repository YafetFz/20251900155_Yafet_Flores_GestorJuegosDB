using _20251900155_Yafet_Flores_Gestor_Juegos_DB.Data;
using _20251900155_Yafet_Flores_Gestor_Juegos_DB.Entities;
using Microsoft.EntityFrameworkCore;

namespace _20251900155_Yafet_Flores_Gestor_Juegos_DB.Repositories
{
    public class VideoJuegoRepository : IVideoJuegoRepository
    {
        private readonly GestionDbContext _context;

        public VideoJuegoRepository(GestionDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<VideoJuego>> GetAll()
        {
            return await _context.VideoJuegos.ToListAsync();
        }

        public async Task<VideoJuego> GetById(int id)
        {
            return await _context.VideoJuegos.FindAsync(id);
        }

        public async Task Add(VideoJuego juego)
        {
            await _context.VideoJuegos.AddAsync(juego);
        }

        public void Update(VideoJuego juego)
        {
            _context.VideoJuegos.Update(juego);
        }

        public void Delete(VideoJuego juego)
        {
            _context.VideoJuegos.Remove(juego);
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }
    }
}
