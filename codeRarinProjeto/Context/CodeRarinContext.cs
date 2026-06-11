using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using codeRarinProjeto.Domains;

namespace codeRarinProjeto.Context;

public partial class CodeRarinContext : DbContext
{
    public CodeRarinContext()
    {
    }

    public CodeRarinContext(DbContextOptions<CodeRarinContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categoria> Categorias { get; set; }

    public virtual DbSet<Roupa> Roupas { get; set; }

    public virtual DbSet<RoupaImagen> RoupaImagens { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Categori__3214EC0795287CF2");
        });

        modelBuilder.Entity<Roupa>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Roupas__3214EC07EA82F81F");

            entity.HasMany(d => d.Categoria).WithMany(p => p.Roupas)
                .UsingEntity<Dictionary<string, object>>(
                    "RoupaCategorium",
                    r => r.HasOne<Categoria>().WithMany()
                        .HasForeignKey("CategoriaId")
                        .HasConstraintName("FK_RoupaCategoria_Categorias"),
                    l => l.HasOne<Roupa>().WithMany()
                        .HasForeignKey("RoupaId")
                        .HasConstraintName("FK_RoupaCategoria_Roupas"),
                    j =>
                    {
                        j.HasKey("RoupaId", "CategoriaId").HasName("PK__RoupaCat__AF9C958A5EB388D0");
                        j.ToTable("RoupaCategoria");
                    });
        });

        modelBuilder.Entity<RoupaImagen>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__RoupaIma__3214EC07CFD348E6");

            entity.HasOne(d => d.Roupa).WithMany(p => p.RoupaImagens).HasConstraintName("FK_RoupaImagens_Roupas");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuarios__3214EC0752ACC166");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
