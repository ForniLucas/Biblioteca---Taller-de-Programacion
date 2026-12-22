using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Biblioteca.Dominio;
using Biblioteca.Servicios;
using Biblioteca.UI.Estilo;

namespace Biblioteca.UI.Formularios
{
    /// <summary>
    /// Libros de la biblioteca. A la izquierda están la lista y los ejemplares del libro elegido; a la
    /// derecha, su ficha con la portada. Los libros nuevos se traen con <see cref="FormImportarLibro"/>.
    /// </summary>
    public partial class FormLibros : Form
    {
        private readonly ServicioLibro servicioLibro;

        /// <summary>
        /// Portadas ya pedidas, por id de libro (null si no tiene), para no pedirlas de nuevo mientras la
        /// pantalla está abierta.
        /// </summary>
        private readonly Dictionary<int, Image> portadas = new Dictionary<int, Image>();

        /// <summary>Libro elegido, o null si la lista está vacía.</summary>
        private Libro libro;

        /// <summary>Evita que, mientras se llena la lista, el cambio de selección cambie el libro elegido.</summary>
        private bool llenando;

        /// <summary>
        /// Crea la pantalla con todos los libros y el primero elegido.
        /// </summary>
        /// <param name="servicioLibro">Servicio de libros.</param>
        public FormLibros(ServicioLibro servicioLibro)
        {
            InitializeComponent();
            this.servicioLibro = servicioLibro;
            Tema.EstilarGrilla(dgvLibros);
            Tema.EstilarGrilla(dgvEjemplares);
            CargarLibros();
        }

        /// <summary>
        /// Llena la lista con los libros que coinciden con la búsqueda y muestra el elegido. Si el que estaba
        /// elegido no está en la lista, pasa a ser el primero.
        /// </summary>
        private void CargarLibros()
        {
            llenando = true;
            dgvLibros.Rows.Clear();
            DataGridViewRow elegida = null;
            foreach (Libro encontrado in servicioLibro.Buscar(txtBuscar.Text))
            {
                int total = encontrado.Ejemplares.Count(e => e.Estado != EstadoEjemplar.DeBaja);
                int disponibles = encontrado.Ejemplares.Count(e => e.Estado == EstadoEjemplar.Disponible);
                int fila = dgvLibros.Rows.Add(encontrado.Titulo, encontrado.Autor, disponibles + " de " + total);
                dgvLibros.Rows[fila].Tag = encontrado;
                if (elegida == null || encontrado == libro)
                {
                    elegida = dgvLibros.Rows[fila];
                }
            }
            if (elegida != null)
            {
                // Además de marcar la fila, la deja a la vista si la lista es larga.
                dgvLibros.CurrentCell = elegida.Cells[0];
            }
            llenando = false;

            libro = (Libro)elegida?.Tag;
            MostrarLibro();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarLibros();
        }

        private void dgvLibros_SelectionChanged(object sender, EventArgs e)
        {
            if (llenando || dgvLibros.SelectedRows.Count == 0)
            {
                return;
            }
            libro = (Libro)dgvLibros.SelectedRows[0].Tag;
            MostrarLibro();
        }

        /// <summary>
        /// Muestra los ejemplares y la ficha del libro elegido. La portada se pide en segundo plano para que
        /// la pantalla no se congele.
        /// </summary>
        private async void MostrarLibro()
        {
            MostrarEjemplares();
            if (libro == null)
            {
                string buscado = txtBuscar.Text.Trim();
                ficha.MostrarSinResultados(buscado.Length == 0 ? "Todavía no hay libros" : "No hay libros con \"" + buscado + "\"");
                return;
            }

            Libro mostrado = libro;
            ficha.Mostrar(libro.Titulo, libro.Autor, libro.Editorial, libro.Anio, libro.Isbn);
            if (!portadas.ContainsKey(mostrado.Id))
            {
                Image portada = Imagenes.CargarPortada(mostrado.IdCatalogo);
                if (portada == null)
                {
                    // Al recorrer la lista con las flechas se espera a que pare, para no pedir todas las portadas.
                    await Task.Delay(300);
                    if (mostrado != libro)
                    {
                        return;
                    }
                    portada = await BuscarPortada(mostrado);
                }
                portadas[mostrado.Id] = portada;
            }

            // Si mientras llegaba se eligió otro libro, esta portada no va.
            if (mostrado == libro)
            {
                ficha.MostrarPortada(portadas[mostrado.Id]);
            }
        }

