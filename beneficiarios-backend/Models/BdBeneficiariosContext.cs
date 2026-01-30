using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace beneficiarios_backend.Models;

public partial class BdBeneficiariosContext : DbContext
{
    public BdBeneficiariosContext()
    {
    }

    public BdBeneficiariosContext(DbContextOptions<BdBeneficiariosContext> options)
        : base(options)
    {
    }


    public virtual DbSet<Beneficiario> Beneficiarios { get; set; }

    public virtual DbSet<DocumentoIdentidad> DocumentoIdentidads { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Beneficiario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Benefici__3213E83F83C292FD");

            entity.ToTable("Beneficiario");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Apellidos)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("apellidos");
            entity.Property(e => e.DocumentoIdentidadId).HasColumnName("documentoIdentidadId");
            entity.Property(e => e.FechaNacimiento).HasColumnName("fechaNacimiento");
            entity.Property(e => e.Nombres)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombres");
            entity.Property(e => e.NumeroDocumento)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("numeroDocumento");
            entity.Property(e => e.Sexo)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("sexo");

            entity.HasOne(d => d.DocumentoIdentidad).WithMany(p => p.Beneficiarios)
                .HasForeignKey(d => d.DocumentoIdentidadId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_beneficiario_documentoIdentidad");
        });

        modelBuilder.Entity<DocumentoIdentidad>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Document__3213E83FE98D53AF");

            entity.ToTable("DocumentoIdentidad");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Abreviatura)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("abreviatura");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Longitud).HasColumnName("longitud");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.Pais)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("pais");
            entity.Property(e => e.SoloNumeros)
                .HasDefaultValue(true)
                .HasColumnName("soloNumeros");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
