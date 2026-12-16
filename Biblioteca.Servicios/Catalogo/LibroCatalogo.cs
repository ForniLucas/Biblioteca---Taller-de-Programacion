namespace Biblioteca.Servicios
{
    /// <summary>
    /// Datos de un libro tal como los devuelve el catálogo online. 
    /// Sirve para mostrar los resultados de una búsqueda y elegir cuál importar.
    /// </summary>
    public class LibroCatalogo
    {
        /// <summary>Identificador en el catálogo; con él se importa o actualiza el libro.</summary>
        public string IdCatalogo { get; set; }

        /// <summary>Título.</summary>
        public string Titulo { get; set; }

        /// <summary>Autor o autores</summary>
        public string Autor { get; set; }

        /// <summary>Año de la publicación</summary>
        public int? Anio { get; set; }

        /// <summary>ISBN </summary>
        public string Isbn { get; set; }

        /// <summary>Editorial</summary>
        public string Editorial { get; set; }

        /// <summary>Dirección web de la imagen de tapa, si tiene.</summary>
        public string Portada { get; set; }
    }
}