        /// <summary>
        /// Busca la portada en el catálogo, porque la base no la guarda: por el ISBN o, si el libro no tiene, por el título.
        /// </summary>
        /// <param name="buscado">Libro del que se busca la portada.</param>
        /// <returns>La portada, o null si no tiene o no hay conexión.</returns>
        private async Task<Image> BuscarPortada(Libro buscado)
        {
            List<LibroCatalogo> encontrados = await Task.Run(() =>
            {
                // El error se atrapa dentro de la tarea. Si saliera de ella, Visual Studio se detendría con
                // "Exception User-Unhandled", aunque el programa lo atrape después.
                try
                {
                    return buscado.Isbn != null
                        ? servicioLibro.BuscarEnCatalogoPorISBN(buscado.Isbn)
                        : servicioLibro.BuscarEnCatalogoPorNombre(buscado.Titulo);
                }
                catch (CatalogoNoDisponibleException)
                {
                    return new List<LibroCatalogo>();
                }
            });
            LibroCatalogo datos = encontrados.FirstOrDefault(l => l.IdCatalogo == buscado.IdCatalogo);
            return await Imagenes.DescargarPortada(buscado.IdCatalogo, datos?.Portada);
        }

        /// <summary>
        /// Llena la lista de ejemplares del libro elegido, sin los dados de baja. Ninguno viene marcado, para
        /// no dar de baja uno por error.
        /// </summary>
        private void MostrarEjemplares()
        {
            dgvEjemplares.Rows.Clear();
            if (libro != null)
            {
                foreach (Ejemplar ejemplar in libro.Ejemplares.Where(e => e.Estado != EstadoEjemplar.DeBaja).OrderBy(e => e.Id))
                {
                    string estado = ejemplar.Estado == EstadoEjemplar.MalEstado ? "En mal estado" : ejemplar.Estado.ToString();
                    int fila = dgvEjemplares.Rows.Add(ejemplar.Id, estado, ejemplar.FechaInicio.ToString("dd/MM/yyyy"));
                    dgvEjemplares.Rows[fila].Tag = ejemplar;
                }
                dgvEjemplares.ClearSelection();
            }
            nudCantidad.Enabled = libro != null;
            btnAgregar.Enabled = libro != null;
            btnActualizar.Enabled = libro != null;
            btnBaja.Enabled = false;
        }

        private void dgvEjemplares_SelectionChanged(object sender, EventArgs e)
        {
            btnBaja.Enabled = dgvEjemplares.SelectedRows.Count > 0;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            servicioLibro.AgregarEjemplares(libro.Id, (int)nudCantidad.Value);
            nudCantidad.Value = 1;
            CargarLibros();
        }

        private void btnBaja_Click(object sender, EventArgs e)
        {
            Ejemplar ejemplar = (Ejemplar)dgvEjemplares.SelectedRows[0].Tag;
            if (!FormMensaje.Confirmar("Dar de baja el ejemplar N.º " + ejemplar.Id,
                "Este ejemplar de \"" + libro.Titulo + "\" no se va a poder prestar más. No se puede deshacer.",
                "Dar de baja", Imagenes.Alarmado))
            {
                return;
            }

            try
            {
                servicioLibro.BajaEjemplar(ejemplar.Id, libro.Id);
            }
            catch (EjemplarException ex)
            {
                FormMensaje.Error("No se puede dar de baja", ex.Message);
                return;
            }
            CargarLibros();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                servicioLibro.ActualizarDesdeCatalogo(libro.Id);
            }
            catch (Exception ex) when (ex is CatalogoNoDisponibleException || ex is EntidadNoEncontradaException)
            {
                FormMensaje.Error("Problema con Open Library", ex.Message, Imagenes.Preocupado);
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
            ElegirEnLista(libro);
            FormMensaje.Exito("Datos actualizados", "\"" + libro.Titulo + "\" tiene ahora los datos de Open Library.");
        }

        /// <summary>
        /// Abre la ventana para importar. Si se importó un libro, queda elegido en la lista.
        /// </summary>
        private void btnImportar_Click(object sender, EventArgs e)
        {
            using (FormImportarLibro ventana = new FormImportarLibro(servicioLibro))
            {
                if (ventana.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                ElegirEnLista(ventana.Importado);
            }
            int cantidad = libro.Ejemplares.Count;
            FormMensaje.Exito("Libro importado", "\"" + libro.Titulo + "\" ya está en la biblioteca, con "
                + cantidad + (cantidad == 1 ? " ejemplar." : " ejemplares."));
        }

        /// <summary>
        /// Vuelve a cargar la lista con un libro elegido. Borra la búsqueda, porque el libro es nuevo o cambió
        /// sus datos y podría no coincidir.
        /// </summary>
        /// <param name="elegido">Libro que tiene que quedar elegido.</param>
        private void ElegirEnLista(Libro elegido)
        {
            txtBuscar.Clear();
            libro = elegido;
            CargarLibros();
        }
    }
}