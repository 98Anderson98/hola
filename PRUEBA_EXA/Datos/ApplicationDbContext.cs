using Microsoft.EntityFrameworkCore;
using PRUEBA_EXA.Models;

namespace PRUEBA_EXA.Datos
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Categoria> Categoria { get; set; }
    }
}
