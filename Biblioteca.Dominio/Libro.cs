using System.Collections.Generic;

namespace Biblioteca.Dominio
{
    /// <summary>
    /// Libro
    /// </summary>
    public class Libro
    {
        /// <summary>Constructor</summary>
        private Libro()
        {
        }

        /// <summary>
        /// Crea un libro con los datos del catálogo
        /// </summary>
       
        public Libro(string idCatalogo, string isbn, string titulo, string autor, int? anio, string editorial, string catalogo)
        {
            IdCatalogo = idCatalogo;
            Isbn = isbn;
            Titulo = titulo;
            Autor = autor;
            Anio = anio;
            Editorial = editorial;
            Catalogo = catalogo;
        }

        /// <summary>Identificador</summary>
        public int Id { get; private set; }

        /// <summary>Identificador del libro en el catálogo online.</summary>
        public string IdCatalogo { get; private set; }

        /// <summary>ISBN.</summary>
        public string Isbn { get; private set; }

        /// <summary>Título.</summary>
        public string Titulo { get; private set; }

        /// <summary>Autor.</summary>
        public string Autor { get; private set; }

        /// <summary>Año de publicación</summary>
        public int? Anio { get; private set; }

        /// <summary>Editorial.</summary>
        public string Editorial { get; private set; }

        /// <summary>Catálogo de donde se importó.</summary>
        public string Catalogo { get; private set; }

        /// <summary>Copias físicas del libro.</summary>
        public List<Ejemplar> Ejemplares { get; private set; } = new List<Ejemplar>();

        /// <summary>
        /// Reemplaza los datos del libro
        /// </summary>

        public void ModificarDatos(string titulo, string autor, int? anio, string editorial)
        {
            Titulo = titulo;
            Autor = autor;
            Anio = anio;
            Editorial = editorial;
        }

        /// <summary>
        /// Agrega copias nuevas, estado disponible.
        /// </summary>
        public void AgregarEjemplares(int cantidad)
        {
            for (int i = 0; i < cantidad; i++)
            {
                Ejemplares.Add(new Ejemplar(this));
            }
        }
    }
}
