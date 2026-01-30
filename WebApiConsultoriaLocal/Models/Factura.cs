using System;
using System.Collections.Generic;

namespace WebApiConsultoriaLocal.Models;

public partial class Factura
{
    public int IdFactura { get; set; }

    public int IdCaso { get; set; }

    public DateOnly FechaFactura { get; set; }

    public decimal MontoTotal { get; set; }

    public virtual Caso IdCasoNavigation { get; set; } = null!;

    public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
