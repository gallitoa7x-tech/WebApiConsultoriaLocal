using System;
using System.Collections.Generic;

namespace WebApiConsultoriaLocal.Models;

public partial class Persona
{
    public int IdPersona { get; set; }

    public int? IdUsuario { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Telefono { get; set; }

    public string? Domicilio { get; set; }

    public string? Curp { get; set; }

    public string? Rfc { get; set; }

    public virtual Abogado? Abogado { get; set; }

    public virtual Cliente? Cliente { get; set; }

    public virtual Usuario? IdUsuarioNavigation { get; set; }
}
