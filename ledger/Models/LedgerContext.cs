using Microsoft.EntityFrameworkCore;
using System.IO;

namespace ledger.Models
{
    public partial class LedgerContext : DbContext
    {
        public LedgerContext()
        {
        }

        public LedgerContext(DbContextOptions<LedgerContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Cost> Costs { get; set; }
        public virtual DbSet<Income> Incomes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // 数据库文件在 exe 同目录
                string dbPath = "ledger.db";
                optionsBuilder.UseSqlite($"Data Source={dbPath}");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cost>(entity =>
            {
                entity.HasKey(e => e.Id); 
                entity.ToTable("costs");
                entity.Property(e => e.Name)
                      .HasMaxLength(50);
                entity.Property(e => e.Much);
                entity.Property(e => e.Dateee)
                      .HasColumnName("dateee");
            });

            modelBuilder.Entity<Income>(entity =>
            {
                entity.HasKey(e => e.Id);     
                entity.ToTable("income");
                entity.Property(e => e.Name)
                      .HasMaxLength(50);
                entity.Property(e => e.Much);
                entity.Property(e => e.Dateee)
                      .HasColumnName("dateee");
            });
        }
    }
}