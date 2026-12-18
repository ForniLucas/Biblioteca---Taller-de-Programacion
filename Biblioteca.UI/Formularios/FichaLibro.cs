using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Biblioteca.UI.Estilo;

namespace Biblioteca.UI.Formularios
{
    /// <summary>
    /// Ficha de un libro: título, autor, portada, editorial, año e ISBN. La usan <see cref="FormLibros"/>
    /// y <see cref="FormImportarLibro"/>.
    /// </summary>
    /// <remarks>
    /// La portada ocupa todo el lugar que dejan los textos, así que crece con la ventana.
    /// </remarks>
    public partial class FichaLibro : UserControl
    {
        /// <summary>Margen de los búhos: van más chicos que una portada, para no pesar más que el texto.</summary>
        private const int MargenBuho = 50;

        /// <summary>
        /// Crea la ficha en blanco.
        /// </summary>
        public FichaLibro()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Muestra los datos de un libro. La portada llega después, con <see cref="MostrarPortada"/>.
        /// </summary>
        /// <param name="titulo">Título.</param>
        /// <param name="autor">Autor o autores, o null.</param>
        /// <param name="editorial">Editorial, o null.</param>
        /// <param name="anio">Año de publicación, o null.</param>
        /// <param name="isbn">ISBN, o null.</param>
        public void Mostrar(string titulo, string autor, string editorial, int? anio, string isbn)
        {
            lblTitulo.Text = titulo;
            lblAutor.Text = autor;
            lblEditorial.Text = string.Join(", ", new object[] { editorial, anio }.Where(dato => dato != null));
            lblIsbn.Text = isbn == null ? "Sin ISBN" : "ISBN " + isbn;
            picPortada.Visible = false;
            lblBuscando.Visible = true;
        }

        /// <summary>
        /// Muestra la portada del libro.
        /// </summary>
        /// <param name="portada">La portada, o null si el libro no tiene o no se pudo descargar.</param>
        public void MostrarPortada(Image portada)
        {
            MostrarImagen(portada ?? Imagenes.Cargar(Imagenes.SinPortada), portada == null ? MargenBuho : 0);
        }

        /// <summary>
        /// Avisa en la misma ficha que una búsqueda no encontró libros.
        /// </summary>
        /// <param name="mensaje">El aviso, que va en el lugar del título.</param>
        public void MostrarSinResultados(string mensaje)
        {
            lblTitulo.Text = mensaje;
            lblAutor.Text = "";
            lblEditorial.Text = "";
            lblIsbn.Text = "";
            MostrarImagen(Imagenes.Cargar(Imagenes.SinResultados), MargenBuho);
        }

        private void MostrarImagen(Image imagen, int margen)
        {
            // El margen va en el panel: la imagen, al ajustarse al espacio (Zoom), no respeta el suyo.
            pnlPortada.Padding = new Padding(margen);
            picPortada.Image = imagen;
            picPortada.Visible = true;
            lblBuscando.Visible = false;
        }
    }
}