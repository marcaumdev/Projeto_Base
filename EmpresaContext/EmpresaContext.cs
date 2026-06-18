using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using estrutura_prova2_saep.Models;

namespace estrutura_prova2_saep.EmpresaContext;

public partial class EmpresaContext : DbContext
{
    public EmpresaContext()
    {
    }

    public EmpresaContext(DbContextOptions<EmpresaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AdmSistema> AdmSistemas { get; set; }

    public virtual DbSet<Movimentacao> Movimentacaos { get; set; }

    public virtual DbSet<OperadorAlmoxarifado> OperadorAlmoxarifados { get; set; }

    public virtual DbSet<Produto> Produtos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=empresa;TrustServerCertificate=True;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AdmSistema>(entity =>
        {
            entity.HasKey(e => e.IdAdm).HasName("PK__AdmSiste__6BE8F80FC388F14E");

            entity.ToTable("AdmSistema");

            entity.Property(e => e.IdAdm).HasColumnName("id_adm");
            entity.Property(e => e.DatetimeMovimentacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("datetime_movimentacao");
            entity.Property(e => e.IdProduto).HasColumnName("id_produto");
            entity.Property(e => e.Tipo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("tipo");
            entity.Property(e => e.UsuarioResponsavel)
                .HasMaxLength(55)
                .IsUnicode(false)
                .HasColumnName("usuario_responsavel");
        });

        modelBuilder.Entity<Movimentacao>(entity =>
        {
            entity.HasKey(e => e.IdMovimentacao).HasName("PK__moviment__A7C9B9D3503EB76D");

            entity.ToTable("movimentacao");

            entity.Property(e => e.IdMovimentacao).HasColumnName("id_movimentacao");
            entity.Property(e => e.DatetimeMovimentacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("datetime_movimentacao");
            entity.Property(e => e.IdProduto).HasColumnName("id_produto");
            entity.Property(e => e.Quantidade).HasColumnName("quantidade");
            entity.Property(e => e.Tipo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("tipo");

            entity.HasOne(d => d.IdProdutoNavigation).WithMany(p => p.Movimentacaos)
                .HasForeignKey(d => d.IdProduto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_movimentacao_produto");
        });

        modelBuilder.Entity<OperadorAlmoxarifado>(entity =>
        {
            entity.HasKey(e => e.IdOperador).HasName("PK__Operador__F46AAEF24B9BDE9A");

            entity.ToTable("OperadorAlmoxarifado");

            entity.Property(e => e.IdOperador).HasColumnName("id_operador");
            entity.Property(e => e.DatetimeMovimentacao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("datetime_movimentacao");
            entity.Property(e => e.IdProduto).HasColumnName("id_produto");
            entity.Property(e => e.Quantidade).HasColumnName("quantidade");
            entity.Property(e => e.Tipo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("tipo");
            entity.Property(e => e.UsuarioResponsavel)
                .HasMaxLength(55)
                .IsUnicode(false)
                .HasColumnName("usuario_responsavel");
        });

        modelBuilder.Entity<Produto>(entity =>
        {
            entity.HasKey(e => e.IdProduto).HasName("PK__produto__BA38A6B8C18333B2");

            entity.ToTable("produto");

            entity.HasIndex(e => e.Nome, "UQ__produto__6F71C0DCCF8AFF30").IsUnique();

            entity.Property(e => e.IdProduto).HasColumnName("id_produto");
            entity.Property(e => e.DataCadastro)
                .HasDefaultValueSql("(CONVERT([date],getdate()))")
                .HasColumnName("data_cadastro");
            entity.Property(e => e.MaximoEstoque).HasColumnName("maximo_estoque");
            entity.Property(e => e.MinimoEstoque).HasColumnName("minimo_estoque");
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nome");
            entity.Property(e => e.QuantidadeEstoque).HasColumnName("quantidade_estoque");
            entity.Property(e => e.ValorUnitario)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("valor_unitario");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
