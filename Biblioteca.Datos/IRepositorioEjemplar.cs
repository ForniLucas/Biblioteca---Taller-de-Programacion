using System.Collections.Generic;
using Biblioteca.Dominio;

namespace Biblioteca.Datos
{
    /// <summary>
    /// Acceso a los ejemplares (copias físicas).
    /// </summary>
    public interface IRepositorioEjemplar : IRepositorio<Ejemplar>
    {
        /// <summary>
        /// Busca ejemplares disponibles por título o autor de su libro.
        /// </summary>
      
        List<Ejemplar> BuscarDisponibles(string texto);
    }
}
