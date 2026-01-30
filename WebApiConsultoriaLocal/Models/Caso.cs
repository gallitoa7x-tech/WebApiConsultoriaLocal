using System;
using System.Collections.Generic;

namespace WebApiConsultoriaLocal.Models;

public partial class Caso
{
    public int IdCaso { get; set; }

    public int IdCliente { get; set; }

    public int IdAbogado { get; set; }

    public int IdTipoCaso { get; set; }

    public int IdEstado { get; set; }

    public DateOnly FechaInicio { get; set; }

    public virtual ICollection<Citum> Cita { get; set; } = new List<Citum>();

    public virtual ICollection<Documento> Documentos { get; set; } = new List<Documento>();

    public virtual ICollection<Factura> Facturas { get; set; } = new List<Factura>();

    public virtual Abogado IdAbogadoNavigation { get; set; } = null!;

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual Estado IdEstadoNavigation { get; set; } = null!;

    public virtual Tipocaso IdTipoCasoNavigation { get; set; } = null!;
}
