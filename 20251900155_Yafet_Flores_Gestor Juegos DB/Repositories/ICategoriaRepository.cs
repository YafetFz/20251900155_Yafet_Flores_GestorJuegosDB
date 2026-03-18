using _20251900155_Yafet_Flores_Gestor_Juegos_DB.Entities;

namespace _20251900155_Yafet_Flores_Gestor_Juegos_DB.Repositories
{
    public interface ICategoriaRepository
    {
        Task<IEnumerable<Categoria>> GetAll();
        Task Add(Categoria categoria);
        Task Save();
    }
}
