using Microsoft.EntityFrameworkCore;
using LocadoraCarros.Models;

namespace LocadoraCarros.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Carro> Carros { get; set; }
    }
}