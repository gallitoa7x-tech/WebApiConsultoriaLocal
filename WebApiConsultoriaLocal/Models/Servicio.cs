using System;
using System.Collections.Generic;

namespace WebApiConsultoriaLocal.Models;

public partial class Servicio
{
    public int IdServicio { get; set; }

    public string NombreServicio { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal Costo { get; set; }
}
