using System;
using System.Collections.Generic;
using ApiEmprestimoLivros.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiEmprestimoLivros.Context;

public partial class BibliotecaContext : DbContext
{
    public BibliotecaContext()
    {
    }

    public BibliotecaContext(DbContextOptions<BibliotecaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Livro> Livros { get; set; }

    public virtual DbSet<LivroClienteEmprestimo> LivroClienteEmprestimos { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlite("Data Source=C:\\Dados\\Curso\\teste\\EmprestimoLivro.db");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("cliente");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CliBairro).HasColumnName("cliBairro");
            entity.Property(e => e.CliCidade).HasColumnName("cliCidade");
            entity.Property(e => e.CliEndereco).HasColumnName("cliEndereco");
            entity.Property(e => e.CliNome).HasColumnName("cliNome");
            entity.Property(e => e.CliNumero).HasColumnName("cliNumero");
            entity.Property(e => e.CliTelefoneCelular).HasColumnName("cliTelefoneCelular");
            entity.Property(e => e.CliTelefoneFixo).HasColumnName("cliTelefoneFixo");
            entity.Property(e => e.Email).HasColumnName("email");
        });

        modelBuilder.Entity<Livro>(entity =>
        {
            entity.ToTable("livro");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.LivroAnoPublicacao).HasColumnName("livroAnoPublicacao");
            entity.Property(e => e.LivroAutor).HasColumnName("livroAutor");
            entity.Property(e => e.LivroEdicao).HasColumnName("livroEdicao");
            entity.Property(e => e.LivroEditora).HasColumnName("livroEditora");
            entity.Property(e => e.LivroNome).HasColumnName("livroNome");
        });

        modelBuilder.Entity<LivroClienteEmprestimo>(entity =>
        {
            entity.ToTable("livro_cliente_emprestimo");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.LceEntregue).HasColumnName("lceEntregue");
            entity.Property(e => e.LceclienteId).HasColumnName("lcecliente_id");
            entity.Property(e => e.LcedataEmprestimo).HasColumnName("lcedata_emprestimo");
            entity.Property(e => e.LcedataEntrega).HasColumnName("lcedata_entrega");
            entity.Property(e => e.LcelivroId).HasColumnName("lcelivro_id");

            entity.HasOne(d => d.Lcecliente).WithMany(p => p.LivroClienteEmprestimos).HasForeignKey(d => d.LceclienteId);

            entity.HasOne(d => d.Lcelivro).WithMany(p => p.LivroClienteEmprestimos).HasForeignKey(d => d.LcelivroId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
