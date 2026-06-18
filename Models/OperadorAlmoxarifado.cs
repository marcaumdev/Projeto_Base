using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Models;

public partial class OperadorAlmoxarifado
{
    public int IdOperador { get; set; }

    public string Tipo { get; set; } = null!;

    public int Quantidade { get; set; }

    public string UsuarioResponsavel { get; set; } = null!;

    public int IdProduto { get; set; }

    public DateTime DatetimeMovimentacao { get; set; }
}
