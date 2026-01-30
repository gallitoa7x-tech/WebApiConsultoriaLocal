using System;
using System.Collections.Generic;

namespace WebApiConsultoriaLocal.Models;

public partial class Cliente
{
    public int IdPersona { get; set; }

    public string? NombreEmpresa { get; set; }

    public virtual ICollection<Caso> Casos { get; set; } = new List<Caso>();

    public virtual Persona IdPersonaNavigation { get; set; } = null!;
}
