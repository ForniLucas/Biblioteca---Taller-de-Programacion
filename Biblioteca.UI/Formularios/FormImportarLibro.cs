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
    /// Ventana para importar un libro de Open Library: se busca, se elige un resultado y se indica cuántos
    /// ejemplares tiene la biblioteca.
    /// </summary>
    /// <remarks>
    /// Se abre encima de <see cref="FormLibros"/> con <c>ShowDialog</c>. Devuelve <c>DialogResult.OK</c> si se
    /// importó un libro, que queda en <see cref="Importado"/>. "Cancelar" y Esc la cierran sin cambiar nada.
    /// </remarks>
    public partial class FormImportarLibro : Form
    {
        private readonly ServicioLibro servicioLibro;

        /// <summary>Ids de catálogo de los libros de la biblioteca; sirven para saber si un resultado ya está importado.</summary>
        private HashSet<string> enBiblioteca = new HashSet<string>();

        /// <summary>Resultado elegido, o null si todavía no hay ninguno.</summary>
        private LibroCatalogo elegido;

        /// <summary>
        /// Crea la ventana con la ficha en blanco y el cursor en la búsqueda.
        /// </summary>
        /// <param name="servicioLibro">Servicio de libros.</param>
        public FormImportarLibro(ServicioLibro servicioLibro)
        {
            InitializeComponent();
            this.servicioLibro = servicioLibro;
            Tema.EstilarGrilla(dgvResultados);
            Tema.PrepararBotones(this);
            cboCriterio.SelectedIndex = 0;
            ActualizarAcciones();
            ActiveControl = txtBusqueda;
        }

        /// <summary>El libro importado, o null si se canceló.</summary>
        public Libro Importado { get; private set; }

        private void txtBusqueda_TextChanged(object sender, EventArgs e)
        {
            btnBuscar.Enabled = txtBusqueda.Text.Trim().Length > 0;
        }

        // Enter busca. Solo importa desde la cantidad de ejemplares, para no importar un libro por apretarlo dos veces.
        private void nudCantidad_Enter(object sender, EventArgs e)
        {
            AcceptButton = btnImportar;
        }

        private void nudCantidad_Leave(object sender, EventArgs e)
        {
            AcceptButton = btnBuscar;
        }

        /// <summary>
        /// Busca en el catálogo por título, autor o ISBN. La consulta a internet se hace en otro hilo
        /// (<c>Task.Run</c>) para que la ventana no se congele y se pueda cancelar.
        /// </summary>
        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            int criterio = cboCriterio.SelectedIndex;
            string texto = txtBusqueda.Text.Trim();
            List<LibroCatalogo> resultados;
            CatalogoNoDisponibleException falla = null;
            pnlBusqueda.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                resultados = await Task.Run(() =>
                {
                    // El error se atrapa dentro de la tarea. Si saliera de ella, Visual Studio se detendría con
                    // "Exception User-Unhandled", aunque el programa lo atrape después.
                    try
                    {
                        return BuscarEnCatalogo(criterio, texto);
                    }
                    catch (CatalogoNoDisponibleException ex)
                    {
                        falla = ex;
                        return null;
                    }
                });
            }
            finally
            {
                pnlBusqueda.Enabled = true;
                Cursor = Cursors.Default;
            }

            // Si se canceló mientras buscaba, la ventana ya no existe.
            if (IsDisposed)
            {
                return;
            }
            if (falla != null)
            {
                FormMensaje.Error("Sin conexión", falla.Message, Imagenes.Preocupado);
                return;
            }
            MostrarResultados(resultados, texto);
        }

        private List<LibroCatalogo> BuscarEnCatalogo(int criterio, string texto)
        {
            // El orden de las opciones de cboCriterio es: Título, Autor, ISBN.
            if (criterio == 1)
            {
                return servicioLibro.BuscarEnCatalogoPorAutor(texto);
            }
            if (criterio == 2)
            {
                return servicioLibro.BuscarEnCatalogoPorISBN(texto);
            }
            return servicioLibro.BuscarEnCatalogoPorNombre(texto);
        }

        /// <summary>
        /// Llena la lista con los resultados y elige el primero. Si no hay ninguno, la ficha lo dice.
        /// </summary>
        private void MostrarResultados(List<LibroCatalogo> resultados, string texto)
        {
            enBiblioteca = new HashSet<string>(servicioLibro.Buscar("").Select(l => l.IdCatalogo));
            dgvResultados.Rows.Clear();
            foreach (LibroCatalogo resultado in resultados)
            {
                int fila = dgvResultados.Rows.Add(resultado.Titulo, resultado.Autor, resultado.Anio,
                    EstaEnBiblioteca(resultado) ? "Sí" : "");
                dgvResultados.Rows[fila].Tag = resultado;
            }

            // La primera fila se marca sola al agregarla, antes de tener el Tag; por eso se muestra recién acá.
            elegido = resultados.FirstOrDefault();
            ficha.Visible = true;
            if (elegido != null)
            {
                MostrarElegido();
                return;
            }
            ficha.MostrarSinResultados("Open Library no tiene libros con \"" + texto + "\"");
            ActualizarAcciones();
            txtBusqueda.Select();
        }

        private bool EstaEnBiblioteca(LibroCatalogo resultado)
        {
            return enBiblioteca.Contains(resultado.IdCatalogo);
        }

        /// <summary>
        /// Deja importar solo si hay un resultado elegido que todavía no está en la biblioteca. Si ya está, lo dice.
        /// </summary>
        private void ActualizarAcciones()
        {
            bool yaEsta = elegido != null && EstaEnBiblioteca(elegido);
            bool sePuede = elegido != null && !yaEsta;
            lblYaEsta.Visible = yaEsta;
            lblCantidad.Visible = sePuede;
            nudCantidad.Visible = sePuede;
            btnImportar.Enabled = sePuede;
        }

        private void dgvResultados_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvResultados.SelectedRows.Count > 0 && dgvResultados.SelectedRows[0].Tag != null)
            {
                elegido = (LibroCatalogo)dgvResultados.SelectedRows[0].Tag;
                MostrarElegido();
            }
        }

        /// <summary>
        /// Completa la ficha con el resultado elegido. La portada se descarga en segundo plano.
        /// </summary>
        private async void MostrarElegido()
        {
            LibroCatalogo mostrado = elegido;
            ActualizarAcciones();
            ficha.Mostrar(mostrado.Titulo, mostrado.Autor, mostrado.Editorial, mostrado.Anio, mostrado.Isbn);

            Image portada = Imagenes.CargarPortada(mostrado.IdCatalogo);
            if (portada == null)
            {
                // Al recorrer la lista con las flechas se espera a que pare, para no pedir todas las portadas.
                await Task.Delay(300);
                if (mostrado != elegido)
                {
                    return;
                }
                portada = await Imagenes.DescargarPortada(mostrado.IdCatalogo, mostrado.Portada);
            }
            // Si mientras llegaba se eligió otro resultado, esta portada no va.
            if (mostrado == elegido)
            {
                ficha.MostrarPortada(portada);
            }
        }

        private void btnImportar_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                servicioLibro.AltaLibro(elegido.IdCatalogo, (int)nudCantidad.Value);
            }
            catch (LibroException ex)
            {
                FormMensaje.Error("No se pudo importar", ex.Message);
                return;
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
            Importado = servicioLibro.Buscar("").First(l => l.IdCatalogo == elegido.IdCatalogo);
            DialogResult = DialogResult.OK;
        }
    }
}