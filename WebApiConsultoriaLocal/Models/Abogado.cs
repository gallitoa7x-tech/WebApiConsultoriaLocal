using System;
using System.Collections.Generic;

namespace WebApiConsultoriaLocal.Models;

public partial class Abogado
{
    public int IdPersona { get; set; }

    public int? IdEspecialidad { get; set; }

    public string NumCedula { get; set; } = null!;

    public int? AniosExperiencia { get; set; }

    public virtual ICollection<Caso> Casos { get; set; } = new List<Caso>();

    public virtual Especialidad? IdEspecialidadNavigation { get; set; }

    public virtual Persona IdPersonaNavigation { get; set; } = null!;
}
