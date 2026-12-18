using System;
using System.Windows.Forms;
using Biblioteca.Dominio;
using Biblioteca.Servicios;
using Biblioteca.UI.Estilo;

namespace Biblioteca.UI.Formularios
{
    /// <summary>
    /// Registro de devoluciones: se elige un préstamo activo, se indica el estado del ejemplar
    /// y se muestra cómo impacta en el puntaje del lector.
    /// </summary>
    public partial class FormDevolucion : Form
    {
        private readonly ServicioPrestamo servicioPrestamo;

        /// <summary>
        /// Solo para la vista previa de los días de mora y los puntos; al registrar la devolución,
        /// el servicio los calcula con las mismas reglas.
        /// </summary>
        private readonly Calendario calendario = new Calendario();

        /// <summary>Solo para la vista previa de los puntos.</summary>
        private readonly ReglaPuntaje reglaPuntaje = new ReglaPuntaje();

        /// <summary>
        /// Crea la pantalla de devoluciones y carga los préstamos activos.
        /// </summary>
        /// <param name="servicioPrestamo">Servicio de préstamos.</param>
        public FormDevolucion(ServicioPrestamo servicioPrestamo)
        {
            InitializeComponent();
            this.servicioPrestamo = servicioPrestamo;
            Tema.EstilarGrilla(dgvPrestamos);
            CargarPrestamos();
        }

        /// <summary>
        /// Llena la grilla con los préstamos activos que coinciden con la búsqueda. Cada fila guarda
        /// su préstamo en <c>Tag</c>.
        /// </summary>
        private void CargarPrestamos()
        {
            dgvPrestamos.Rows.Clear();
            foreach (Prestamo prestamo in servicioPrestamo.ObtenerActivos(txtBuscar.Text))
            {
                int fila = dgvPrestamos.Rows.Add(prestamo.Usuario.Apellido + ", " + prestamo.Usuario.Nombre,
                    prestamo.Ejemplar.Libro.Titulo, prestamo.Ejemplar.Id, prestamo.FechaVencimiento.ToString("dd/MM/yyyy"),
                    calendario.DiasHabilesEntre(prestamo.FechaVencimiento, DateTime.Today));
                dgvPrestamos.Rows[fila].Tag = prestamo;
            }
            dgvPrestamos.ClearSelection();
            lblSeleccion.Text = "Seleccioná un préstamo de la lista.";
            ActualizarPuntos();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarPrestamos();
        }

        private void dgvPrestamos_SelectionChanged(object sender, EventArgs e)
        {
            Prestamo prestamo = PrestamoElegido();
            if (prestamo == null)
            {
                return;
            }
            lblSeleccion.Text = prestamo.Usuario.Nombre + " " + prestamo.Usuario.Apellido
                + " devuelve \"" + prestamo.Ejemplar.Libro.Titulo + "\".";
            ActualizarPuntos();
        }

        /// <summary>
        /// Devuelve el préstamo de la fila elegida, o null si no hay ninguna (o si la grilla se está
        /// llenando y la fila todavía no tiene el préstamo en el Tag).
        /// </summary>
        private Prestamo PrestamoElegido()
        {
            return dgvPrestamos.SelectedRows.Count == 0 ? null : (Prestamo)dgvPrestamos.SelectedRows[0].Tag;
        }

        private void Estado_CheckedChanged(object sender, EventArgs e)
        {
            ActualizarPuntos();
        }

        /// <summary>
        /// Muestra cuántos puntos va a sumar o restar la devolución, con las reglas de <see cref="ReglaPuntaje"/>.
        /// </summary>
        private void ActualizarPuntos()
        {
            Prestamo prestamo = PrestamoElegido();
            if (prestamo == null)
            {
                lblPuntos.Text = "-";
                lblPuntosDetalle.Text = "";
                return;
            }

            int diasMora = calendario.DiasHabilesEntre(prestamo.FechaVencimiento, DateTime.Today);
            int puntos = reglaPuntaje.CalcularPuntos(diasMora, rbBuenEstado.Checked);
            lblPuntos.Text = (puntos > 0 ? "+" : "") + puntos;
            lblPuntosDetalle.Text = (diasMora == 0 ? "A tiempo" : "Mora: " + diasMora + (diasMora == 1 ? " día hábil" : " días hábiles"))
                + (rbBuenEstado.Checked ? " y en buen estado." : " y en mal estado.")
                + " Puntaje actual: " + prestamo.Usuario.Puntaje + ".";
        }

        private void dgvPrestamos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Resalta en rojo los préstamos con días de mora.
            if (e.RowIndex < 0 || e.ColumnIndex != colMora.Index || e.Value == null)
            {
                return;
            }
            int mora;
            if (int.TryParse(e.Value.ToString(), out mora) && mora > 0)
            {
                e.CellStyle.ForeColor = Tema.RojoVivo;
                e.CellStyle.Font = Tema.Encabezado;
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            Prestamo prestamo = PrestamoElegido();
            if (prestamo == null)
            {
                FormMensaje.Informar("Falta elegir", "Seleccioná un préstamo de la lista.");
                return;
            }

            Simple lector = prestamo.Usuario;
            string nombre = lector.Nombre + " " + lector.Apellido;
            if (!rbBuenEstado.Checked && !FormMensaje.Confirmar("Devolución en mal estado",
                nombre + " pierde puntos por devolver \"" + prestamo.Ejemplar.Libro.Titulo + "\" en mal estado.",
                "Registrar", Imagenes.Alarmado))
            {
                return;
            }

            int puntajeAnterior = lector.Puntaje;
            try
            {
                servicioPrestamo.RegistrarDevolucion(prestamo.Id, rbBuenEstado.Checked);
            }
            catch (PrestamoException ex)
            {
                FormMensaje.Error("No se puede registrar", ex.Message);
                return;
            }

            int diferencia = lector.Puntaje - puntajeAnterior;
            string resultado = nombre + (diferencia > 0 ? " suma " : " pierde ") + Math.Abs(diferencia)
                + " puntos: ahora tiene " + lector.Puntaje + ".";
            if (diferencia > 0)
            {
                FormMensaje.Exito("Devolución registrada", resultado);
            }
            else
            {
                FormMensaje.Informar("Devolución registrada", resultado, Imagenes.Resignado);
            }
            rbBuenEstado.Checked = true;
            CargarPrestamos();
        }
    }
}
