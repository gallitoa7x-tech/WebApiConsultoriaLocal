namespace WebAPIConsultoriaLegal.Models.Utilities
{
    public class Passwordhasher
    {
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        /// <summary>
        /// Verifica si la contraseña ingresada coincide con el hash almacenado.
        /// </summary>
        public static bool VerifyPassword(string passwordIngresada, string hashAlmacenado)
        {
            return BCrypt.Net.BCrypt.Verify(passwordIngresada, hashAlmacenado);
        }
    }
}
