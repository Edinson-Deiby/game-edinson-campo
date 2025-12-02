using Microsoft.EntityFrameworkCore;
using RockPaperScissors.Domain.Entities;

namespace RockPaperScissors.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Player> Players => Set<Player>();
        public DbSet<Game> Games => Set<Game>();
        public DbSet<Round> Rounds => Set<Round>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configurar Player
            modelBuilder.Entity<Player>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.FullName).IsRequired().HasMaxLength(100);
            });

            // Configurar Game
            modelBuilder.Entity<Game>(entity =>
            {
                entity.HasKey(g => g.Id);
                entity.Property(g => g.Status).IsRequired().HasConversion<string>();
                entity.Property(g => g.WinnerId).IsRequired(false); // Puede ser null

                entity.HasOne<Player>()
                    .WithMany()
                    .HasForeignKey(g => g.Player1Id)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne<Player>()
                    .WithMany()
                    .HasForeignKey(g => g.Player2Id)
                    .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne<Player>()
                    .WithMany()
                    .HasForeignKey(g => g.WinnerId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            // Configurar Round
            modelBuilder.Entity<Round>(entity =>
            {
                entity.HasKey(r => r.Id);

                // Guardar los enums como string para mantener consistencia con Result
                entity.Property(r => r.Result).HasConversion<string>();
                entity.Property(r => r.Player1Move).HasConversion<string?>().IsRequired(false);
                entity.Property(r => r.Player2Move).HasConversion<string?>().IsRequired(false);

                // Asegurar RoundNumber como int (no conversion) y requerido
                entity.Property(r => r.RoundNumber).IsRequired();

                entity.HasIndex(r => new { r.GameId, r.RoundNumber }).IsUnique(); // Evita duplicados

                entity.HasOne<Game>()
                    .WithMany(g => g.Rounds)
                    .HasForeignKey(r => r.GameId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            base.OnModelCreating(modelBuilder);
        }
    }


}
