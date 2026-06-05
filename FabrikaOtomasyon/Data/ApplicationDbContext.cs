using Microsoft.EntityFrameworkCore;
using FabrikaOtomasyon.Models;

namespace FabrikaOtomasyon.Data
{
    public class ApplicationDbContext : DbContext 
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Makine> Makineler { get; set; }
        public DbSet<Alarm> Alarmlar { get; set; }
        public DbSet<UretimEmri> UretimEmirleri { get; set; }
        public DbSet<SensorVerisi> SensorVerileri { get; set; }
        public DbSet<Calisan> Calisanlar { get; set; }
        public DbSet<Vardiya> Vardiyalar { get; set; }
        public DbSet<BakimGecmisi> BakimGecmisleri { get; set; }
        public DbSet<SistemLogu> SistemLoglari { get; set; }
       
        public DbSet<Urun> Urunler { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Makine>().ToTable("Makineler", tb => tb.HasTrigger("TRG_Makineler_IslemLogu"));
            modelBuilder.Entity<Alarm>().ToTable("Alarmlar", tb => tb.HasTrigger("TRG_Alarmlar_IslemLogu"));
            modelBuilder.Entity<BakimGecmisi>().ToTable("BakimGecmisi", tb => tb.HasTrigger("TRG_BakimGecmisi"));
            modelBuilder.Entity<Calisan>().ToTable("Calisanlar", tb => tb.HasTrigger("TRG_Calisanlar_IslemLogu"));
            modelBuilder.Entity<SensorVerisi>().ToTable("SensorVerileri", tb => tb.HasTrigger("TRG_SensorVerileri_IslemLogu"));
            modelBuilder.Entity<UretimEmri>().ToTable("UretimEmirleri", tb => tb.HasTrigger("TRG_UretimEmirleri"));
            modelBuilder.Entity<Urun>().ToTable("Urunler", tb => tb.HasTrigger("TRG_Urunler"));
            modelBuilder.Entity<Vardiya>().ToTable("Vardiyalar", tb => tb.HasTrigger("TRG_Vardiyalar"));

        }
    }
}