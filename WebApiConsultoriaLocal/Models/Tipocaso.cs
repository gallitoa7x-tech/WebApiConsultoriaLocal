using System;
using System.Collections.Generic;

namespace WebApiConsultoriaLocal.Models;

public partial class Tipocaso
{
    public int IdTipoCaso { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Caso> Casos { get; set; } = new List<Caso>();
}
