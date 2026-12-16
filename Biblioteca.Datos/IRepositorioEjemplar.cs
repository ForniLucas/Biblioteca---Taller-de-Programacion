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
      
        Ejemplar[] BuscarDisponibles(string texto);
    }
}
