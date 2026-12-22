using System.Collections.Generic;

namespace Biblioteca.Servicios
{
    /// <summary>
    /// Catálogo online de libros 
    /// </summary>
    public interface ICatalogoLibro
    {
        /// <summary>
        /// Busca libros por título.
        /// </summary>
    
        List<LibroCatalogo> BuscarEnCatalogoPorNombre(string texto);

        /// <summary>
        /// Busca libros por ISBN.
        /// </summary>
      
        List<LibroCatalogo> BuscarEnCatalogoPorISBN(string texto);

        /// <summary>
        /// Busca libros por autor.
        /// </summary>
     
        List<LibroCatalogo> BuscarEnCatalogoPorAutor(string texto);

        /// <summary>
        /// Trae los datos actuales de un libro, para importarlo o actualizarlo.
        /// </summary>

        LibroCatalogo Obtener(string idCatalogo);
    }
}
