using System;
using System.Collections.Generic;

namespace WebApiConsultoriaLocal.Models;

public partial class Documento
{
    public int IdDocumento { get; set; }

    public int IdCaso { get; set; }

    public string NombreArchivo { get; set; } = null!;

    public string? TipoArchivo { get; set; }

    public DateTime FechaSubida { get; set; }

    public virtual Caso IdCasoNavigation { get; set; } = null!;
}
