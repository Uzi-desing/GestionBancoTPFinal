using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GestionBancoTPFinal.Models;

public partial class Persona
{
    public int IdPersona { get; set; }
    [Required (ErrorMessage = "El campo DNI es requerido")]
    public string Dni { get; set; }
    [Required(ErrorMessage = "El campo Nombre es requerido")]
    public string Nombre { get; set; }
    [Required(ErrorMessage = "El campo Apellido es requerido")]
    public string Apellido { get; set; }
    [Required(ErrorMessage = "El campo Telefono es requerido")]
    public string? Telefono { get; set; }

    public bool Estado { get; set; }

    public int IdBanco { get; set; }

    public virtual ICollection<Credito> Creditos { get; set; } = new List<Credito>();

    public virtual Banco? IdBancoNavigation { get; set; }
}
