
using _20251900155_Yafet_Flores_Gestor_Juegos_DB.Entities;
using Microsoft.EntityFrameworkCore;


namespace _20251900155_Yafet_Flores_Gestor_Juegos_DB.Data
{
    public class GestionDbContext : DbContext
    {
        public GestionDbContext(DbContextOptions<GestionDbContext> options) : base(options) { }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<VideoJuego> VideoJuegos { get; set; }

    }
}
