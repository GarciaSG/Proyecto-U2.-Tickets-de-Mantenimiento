using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;
using SistemaReportes_API.Models;

namespace SistemaReportes_API.Data;

public partial class SistemareportesmantenimientoContext : DbContext
{
    public SistemareportesmantenimientoContext()
    {
    }

    public SistemareportesmantenimientoContext(DbContextOptions<SistemareportesmantenimientoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Comentario> Comentario { get; set; }

    public virtual DbSet<Cuenta> Cuenta { get; set; }

    public virtual DbSet<Historialreporte> Historialreporte { get; set; }

    public virtual DbSet<Lugar> Lugar { get; set; }

    public virtual DbSet<Refreshtoken> Refreshtoken { get; set; }

    public virtual DbSet<Reporte> Reporte { get; set; }

    public virtual DbSet<Tipoproblema> Tipoproblema { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;database=sistemareportesmantenimiento;user=root;password=root", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.46-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_as_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Comentario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("comentario");

            entity.HasIndex(e => e.IdCuentaAutor, "IdCuentaAutor");

            entity.HasIndex(e => e.IdReporte, "IdReporte");

            entity.Property(e => e.FechaComentario)
                .HasDefaultValueSql("utc_timestamp(3)")
                .HasColumnType("datetime(3)");
            entity.Property(e => e.Texto).HasMaxLength(500);

            entity.HasOne(d => d.IdCuentaAutorNavigation).WithMany(p => p.Comentario)
                .HasForeignKey(d => d.IdCuentaAutor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("comentario_ibfk_2");

            entity.HasOne(d => d.IdReporteNavigation).WithMany(p => p.Comentario)
                .HasForeignKey(d => d.IdReporte)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("comentario_ibfk_1");
        });

        modelBuilder.Entity<Cuenta>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("cuenta");

            entity.HasIndex(e => e.Identificador, "Identificador").IsUnique();

            entity.HasIndex(e => e.TipoCuentaUnica, "TipoCuentaUnica").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValueSql("'1'");
            entity.Property(e => e.DebeCambiarPassword).HasDefaultValueSql("'1'");
            entity.Property(e => e.Identificador).HasMaxLength(120);
            entity.Property(e => e.PasswordHash).HasMaxLength(512);
            entity.Property(e => e.TipoCuentaUnica).HasComputedColumnSql("case when (`TipoCuenta` in (1,2)) then `TipoCuenta` end", true);
        });

        modelBuilder.Entity<Historialreporte>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("historialreporte");

            entity.HasIndex(e => e.IdCuentaAutor, "IdCuentaAutor");

            entity.HasIndex(e => e.IdReporte, "IdReporte");

            entity.Property(e => e.FechaEvento)
                .HasDefaultValueSql("utc_timestamp(3)")
                .HasColumnType("datetime(3)");
            entity.Property(e => e.ValorAnterior).HasMaxLength(120);
            entity.Property(e => e.ValorNuevo).HasMaxLength(120);

            entity.HasOne(d => d.IdCuentaAutorNavigation).WithMany(p => p.Historialreporte)
                .HasForeignKey(d => d.IdCuentaAutor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("historialreporte_ibfk_2");

            entity.HasOne(d => d.IdReporteNavigation).WithMany(p => p.Historialreporte)
                .HasForeignKey(d => d.IdReporte)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("historialreporte_ibfk_1");
        });

        modelBuilder.Entity<Lugar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("lugar");

            entity.HasIndex(e => e.Nombre, "Nombre").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValueSql("'1'");
            entity.Property(e => e.Nombre).HasMaxLength(120);
        });

        modelBuilder.Entity<Refreshtoken>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("refreshtoken");

            entity.HasIndex(e => e.IdCuenta, "IdCuenta");

            entity.HasIndex(e => e.TokenHash, "TokenHash").IsUnique();

            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("utc_timestamp(3)")
                .HasColumnType("datetime(3)");
            entity.Property(e => e.FechaExpiracion).HasColumnType("datetime(3)");
            entity.Property(e => e.TokenHash).HasMaxLength(36);

            entity.HasOne(d => d.IdCuentaNavigation).WithMany(p => p.Refreshtoken)
                .HasForeignKey(d => d.IdCuenta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("refreshtoken_ibfk_1");
        });

        modelBuilder.Entity<Reporte>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("reporte");

            entity.HasIndex(e => e.IdCuenta, "IdCuenta");

            entity.HasIndex(e => e.IdLugar, "IdLugar");

            entity.HasIndex(e => e.IdTipoProblema, "IdTipoProblema");

            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.Estado).HasDefaultValueSql("'1'");
            entity.Property(e => e.FechaCierreActual).HasColumnType("datetime(3)");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("utc_timestamp(3)")
                .HasColumnType("datetime(3)");
            entity.Property(e => e.FechaReaperturaActual).HasColumnType("datetime(3)");
            entity.Property(e => e.FechaResolucionActual).HasColumnType("datetime(3)");

            entity.HasOne(d => d.IdCuentaNavigation).WithMany(p => p.Reporte)
                .HasForeignKey(d => d.IdCuenta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("reporte_ibfk_3");

            entity.HasOne(d => d.IdLugarNavigation).WithMany(p => p.Reporte)
                .HasForeignKey(d => d.IdLugar)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("reporte_ibfk_2");

            entity.HasOne(d => d.IdTipoProblemaNavigation).WithMany(p => p.Reporte)
                .HasForeignKey(d => d.IdTipoProblema)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("reporte_ibfk_1");
        });

        modelBuilder.Entity<Tipoproblema>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("tipoproblema");

            entity.HasIndex(e => e.Nombre, "Nombre").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValueSql("'1'");
            entity.Property(e => e.Nombre).HasMaxLength(120);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
