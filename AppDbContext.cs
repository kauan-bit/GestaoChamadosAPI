using GestaoChamadosAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace GestaoChamadosAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Chamado> Chamados { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Faq> Faqs { get; set; }
        // Adicione aqui outros DbSet (tabelas) conforme precisar
    }
}
