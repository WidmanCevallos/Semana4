using Microsoft.EntityFrameworkCore;
using TareaS4.Models.Entidades;

namespace TareaS4.Data
{
    public class DatosDbContext : DbContext
    {
        public DatosDbContext(DbContextOptions<DatosDbContext> options) : base(options) { }

        public DbSet<ZoologicoModel> Zoologicos { get; set; }
        public DbSet<EspecieModel> Especies { get; set; }
        public DbSet<AnimalModel> Animales { get; set; }
        public DbSet<FamiliaModel> Familias { get; set; }
        public DbSet<ContinenteModel> Continentes { get; set; }
        public DbSet<PaisModel> Paises { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ZoologicoModel>()
                .HasOne(z => z.Pais)
                .WithMany(p => p.Zoologicos)
                .HasForeignKey(z => z.PaisId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AnimalModel>()
                .HasOne(a => a.Especie)
                .WithMany(e => e.Animales)
                .HasForeignKey(a => a.EspecieId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AnimalModel>()
                .HasOne(a => a.PaisOrigen)
                .WithMany(p => p.Animales)
                .HasForeignKey(a => a.PaisId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AnimalModel>()
                .HasOne(a => a.Continente)
                .WithMany(c => c.Animales)
                .HasForeignKey(a => a.ContinenteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EspecieModel>()
                .HasOne(e => e.Familia)
                .WithMany(f => f.Especies)
                .HasForeignKey(e => e.FamiliaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AnimalModel>()
                .HasOne(a => a.Zoologico)
                .WithMany(z => z.Animales)
                .HasForeignKey(a => a.ZooId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ZoologicoModel>()
                .Property(z => z.PresupuestoAnual)
                .HasColumnType("decimal(18,2)");
        }
    }
}

