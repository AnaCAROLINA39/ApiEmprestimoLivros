using System;
using System.Collections.Generic;

namespace ApiEmprestimoLivros.Models;

public partial class Livro
{
    public int Id { get; set; }

    public string LivroNome { get; set; } = null!;

    public string? LivroAutor { get; set; }

    public string? LivroEditora { get; set; }

    public int? LivroAnoPublicacao { get; set; }

    public int? LivroEdicao { get; set; }

    public virtual ICollection<LivroClienteEmprestimo> LivroClienteEmprestimos { get; set; } = new List<LivroClienteEmprestimo>();
}
