
namespace _20251900155_Yafet_Flores_Gestor_Juegos_DB.Entities
{
    public class VideoJuego
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Desarrolladora { get; set; }
        public decimal Precio { get; set; }
        public bool Activo { get; set; } = true;

        public int CategoriaId { get; set; }
        public Categoria Categoria { get; set; }
    }
}
