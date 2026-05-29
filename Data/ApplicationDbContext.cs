using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PokeDexApp.Models;

namespace PokeDexApp.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Pokemon> Pokemons { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<TeamPokemon> TeamPokemons { get; set; }
        public DbSet<BattleResult> BattleResults { get; set; }
        public DbSet<TeamBattleResult> TeamBattleResults { get; set; }
        public DbSet<Favorite> Favorites { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TeamPokemon>()
                .HasOne(tp => tp.Team)
                .WithMany(t => t.TeamPokemons)
                .HasForeignKey(tp => tp.TeamId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TeamPokemon>()
                .HasOne(tp => tp.Pokemon)
                .WithMany(p => p.TeamPokemons)
                .HasForeignKey(tp => tp.PokemonId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TeamPokemon>()
                .HasIndex(tp => new { tp.TeamId, tp.Slot })
                .IsUnique();

            // Relação Favorite -> Pokemon
            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.Pokemon)
                .WithMany()
                .HasForeignKey(f => f.PokemonId)
                .OnDelete(DeleteBehavior.Cascade);

            // Índice único — um utilizador não pode ter o mesmo Pokémon duas vezes nos favoritos
            modelBuilder.Entity<Favorite>()
                .HasIndex(f => new { f.UserId, f.PokemonId })
                .IsUnique();
        }
    }
}
