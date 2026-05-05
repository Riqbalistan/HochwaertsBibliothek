using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using HochwaertsBibliothek.Models;
using HochwaertsBibliothek.Data.Seed;

namespace HochwaertsBibliothek.Data
{
    public class HochwaertsDbContext : IdentityDbContext<ApplicationUser>
    {
        public HochwaertsDbContext(DbContextOptions<HochwaertsDbContext> options)
            : base(options)
        {
        }

        public DbSet<Buch> Buecher { get; set; }
        public DbSet<Verleihobjekt> Verleihobjekte { get; set; }
        public DbSet<Ausleihe> Ausleihen { get; set; }
        public DbSet<Mahnung> Mahnungen { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            //Seed-Daten aktivieren
            BuchSeed.Seed(builder);
        }
    }
}
