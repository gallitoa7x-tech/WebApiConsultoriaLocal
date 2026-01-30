namespace WebApiConsultoriaLocal.Models.Request
{
    public class PersonaRequest
    {
        public int ID_Persona { get; set; }
        public int ID_Usuario { get; set; }
        // Datos de Usuario
        public string Email { get; set; }
        public string Contrasena { get; set; }
        public string Rol { get; set; }

        // Datos de Persona
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Domicilio { get; set; }
        public string CURP { get; set; }
        public string RFC { get; set; }

        // Datos de Cliente
        public string NombreEmpresa { get; set; }
    }
   
}
