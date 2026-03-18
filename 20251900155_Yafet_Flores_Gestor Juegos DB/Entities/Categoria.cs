
namespace _20251900155_Yafet_Flores_Gestor_Juegos_DB.Entities
{
    public class Categoria
    {
        public int Id { get; set; }
        public string NombreCategoria { get; set; }
        public bool Activo { get; set; } = true;

        public ICollection<VideoJuego> VideoJuegos { get; set; }
    }
}
