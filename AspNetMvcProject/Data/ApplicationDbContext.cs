using Microsoft.EntityFrameworkCore;
using AspNetMvcProject.Models;

namespace AspNetMvcProject.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Veri modelleri
        public DbSet<BursBasvuru> BursBasvurular { get; set; }
        public DbSet<Basvurular> Basvurular { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // BursBasvuru tablosu konfigürasyonu
            modelBuilder.Entity<BursBasvuru>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.GNO).HasColumnType("decimal(3,2)");
                entity.Property(e => e.BasvuruTarihi).HasDefaultValueSql("GETDATE()");
            });

            // Basvurular tablosu konfigürasyonu
            modelBuilder.Entity<Basvurular>(entity =>
            {
                entity.HasKey(e => e.Id);
                
                // Decimal alanlar için precision belirleme
                entity.Property(e => e.AylikToplamGelir)
                    .HasColumnType("decimal(18,2)");
                
                // Enum'ları int olarak saklama
                entity.Property(e => e.VakfikebirDurum)
                    .HasConversion<int>();
                    
                entity.Property(e => e.Sinif)
                    .HasConversion<int?>();
                    
                entity.Property(e => e.NotOrtalama)
                    .HasConversion<int?>();
                    
                entity.Property(e => e.SinifTekrar)
                    .HasConversion<int?>();
                    
                entity.Property(e => e.EvDurum)
                    .HasConversion<int?>();
                    
                entity.Property(e => e.UniversitedeOkuyanKardes)
                    .HasConversion<int?>();
                
                // Default değerler
                entity.Property(e => e.BasvuruTarihi)
                    .HasDefaultValueSql("GETDATE()");
                    
                entity.Property(e => e.BasvuruDurumu)
                    .HasDefaultValue("Beklemede");
                
                // Index'ler
                entity.HasIndex(e => e.TCKimlik)
                    .IsUnique()
                    .HasDatabaseName("IX_Basvurular_TCKimlik");
                    
                entity.HasIndex(e => e.BasvuruTarihi)
                    .HasDatabaseName("IX_Basvurular_BasvuruTarihi");
            });
        }
    }
}