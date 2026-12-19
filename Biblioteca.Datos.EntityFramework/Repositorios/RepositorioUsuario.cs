using System.Collections.Generic;
using System.Linq;
using Biblioteca.Dominio;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Datos.EntityFramework
{
    /// <summary>
    /// Implementación con Entity Framework de <see cref="IRepositorioUsuario"/>.
    /// </summary>
    public class RepositorioUsuario : IRepositorioUsuario
    {
        private readonly DbContext contexto;

        /// <summary>
        /// Crea el repositorio sobre el contexto de la unidad de trabajo.
        /// </summary>
        /// <param name="contexto">Contexto de Entity Framework, compartido por la unidad de trabajo.</param>
        public RepositorioUsuario(DbContext contexto)
        {
            this.contexto = contexto;
        }

        /// <inheritdoc/>
        public Usuario Obtener(int id)
        {
            return contexto.Set<Usuario>().Find(id);
        }

        /// <inheritdoc/>
        public List<Usuario> ObtenerTodos()
        {
            return contexto.Set<Usuario>().OrderBy(u => u.Apellido).ThenBy(u => u.Nombre).ToList();
        }

        /// <inheritdoc/>
        public void Agregar(Usuario entidad)
        {
            contexto.Set<Usuario>().Add(entidad);
        }

        /// <inheritdoc/>
        public void Baja(Usuario entidad)
        {
            contexto.Set<Usuario>().Remove(entidad);
        }

        /// <inheritdoc/>
        public Administrador ObtenerAdministrador(string nombreUsuario)
        {
            return contexto.Set<Usuario>().OfType<Administrador>().FirstOrDefault(a => a.NombreUsuario == nombreUsuario);
        }

        /// <inheritdoc/>
        public Usuario ObtenerPorDni(string dni)
        {
            return contexto.Set<Usuario>().FirstOrDefault(u => u.Dni == dni);
        }

        /// <inheritdoc/>
        public List<Usuario> Buscar(string texto)
        {
            string buscado = (texto ?? "").Trim().ToLower();
            return contexto.Set<Usuario>()
                .Where(u => u.Nombre.ToLower().Contains(buscado) || u.Apellido.ToLower().Contains(buscado))
                .OrderBy(u => u.Apellido).ThenBy(u => u.Nombre)
                .ToList();
        }

        /// <inheritdoc/>
        public List<Simple> BuscarUsuario(string texto)
        {
            string buscado = (texto ?? "").Trim().ToLower();
            return contexto.Set<Usuario>().OfType<Simple>()
                .Where(u => u.Nombre.ToLower().Contains(buscado) || u.Apellido.ToLower().Contains(buscado))
                .OrderBy(u => u.Apellido).ThenBy(u => u.Nombre)
                .ToList();
        }
    }
}
