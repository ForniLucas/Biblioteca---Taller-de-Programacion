using System.Collections.Generic;
using System.Linq;
using Biblioteca.Dominio;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Datos.EntityFramework
{
    /// <summary>
    /// Implementación con Entity Framework de <see cref="IRepositorioEjemplar"/>. Los ejemplares se
    /// traen con su libro (<c>Include</c>), para poder mostrar el título.
    /// </summary>
    public class RepositorioEjemplar : IRepositorioEjemplar
    {
        private readonly DbContext contexto;

        /// <summary>
        /// Crea el repositorio sobre el contexto de la unidad de trabajo.
        /// </summary>
        /// <param name="contexto">Contexto de Entity Framework, compartido por la unidad de trabajo.</param>
        public RepositorioEjemplar(DbContext contexto)
        {
            this.contexto = contexto;
        }

        /// <inheritdoc/>
        public Ejemplar Obtener(int id)
        {
            return contexto.Set<Ejemplar>().Include(e => e.Libro).FirstOrDefault(e => e.Id == id);
        }

        /// <inheritdoc/>
        public List<Ejemplar> ObtenerTodos()
        {
            return contexto.Set<Ejemplar>().Include(e => e.Libro).OrderBy(e => e.Id).ToList();
        }

        /// <inheritdoc/>
        public void Agregar(Ejemplar entidad)
        {
            contexto.Set<Ejemplar>().Add(entidad);
        }

        /// <inheritdoc/>
        public void Baja(Ejemplar entidad)
        {
            contexto.Set<Ejemplar>().Remove(entidad);
        }

        /// <inheritdoc/>
        public List<Ejemplar> BuscarDisponibles(string texto)
        {
            string buscado = (texto ?? "").Trim().ToLower();
            return contexto.Set<Ejemplar>().Include(e => e.Libro)
                .Where(e => e.Estado == EstadoEjemplar.Disponible)
                .Where(e => e.Libro.Titulo.ToLower().Contains(buscado) || e.Libro.Autor.ToLower().Contains(buscado))
                .OrderBy(e => e.Libro.Titulo).ThenBy(e => e.Id)
                .ToList();
        }
    }
}
