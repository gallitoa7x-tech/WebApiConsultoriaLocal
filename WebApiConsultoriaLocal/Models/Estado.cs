using System;
using System.Collections.Generic;

namespace WebApiConsultoriaLocal.Models;

public partial class Estado
{
    public int IdEstado { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Caso> Casos { get; set; } = new List<Caso>();

    public virtual ICollection<Citum> Cita { get; set; } = new List<Citum>();
}
