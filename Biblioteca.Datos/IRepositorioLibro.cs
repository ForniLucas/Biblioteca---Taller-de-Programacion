using System.Collections.Generic;
using Biblioteca.Dominio;

namespace Biblioteca.Datos
{
    /// <summary>
    /// Acceso a los libros
    /// </summary>
    public interface IRepositorioLibro : IRepositorio<Libro>
    {
        /// <summary>
        /// Busca un libro por su identificador en el catálogo
        /// </summary>

        Libro ObtenerPorIdCatalogo(string idCatalogo);

        /// <summary>
        /// Busca libros por título o autor.
        /// </summary>

        List<Libro> Buscar(string texto);
    }
}
