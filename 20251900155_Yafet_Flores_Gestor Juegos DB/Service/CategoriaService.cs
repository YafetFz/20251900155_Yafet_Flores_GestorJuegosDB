using _20251900155_Yafet_Flores_Gestor_Juegos_DB.Entities;
using _20251900155_Yafet_Flores_Gestor_Juegos_DB.Repositories;

namespace _20251900155_Yafet_Flores_Gestor_Juegos_DB.Service
{
    public class CategoriaService
    {
        private readonly ICategoriaRepository _repo;

        public CategoriaService(ICategoriaRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Categoria>> ObtenerTodas()
        {
            return await _repo.GetAll();
        }

        public async Task Crear(Categoria categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.NombreCategoria))
                throw new Exception("El nombre es obligatorio");

            await _repo.Add(categoria);
            await _repo.Save();
        }
    }
}
