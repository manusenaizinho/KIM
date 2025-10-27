using Microsoft.EntityFrameworkCore;
using rotina_2710.Models;

namespace rotina_2710.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Contato> Contatos { get; set; }
    }
}