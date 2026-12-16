namespace Biblioteca.Dominio
{
    /// <summary>
    /// Persona registrada en la biblioteca, cada usuario es un <see cref="Administrador"/>
    ///  o un usuario <see cref="Simple"/>
    /// </summary>
    public abstract class Usuario
    {
        /// <summary>Constructor</summary>
        protected Usuario()
        {
        }

        /// <summary>
        /// Crea un usuario activo.
        /// </summary>

        protected Usuario(string nombre, string apellido, string dni, string email, string telefono)
        {
            Nombre = nombre;
            Apellido = apellido;
            Dni = dni;
            Email = email;
            Telefono = telefono;
            Activo = true;
        }

        /// <summary>Identificador</summary>
        public int Id { get; private set; }

        /// <summary>Nombre.</summary>
        public string Nombre { get; private set; }

        /// <summary>Apellido.</summary>
        public string Apellido { get; private set; }

        /// <summary>DNI.</summary>
        public string Dni { get; private set; }

        /// <summary>Email, donde se envían los avisos.</summary>
        public string Email { get; private set; }

        /// <summary>Teléfono.</summary>
        public string Telefono { get; private set; }

        /// <summary>false si el usuario está dado de baja.</summary>
        public bool Activo { get; private set; }

        /// <summary>
        /// Da de baja logica al usuario.
        /// </summary>
        public void Baja()
        {
            Activo = false;
        }

        /// <summary>
        /// Vuelve a activar a un usuario dado de baja.
        /// </summary>
        public void Reactivar()
        {
            Activo = true;
        }
    }
}
