using GS.EcoWork.Models;
using Microsoft.EntityFrameworkCore;

namespace GS.EcoWork.Data
{
    public class EcoWorkContext : DbContext
    {
        public EcoWorkContext(DbContextOptions<EcoWorkContext> options) : base(options)
        {
        }

        public DbSet<EstacaoTrabalho> Estacoes { get; set; }
        public DbSet<Reserva> Reservas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}