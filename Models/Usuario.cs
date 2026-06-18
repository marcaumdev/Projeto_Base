using System;
using System.Collections.Generic;

namespace estrutura_prova2_saep.Models;

public partial class Usuario
{
    public string IdUsuario { get; set; } = null!;

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Administrador { get; set; } = null!;
}
