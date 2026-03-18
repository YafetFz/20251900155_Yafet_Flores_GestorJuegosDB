
using _20251900155_Yafet_Flores_Gestor_Juegos_DB.Data;
using _20251900155_Yafet_Flores_Gestor_Juegos_DB.Entities;
using Microsoft.EntityFrameworkCore;

namespace _20251900155_Yafet_Flores_Gestor_Juegos_DB.Repositories
{
    public class CategoriaRepository : ICategoriaRepository
    {
        private readonly GestionDbContext _context;

        public CategoriaRepository(GestionDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Categoria>> GetAll()
        {
            return await _context.Categorias.ToListAsync();
        }

        public async Task Add(Categoria categoria)
        {
            await _context.Categorias.AddAsync(categoria);
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }
    }
}
