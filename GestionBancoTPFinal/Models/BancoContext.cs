using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace GestionBancoTPFinal.Models;

public partial class BancoContext : DbContext
{
    public BancoContext()
    {
    }

    public BancoContext(DbContextOptions<BancoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Banco> Bancos { get; set; }

    public virtual DbSet<Credito> Creditos { get; set; }

    public virtual DbSet<Persona> Personas { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Banco>(entity =>
        {
            entity.HasKey(e => e.IdBanco).HasName("PK__Banco__D8FFCB75D75B8324");

            entity.ToTable("Banco");

            entity.HasIndex(e => e.NroSucursal, "UQ__Banco__927BB9345A4A6E5A").IsUnique();

            entity.Property(e => e.IdBanco).HasColumnName("idBanco");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.NroSucursal)
                .HasMaxLength(10)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Credito>(entity =>
        {
            entity.HasKey(e => e.IdCredito).HasName("PK__Credito__1B07C6BBB8280B02");

            entity.ToTable("Credito");

            entity.HasIndex(e => e.NroCredito, "UQ__Credito__AC8533EF1AF9414D").IsUnique();

            entity.Property(e => e.IdCredito).HasColumnName("idCredito");
            entity.Property(e => e.Estado).HasDefaultValue(true);
            entity.Property(e => e.IdPersona).HasColumnName("idPersona");
            entity.Property(e => e.Intereses).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Monto).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.NroCredito)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.IdPersonaNavigation).WithMany(p => p.Creditos)
                .HasForeignKey(d => d.IdPersona)
                .HasConstraintName("FK_Credito_Persona");
        });

        modelBuilder.Entity<Persona>(entity =>
        {
            entity.HasKey(e => e.IdPersona).HasName("PK__Persona__A47881415BF2ED5D");

            entity.ToTable("Persona");

            entity.HasIndex(e => e.Dni, "UQ__Persona__C0308575812E9F9A").IsUnique();

            entity.Property(e => e.IdPersona).HasColumnName("idPersona");
            entity.Property(e => e.Apellido)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Dni)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.Estado).HasDefaultValue(true);
            entity.Property(e => e.IdBanco).HasColumnName("idBanco");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasOne(d => d.IdBancoNavigation).WithMany(p => p.Personas)
                .HasForeignKey(d => d.IdBanco)
                .HasConstraintName("FK_Persona_Banco");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuarios__3214EC07C0019A7C");

            entity.Property(e => e.Passwords).HasMaxLength(100);
            entity.Property(e => e.NombreUsuario)
                .HasMaxLength(100)
                .HasColumnName("Usuario");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
