using System;
using System.Collections.Generic;

namespace WebApiConsultoriaLocal.Models;

public partial class Citum
{
    public int IdCita { get; set; }

    public int IdCaso { get; set; }

    public DateOnly Fecha { get; set; }

    public TimeOnly Hora { get; set; }

    public int IdEstado { get; set; }

    public virtual Caso IdCasoNavigation { get; set; } = null!;

    public virtual Estado IdEstadoNavigation { get; set; } = null!;
}
