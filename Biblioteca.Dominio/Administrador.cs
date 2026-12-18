namespace Biblioteca.Dominio
{
    /// <summary>
    /// Administrador. No recibe préstamos.
    /// </summary>
    public class Administrador : Usuario
    {
        /// <summary>Constructor </summary>
        private Administrador()
        {
        }

        /// <summary>
        /// Crea un administrador activo.
        /// </summary>
    
        public Administrador(string nombre, string apellido, string dni, string email, string telefono,
            string nombreUsuario, string contrasenia)
            : base(nombre, apellido, dni, email, telefono)
        {
            NombreUsuario = nombreUsuario;
            Contrasenia = BCrypt.Net.BCrypt.HashPassword(contrasenia);
        }

        /// <summary>cuenta</summary>
        public string NombreUsuario { get; private set; }

        /// <summary>Contrasenia.</summary>
        public string Contrasenia { get; private set; }

        /// <summary>
        /// Comprueba la contraseña
        /// </summary>
  
        public bool VerificarContrasenia(string contrasenia)
        {
            return BCrypt.Net.BCrypt.Verify(contrasenia, Contrasenia);
        }

        /// <summary>
        /// Recupera contrasenia
        /// </summary>

        public void CambiarContrasenia(string contrasenia)
        {
            Contrasenia = BCrypt.Net.BCrypt.HashPassword(contrasenia);
        }
    }
}
