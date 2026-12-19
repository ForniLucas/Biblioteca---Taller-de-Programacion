using System.Collections.Generic;
using System.Linq;
using Biblioteca.Dominio;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Datos.EntityFramework
{
    /// <summary>
    /// Implementación con Entity Framework de <see cref="IRepositorioLibro"/>. Los libros se traen
    /// con sus ejemplares (<c>Include</c>).
    /// </summary>
    public class RepositorioLibro : IRepositorioLibro
    {
        private readonly DbContext contexto;

        /// <summary>
        /// Crea el repositorio sobre el contexto de la unidad de trabajo.
        /// </summary>
        /// <param name="contexto">Contexto de Entity Framework, compartido por la unidad de trabajo.</param>
        public RepositorioLibro(DbContext contexto)
        {
            this.contexto = contexto;
        }

        /// <inheritdoc/>
        public Libro Obtener(int id)
        {
            return contexto.Set<Libro>().Include(l => l.Ejemplares).FirstOrDefault(l => l.Id == id);
        }

        /// <inheritdoc/>
        public List<Libro> ObtenerTodos()
        {
            return contexto.Set<Libro>().Include(l => l.Ejemplares).OrderBy(l => l.Titulo).ToList();
        }

        /// <inheritdoc/>
        public void Agregar(Libro entidad)
        {
            contexto.Set<Libro>().Add(entidad);
        }

        /// <inheritdoc/>
        public void Baja(Libro entidad)
        {
            contexto.Set<Libro>().Remove(entidad);
        }

        /// <inheritdoc/>
        public Libro ObtenerPorIdCatalogo(string idCatalogo)
        {
            return contexto.Set<Libro>().Include(l => l.Ejemplares).FirstOrDefault(l => l.IdCatalogo == idCatalogo);
        }

        /// <inheritdoc/>
        public List<Libro> Buscar(string texto)
        {
            string buscado = (texto ?? "").Trim().ToLower();
            return contexto.Set<Libro>().Include(l => l.Ejemplares)
                .Where(l => l.Titulo.ToLower().Contains(buscado) || l.Autor.ToLower().Contains(buscado))
                .OrderBy(l => l.Titulo)
                .ToList();
        }
    }
}
