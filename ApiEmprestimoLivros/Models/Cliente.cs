using System;
using System.Collections.Generic;

namespace ApiEmprestimoLivros.Models;

public partial class Cliente
{
    public int Id { get; set; }

    public string CliNome { get; set; } = null!;

    public string? CliEndereco { get; set; }

    public string? CliCidade { get; set; }

    public string? CliBairro { get; set; }

    public int? CliNumero { get; set; }

    public string? CliTelefoneCelular { get; set; }

    public string? CliTelefoneFixo { get; set; }

    public string? Email { get; set; }

    public virtual ICollection<LivroClienteEmprestimo> LivroClienteEmprestimos { get; set; } = new List<LivroClienteEmprestimo>();
}
