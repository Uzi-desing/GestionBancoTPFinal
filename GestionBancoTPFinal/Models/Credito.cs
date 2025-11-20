using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GestionBancoTPFinal.Models;

public partial class Credito
{
    public int IdCredito { get; set; }

    public string? NroCredito { get; set; }
    [Required (ErrorMessage = "El Campo Monto es requerido")]
    public decimal Monto { get; set; }
    [Required(ErrorMessage = "El Campo Interes es requerido")]
    public decimal? Intereses { get; set; }
    [Required(ErrorMessage = "El Campo Cuota es requerido")]
    public int Cuotas { get; set; }

    public bool Estado { get; set; }

    public int IdPersona { get; set; }

    public virtual Persona? IdPersonaNavigation { get; set; }
}
