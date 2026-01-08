using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ledger.Models;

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
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\chives.liu\\source\\repos\\ledger\\ledger\\Database.mdf;Integrated Security=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cost>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__costs__3214EC07E5A01913");

            entity.ToTable("costs");

            entity.Property(e => e.Dateee)
                .HasColumnType("date")
                .HasColumnName("dateee");
            entity.Property(e => e.Much).HasColumnName("much");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Income>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__income__3214EC07963C3B3D");

            entity.ToTable("income");

            entity.Property(e => e.Dateee)
                .HasColumnType("date")
                .HasColumnName("dateee");
            entity.Property(e => e.Much).HasColumnName("much");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasColumnName("name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
