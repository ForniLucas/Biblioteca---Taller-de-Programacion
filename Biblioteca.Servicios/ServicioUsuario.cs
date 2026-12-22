using System.Collections.Generic;
using Biblioteca.Datos;
using Biblioteca.Dominio;

namespace Biblioteca.Servicios
{
    /// <summary>
    /// Operaciones de usuarios : inicio de sesión, alta, baja, reactivación y búsquedas.
    /// </summary>
    public class ServicioUsuario
    {
        private readonly IUnidadDeTrabajo unidadDeTrabajo;

        /// <summary>
        /// Crea el servicio.
        /// </summary>

        public ServicioUsuario(IUnidadDeTrabajo unidadDeTrabajo)
        {
            this.unidadDeTrabajo = unidadDeTrabajo;
        }

        /// <summary>
        /// Comprueba el nombre de usuario y la contraseña de un administrador activo.
        /// </summary>
     
        public void IniciarSesion(string nombreUsuario, string contrasenia)
        {
            Administrador administrador = unidadDeTrabajo.Usuarios.ObtenerAdministrador(nombreUsuario);
            if (administrador == null || !administrador.Activo || !administrador.VerificarContrasenia(contrasenia))
            {
                throw new UsuarioException("Usuario o contraseña incorrectos.");
            }
        }

        /// <summary>
        /// Registra un usuario nuevo, administrador o simple.
        /// </summary>
     
        public void Alta(Usuario usuario)
        {
            if (unidadDeTrabajo.Usuarios.ObtenerPorDni(usuario.Dni) != null)
            {
                throw new UsuarioException("Ya hay un usuario con el DNI " + usuario.Dni + ".");
            }
            if (usuario is Administrador administrador
                && unidadDeTrabajo.Usuarios.ObtenerAdministrador(administrador.NombreUsuario) != null)
            {
                throw new UsuarioException("Ya hay un administrador con el nombre de usuario " + administrador.NombreUsuario + ".");
            }

            unidadDeTrabajo.Usuarios.Agregar(usuario);
            unidadDeTrabajo.Completo();
        }

        /// <summary>
        /// Da de baja logica a un usuario.
        /// </summary>
     
        public void Baja(int id)
        {
            BuscarId(id).Baja();
            unidadDeTrabajo.Completo();
        }

        /// <summary>
        /// Vuelve a activar a un usuario dado de baja.
        /// </summary>
     
        public void Reactivar(int id)
        {
            BuscarId(id).Reactivar();
            unidadDeTrabajo.Completo();
        }

        /// <summary>
        /// Busca usuarios simples por nombre o apellido.
        /// </summary>
     
        public List<Simple> BuscarNombreApellido(string texto)
        {
            return unidadDeTrabajo.Usuarios.BuscarUsuario(texto);
        }

        /// <summary>
        /// Trae un usuario por su id.
        /// </summary>
      
        public Usuario BuscarId(int id)
        {
            Usuario usuario = unidadDeTrabajo.Usuarios.Obtener(id);
            if (usuario == null)
            {
                throw new EntidadNoEncontradaException("No existe el usuario " + id + ".");
            }
            return usuario;
        }
    }
}
