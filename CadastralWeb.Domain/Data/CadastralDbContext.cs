using CadastralWeb.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CadastralWeb.Domain.Data
{
    // Наследуемся от IdentityDbContext для поддержки пользователей и ролей
    // IdentityUser - стандартный класс пользователя, IdentityRole - роль, string - тип ключа (GUID)
    public class CadastralDbContext : IdentityDbContext<IdentityUser, IdentityRole, string>
    {
        public CadastralDbContext(DbContextOptions<CadastralDbContext> options)
            : base(options)
        {
        }

        public DbSet<Region> Regions { get; set; }
        public DbSet<RealEstateType> RealEstateTypes { get; set; }
        public DbSet<DocumentType> DocumentTypes { get; set; }
        public DbSet<ValuationParameter> ValuationParameters { get; set; }
        public DbSet<RealEstateObject> RealEstateObjects { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<Valuation> Valuations { get; set; }
        public DbSet<ValuationParameterLink> ValuationParameterLinks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // ВАЖНО: Вызов base обязателен для настройки таблиц Identity

            // Явное указание имен таблиц
            modelBuilder.Entity<Region>().ToTable("Region");
            modelBuilder.Entity<RealEstateType>().ToTable("RealEstateType");
            modelBuilder.Entity<DocumentType>().ToTable("DocumentType");
            modelBuilder.Entity<ValuationParameter>().ToTable("ValuationParameter");
            modelBuilder.Entity<RealEstateObject>().ToTable("RealEstateObject");
            modelBuilder.Entity<Document>().ToTable("Document");
            modelBuilder.Entity<Valuation>().ToTable("Valuation");
            modelBuilder.Entity<ValuationParameterLink>().ToTable("ValuationParameterLink");

            // Настройка составного ключа для таблицы связей
            modelBuilder.Entity<ValuationParameterLink>()
                .HasKey(vpl => new { vpl.ValuationId, vpl.ParameterId });

            // Настройка каскадного удаления для параметров оценки
            modelBuilder.Entity<ValuationParameterLink>()
                .HasOne(vpl => vpl.Valuation)
                .WithMany(v => v.ParameterLinks)
                .HasForeignKey(vpl => vpl.ValuationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ValuationParameterLink>()
                .HasOne(vpl => vpl.ValuationParameter)
                .WithMany(vp => vp.ValuationLinks)
                .HasForeignKey(vpl => vpl.ParameterId)
                .OnDelete(DeleteBehavior.Cascade);

            // Каскадное удаление документов и оценок при удалении Объекта
            modelBuilder.Entity<RealEstateObject>()
                .HasMany(r => r.Documents)
                .WithOne(d => d.RealEstateObject)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RealEstateObject>()
                .HasMany(r => r.Valuations)
                .WithOne(v => v.RealEstateObject)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}