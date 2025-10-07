using Microsoft.EntityFrameworkCore;
using yout.Models;

namespace yout.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Video> Videos { get; set; }
    }
}
