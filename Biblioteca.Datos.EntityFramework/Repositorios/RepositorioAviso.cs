using System.Collections.Generic;
using System.Linq;
using Biblioteca.Dominio;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Datos.EntityFramework
{
    /// <summary>
    /// Implementación con Entity Framework de <see cref="IRepositorioAviso"/>. Los avisos se traen con
    /// el préstamo, su usuario y su libro (<c>Include</c>), para mostrar destinatario y título.
    /// </summary>
    public class RepositorioAviso : IRepositorioAviso
    {
        private readonly DbContext contexto;

        /// <summary>
        /// Crea el repositorio sobre el contexto de la unidad de trabajo.
        /// </summary>
        /// <param name="contexto">Contexto de Entity Framework, compartido por la unidad de trabajo.</param>
        public RepositorioAviso(DbContext contexto)
        {
            this.contexto = contexto;
        }

        private IQueryable<Aviso> AvisosCompletos => contexto.Set<Aviso>()
            .Include(a => a.Prestamo).ThenInclude(p => p.Usuario)
            .Include(a => a.Prestamo).ThenInclude(p => p.Ejemplar).ThenInclude(e => e.Libro);

        /// <inheritdoc/>
        public Aviso Obtener(int id)
        {
            return AvisosCompletos.FirstOrDefault(a => a.Id == id);
        }

        /// <summary>
        /// Trae el registro completo de avisos, del más nuevo al más viejo.
        /// </summary>
        /// <returns>Todos los avisos.</returns>
        public List<Aviso> ObtenerTodos()
        {
            return AvisosCompletos.OrderByDescending(a => a.FechaHora).ToList();
        }

        /// <inheritdoc/>
        public void Agregar(Aviso entidad)
        {
            contexto.Set<Aviso>().Add(entidad);
        }

        /// <inheritdoc/>
        public void Baja(Aviso entidad)
        {
            contexto.Set<Aviso>().Remove(entidad);
        }
    }
}
