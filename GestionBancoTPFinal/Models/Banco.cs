using System;
using System.Collections.Generic;

namespace GestionBancoTPFinal.Models;

public partial class Banco
{
    public int IdBanco { get; set; }

    public string? NroSucursal { get; set; }

    public string? Nombre { get; set; }

    public virtual ICollection<Persona> Personas { get; set; } = new List<Persona>();
}
