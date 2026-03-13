using System;
using System.Collections.Generic;

namespace ApiEmprestimoLivros.Models;

public partial class LivroClienteEmprestimo
{
    public int Id { get; set; }

    public int? LceclienteId { get; set; }

    public int? LcelivroId { get; set; }

    public string? LcedataEmprestimo { get; set; }

    public string? LcedataEntrega { get; set; }

    public int? LceEntregue { get; set; }

    public virtual Cliente? Lcecliente { get; set; }

    public virtual Livro? Lcelivro { get; set; }
}
