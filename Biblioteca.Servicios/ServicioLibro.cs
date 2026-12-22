using System.Collections.Generic;
using System.Linq;
using Biblioteca.Datos;
using Biblioteca.Dominio;

namespace Biblioteca.Servicios
{
    /// <summary>
    /// Operaciones de libros: búsqueda en el catálogo online, Alta, actualización y ejemplares.
    /// </summary>
    public class ServicioLibro
    {
        private readonly IUnidadDeTrabajo unidadDeTrabajo;
        private readonly ICatalogoLibro catalogo;

        /// <summary>
        /// Crea el servicio.
        /// </summary>

        public ServicioLibro(IUnidadDeTrabajo unidadDeTrabajo, ICatalogoLibro catalogo)
        {
            this.unidadDeTrabajo = unidadDeTrabajo;
            this.catalogo = catalogo;
        }

        /// <summary>
        /// Busca entre los libros ya registrados por título o autor.Vacío trae todos.
        /// </summary>

        public List<Libro> Buscar(string texto)
        {
            return unidadDeTrabajo.Libros.Buscar(texto);
        }

        /// <summary>Busca en el catálogo online por título.</summary>
   
        public List<LibroCatalogo> BuscarEnCatalogoPorNombre(string texto)
        {
            return catalogo.BuscarEnCatalogoPorNombre(texto);
        }

        /// <summary>Busca en el catálogo online por ISBN.</summary>
    
        public List<LibroCatalogo> BuscarEnCatalogoPorISBN(string texto)
        {
            return catalogo.BuscarEnCatalogoPorISBN(texto);
        }

        /// <summary>Busca en el catálogo online por autor.</summary>
     
        public List<LibroCatalogo> BuscarEnCatalogoPorAutor(string texto)
        {
            return catalogo.BuscarEnCatalogoPorAutor(texto);
        }

        /// <summary>
        /// Crea un libro del catálogo con sus primeros ejemplares.
        /// </summary>
     
        public void AltaLibro(string idCatalogo, int cantidadEjemplares)
        {
            if (unidadDeTrabajo.Libros.ObtenerPorIdCatalogo(idCatalogo) != null)
            {
                throw new LibroException("Ese libro ya está importado. Para sumar copias, agregale ejemplares.");
            }

            LibroCatalogo datos = catalogo.Obtener(idCatalogo);
            Libro libro = new Libro(datos.IdCatalogo, datos.Isbn, datos.Titulo, datos.Autor, datos.Anio, datos.Editorial,
                catalogo.GetType().Name);
            libro.AgregarEjemplares(cantidadEjemplares);

            unidadDeTrabajo.Libros.Agregar(libro);
            unidadDeTrabajo.Completo();
        }

        /// <summary>
        /// Vuelve a consultar el catálogo y reemplaza título, autor, año y editorial del libro.
        /// </summary>

        public void ActualizarDesdeCatalogo(int libroId)
        {
            Libro libro = ObtenerLibro(libroId);
            LibroCatalogo datos = catalogo.Obtener(libro.IdCatalogo);
            libro.ModificarDatos(datos.Titulo, datos.Autor, datos.Anio, datos.Editorial);
            unidadDeTrabajo.Completo();
        }

        /// <summary>
        /// Suma copias físicas a un libro
        /// </summary>
   
        public void AgregarEjemplares(int libroId, int cantidad)
        {
            ObtenerLibro(libroId).AgregarEjemplares(cantidad);
            unidadDeTrabajo.Completo();
        }

        /// <summary>
        /// Baja un ejemplar de la biblioteca. 
        /// </summary>
      
        public void BajaEjemplar(int ejemplarId, int libroId)
        {
            Ejemplar ejemplar = ObtenerLibro(libroId).Ejemplares.FirstOrDefault(e => e.Id == ejemplarId);
            if (ejemplar == null)
            {
                throw new EntidadNoEncontradaException("El libro no tiene el ejemplar " + ejemplarId + ".");
            }
            ejemplar.Baja();
            unidadDeTrabajo.Completo();
        }

        /// <summary>
        /// Trae un libro, con sus ejemplares.
        /// </summary>
        private Libro ObtenerLibro(int libroId)
        {
            Libro libro = unidadDeTrabajo.Libros.Obtener(libroId);
            if (libro == null)
            {
                throw new EntidadNoEncontradaException("No existe el libro " + libroId + ".");
            }
            return libro;
        }
    }
}
