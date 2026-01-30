using System;
using System.Collections.Generic;

namespace WebApiConsultoriaLocal.Models;

public partial class Pago
{
    public int IdPago { get; set; }

    public int IdFactura { get; set; }

    public int IdMetodoPago { get; set; }

    public decimal Monto { get; set; }

    public DateOnly FechaPago { get; set; }

    public virtual Factura IdFacturaNavigation { get; set; } = null!;

    public virtual Metodopago IdMetodoPagoNavigation { get; set; } = null!;
}
