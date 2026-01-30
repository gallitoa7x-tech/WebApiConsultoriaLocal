using System;
using System.Collections.Generic;

namespace WebApiConsultoriaLocal.Models;

public partial class Especialidad
{
    public int IdEspecialidad { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Abogado> Abogados { get; set; } = new List<Abogado>();
}
