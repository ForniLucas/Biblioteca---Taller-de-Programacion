using System.Collections.Generic;
using Biblioteca.Dominio;

namespace Biblioteca.Datos
{
    /// <summary>
    /// Acceso a los usuarios, administradores y simples.
    /// </summary>
    public interface IRepositorioUsuario : IRepositorio<Usuario>
    {
        /// <summary>
        /// Busca un administrador por su nombre de usuario, para el inicio de sesión.
        /// </summary>
     
        Administrador ObtenerAdministrador(string nombreUsuario);

        /// <summary>
        /// Busca un usuario de cualquier tipo por DNI, para no repetirlo.
        /// </summary>
       
        Usuario ObtenerPorDni(string dni);

        /// <summary>
        /// Busca usuarios de los dos tipos por nombre o apellido.
        /// </summary>
       
        List<Usuario> Buscar(string texto);

        /// <summary>
        /// solo usuarios simples
        /// </summary>
      
        List<Simple> BuscarUsuario(string texto);
    }
}
