using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebAPIConsultoriaLegal.Models.Utilities;
using WebApiConsultoriaLocal.Models;
using WebApiConsultoriaLocal.Models.Request;
using WebApiConsultoriaLocal.Models.Response;

namespace WebApiConsultoriaLocal.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonaController : Controller
    {
        [HttpGet]
        public IActionResult Get()
        {
            Respuesta orespuesta = new Respuesta();
            try
            {
                using (SistemalegalContext db = new SistemalegalContext())
                {
                    var personas = db.Personas.ToList();
                    orespuesta.Exito = 1;
                    orespuesta.Resultado = personas;

                }
            }
            catch (Exception ex)
            {

                orespuesta.Mensaje = ex.Message;
            }
            return Ok(orespuesta);
        }
        [HttpPost]
        public IActionResult Add([FromBody]PersonaRequest opersona)
        {
            Respuesta orespuesta = new Respuesta();
            try
            {
                using (SistemalegalContext db = new SistemalegalContext())
                {

                    var nuevoUsuario = new Usuario
                    {
                        Email = opersona.Email,
                        Contrasena = Passwordhasher.HashPassword(opersona.Contrasena),
                        Rol = opersona.Rol

                    };
                    db.Usuarios.Add(nuevoUsuario);
                    db.SaveChanges();
                    var NuevaPersona = new Persona
                    {
                        IdUsuario = nuevoUsuario.IdUsuario,
                        Nombre = opersona.Nombre,
                        Telefono = opersona.Telefono,
                        Domicilio = opersona.Domicilio,
                        Curp = opersona.CURP,
                        Rfc = opersona.RFC
                    };
                    db.Personas.Add(NuevaPersona);
                    db.SaveChanges();
                    //var NuevoCliente = new Cliente
                    //{
                    //    IdPersona = NuevaPersona.IdPersona,
                    //    NombreEmpresa = opersona.NombreEmpresa
                    //};
                    
                    orespuesta.Exito = 1;
                    orespuesta.Mensaje = "Registro exitoso";
                }
            }
            catch (Exception ex)
            {
                orespuesta.Mensaje = ex.Message;
            }
            return Ok(orespuesta);

        }
        [HttpPut]
        public IActionResult Editar(PersonaRequest opersona) 
        {
            try
            {
                using (SistemalegalContext db = new SistemalegalContext())
                {
                    var nuevoUsuario = new Usuario
                    {
                        Email = opersona.Email,
                        Contrasena = Passwordhasher.HashPassword(opersona.Contrasena),
                        Rol = opersona.Rol

                    };
                }
            }
            catch (Exception)
            {

                throw;
            }
        
        return Ok();


        }
    }
}
