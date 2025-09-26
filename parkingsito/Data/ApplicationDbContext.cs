using Microsoft.EntityFrameworkCore;
using parkingsito.Models;
namespace MyApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }
        
        public DbSet<User> Usuarios { get; set; }
        public DbSet<Parqueo> Parqueos { get; set; }
        public DbSet<Reservas> Reservas { get; set; }
        public DbSet<Tarifario> Tarifas { get; set; }
        public DbSet<Vehiculo> Vehiculos { get; set; }
    }

}
