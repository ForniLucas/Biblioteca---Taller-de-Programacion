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
    
        LibroCatalogo[] BuscarEnCatalogoPorNombre(string texto);

        /// <summary>
        /// Busca libros por ISBN.
        /// </summary>
      
        LibroCatalogo[] BuscarEnCatalogoPorISBN(string texto);

        /// <summary>
        /// Busca libros por autor.
        /// </summary>
     
        LibroCatalogo[] BuscarEnCatalogoPorAutor(string texto);

        /// <summary>
        /// Trae los datos actuales de un libro, para importarlo o actualizarlo.
        /// </summary>

        LibroCatalogo Obtener(string idCatalogo);
    }
}
