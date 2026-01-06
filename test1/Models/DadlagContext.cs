using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace test1.Models;

public partial class DadlagContext : DbContext
{
    public DadlagContext()
    {
    }

    public DadlagContext(DbContextOptions<DadlagContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Position> Positions { get; set; }

    public virtual DbSet<User> Users { get; set; }
    public object User { get; internal set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=(local);Database=dadlag;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DepId).HasName("PK__Departme__DB9CAA5FFFA3A86A");

            entity.ToTable("Department");

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DepName).HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
        });

        modelBuilder.Entity<Position>(entity =>
        {
            entity.HasKey(e => e.PosId).HasName("PK__Position__67572B9340248C06");

            entity.ToTable("Position");

            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.PositionName).HasMaxLength(100);

            entity.HasOne(d => d.Dep).WithMany(p => p.Positions)
                .HasForeignKey(d => d.DepId)
                .HasConstraintName("FK_Position_Department");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4C9D972DCE");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D10534286FD812").IsUnique();

            entity.HasIndex(e => e.UserName, "UQ__Users__C9F284569F7AD3E5").IsUnique();

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.LastLogin).HasColumnType("datetime");
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.PasswordHash).HasMaxLength(64);
            entity.Property(e => e.UserName).HasMaxLength(50);

            entity.HasOne(d => d.Dep).WithMany(p => p.Users)
                .HasForeignKey(d => d.DepId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_Department");

            entity.HasOne(d => d.Pos).WithMany(p => p.Users)
                .HasForeignKey(d => d.PosId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_Position");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
