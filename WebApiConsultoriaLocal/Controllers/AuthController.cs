using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAPIConsultoriaLegal.Models.Utilities;
using WebApiConsultoriaLocal.Models;
using WebApiConsultoriaLocal.Models.Request;
using WebApiConsultoriaLocal.Models.Response;

namespace WebApiConsultoriaLocal.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : Controller
    {

        [HttpPost]
        public IActionResult Login([FromBody] AuthRequest auth)
        {
            Respuesta orespuesta = new Respuesta();
            // Lógica de autenticación aquí
            try
            {
                using (SistemalegalContext db = new SistemalegalContext())
                {
                    var usuario = db.Usuarios.FirstOrDefault(u => u.Email == auth.email);

                    // 2. Validación de existencia
                    if (usuario == null)
                    {
                        // Por seguridad, no decimos si el correo existe o no, solo que falló.
                        return Unauthorized("Credenciales inválidas.");
                    }

                    // 3. Comparar el Hash
                    // BCrypt.Verify toma la clave plana y la compara con el hash de la DB
                    bool passwordValida = Passwordhasher.VerifyPassword(auth.password, usuario.Contrasena);

                    if (!passwordValida)
                    {
                        return Unauthorized("Credenciales inválidas.");
                    }

                    // 4. Si todo es correcto, devolvemos los datos básicos o un Token
                    return Ok(new
                    {
                        Mensaje = "Login exitoso",
                        Usuario = usuario.Email,
                        Rol = usuario.Rol // Aquí usas el parámetro Rol que mencionaste antes
                    });
                }
            }
            catch (Exception ex)
            {

                orespuesta.Mensaje = ex.Message;
            }
         return Ok(orespuesta);
        }
    }
}
