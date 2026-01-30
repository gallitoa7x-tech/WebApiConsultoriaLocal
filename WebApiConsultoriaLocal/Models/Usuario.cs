using System;
using System.Collections.Generic;

namespace WebApiConsultoriaLocal.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Email { get; set; } = null!;

    public string Contrasena { get; set; } = null!;

    public string Rol { get; set; } = null!;

    public virtual Persona? Persona { get; set; }
}
