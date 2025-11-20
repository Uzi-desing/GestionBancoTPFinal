using System;
using System.Collections.Generic;

namespace GestionBancoTPFinal.Models;

public partial class Usuario
{
    public int Id { get; set; }

    public string? NombreUsuario { get; set; }

    public string? Passwords { get; set; }

}
