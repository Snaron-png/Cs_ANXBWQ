using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Cs_ANXBWQ.Models;

public partial class TuraDbContext : DbContext
{
    public TuraDbContext()
    {
    }

    public TuraDbContext(DbContextOptions<TuraDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Hut> Huts { get; set; }

    public virtual DbSet<Region> Regions { get; set; }

    public virtual DbSet<Trail> Trails { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=tcp:turadb.database.windows.net,1433;Initial Catalog=Tura-DB;Persist Security Info=False;User ID=turaapp;Password=_ABC12345_;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connect Timeout=60;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Hut>(entity =>
        {
            entity.HasIndex(e => e.RegionId, "IX_Huts_RegionId");

            entity.Property(e => e.Lat).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.Lon).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.Phone).HasMaxLength(30);

            entity.HasOne(d => d.Region).WithMany(p => p.Huts)
                .HasForeignKey(d => d.RegionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Huts_Regions");
        });

        modelBuilder.Entity<Region>(entity =>
        {
            entity.HasIndex(e => e.Name, "UQ_Regions_Name").IsUnique();

            entity.Property(e => e.CenterLat).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.CenterLon).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.County).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Trail>(entity =>
        {
            entity.HasIndex(e => e.RegionId, "IX_Trails_RegionId");

            entity.HasIndex(e => e.OsmId, "UQ_Trails_OsmId").IsUnique();

            entity.Property(e => e.LengthKm).HasColumnType("decimal(6, 2)");
            entity.Property(e => e.MarkCode).HasMaxLength(20);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.StartLat).HasColumnType("decimal(9, 6)");
            entity.Property(e => e.StartLon).HasColumnType("decimal(9, 6)");

            entity.HasOne(d => d.Region).WithMany(p => p.Trails)
                .HasForeignKey(d => d.RegionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Trails_Regions");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
