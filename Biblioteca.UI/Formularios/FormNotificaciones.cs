using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Biblioteca.Dominio;
using Biblioteca.Servicios;
using Biblioteca.UI.Estilo;

namespace Biblioteca.UI.Formularios
{
    /// <summary>
    /// Registro de los avisos de vencimiento, envío manual de los pendientes y reenvío de un aviso elegido.
    /// </summary>
    public partial class FormNotificaciones : Form
    {
        private readonly ServicioNotificacion servicioNotificacion;

        /// <summary>
        /// Crea la pantalla de notificaciones y carga el registro de avisos.
        /// </summary>
        /// <param name="servicioNotificacion">Servicio de avisos de vencimiento.</param>
        public FormNotificaciones(ServicioNotificacion servicioNotificacion)
        {
            InitializeComponent();
            this.servicioNotificacion = servicioNotificacion;
            Tema.EstilarGrilla(dgvNotificaciones);
            // Elegir la primera opción dispara cboEstado_SelectedIndexChanged, que carga la grilla.
            cboEstado.SelectedIndex = 0;
        }

        /// <summary>
        /// Llena la grilla con el registro de avisos, filtrado según el combo (todas, enviadas o con error).
        /// Cada fila guarda su aviso en <c>Tag</c>.
        /// </summary>
        public void CargarRegistro()
        {
            List<Aviso> registro = servicioNotificacion.ObtenerRegistro();
            lblUltimoEnvio.Text = "Último envío: " + (registro.Count > 0 ? registro[0].FechaHora.ToString("dd/MM/yyyy HH:mm") : "-");

            // Opciones del combo: 0 = todas, 1 = enviadas, 2 = con error.
            List<Aviso> avisos = registro
                .Where(a => cboEstado.SelectedIndex == 0
                    || (cboEstado.SelectedIndex == 1 && a.Resultado == ResultadoEnvio.Enviada)
                    || (cboEstado.SelectedIndex == 2 && a.Resultado == ResultadoEnvio.ConError))
                .ToList();

            dgvNotificaciones.Rows.Clear();
            foreach (Aviso aviso in avisos)
            {
                Prestamo prestamo = aviso.Prestamo;
                int fila = dgvNotificaciones.Rows.Add(aviso.FechaHora.ToString("dd/MM/yyyy HH:mm"),
                    prestamo.Usuario.Apellido + ", " + prestamo.Usuario.Nombre, prestamo.Usuario.Email,
                    prestamo.Ejemplar.Libro.Titulo, prestamo.FechaVencimiento.ToString("dd/MM/yyyy"),
                    aviso.Resultado == ResultadoEnvio.Enviada ? "Enviada" : "Con error");
                dgvNotificaciones.Rows[fila].Tag = aviso;
            }
            dgvNotificaciones.ClearSelection();
            btnEnviarSeleccionado.Enabled = false;
        }

        private void cboEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarRegistro();
        }

        /// <summary>
        /// Envía todos los avisos pendientes (<see cref="ServicioNotificacion.EnviarPendientes"/>) y dice cuántos se registraron.
        /// </summary>
        private async void btnEnviarPendientes_Click(object sender, EventArgs e)
        {
            int antes = servicioNotificacion.ObtenerRegistro().Count;
            if (!await EsperarEnvio(servicioNotificacion.EnviarPendientes()))
            {
                return;
            }
            List<Aviso> registro = servicioNotificacion.ObtenerRegistro();
            int nuevos = registro.Count - antes;
            if (nuevos == 0)
            {
                FormMensaje.Informar("Todo al día", "No había avisos pendientes.", Imagenes.Tranquilo);
                return;
            }

            // El registro viene del más nuevo al más viejo: los primeros son los que se acaban de enviar.
            int conError = registro.Take(nuevos).Count(a => a.Resultado == ResultadoEnvio.ConError);
            if (conError == 0)
            {
                FormMensaje.Exito("Avisos enviados", nuevos == 1 ? "Se envió 1 aviso." : "Se enviaron " + nuevos + " avisos.",
                    Imagenes.Mensajero);
            }
            else
            {
                FormMensaje.Error("Hubo avisos con error", "Enviados: " + (nuevos - conError) + ". Con error: " + conError
                    + ". Los que fallaron se vuelven a intentar en el próximo envío.", Imagenes.Preocupado);
            }
        }

        /// <summary>
        /// Espera un envío con los botones apagados, para que no se pida otro encima, y actualiza la lista.
        /// </summary>
        /// <param name="envio">Envío que se espera.</param>
        /// <returns>false si mientras tanto se pasó a otra pantalla o se está cerrando la aplicación.</returns>
        private async Task<bool> EsperarEnvio(Task envio)
        {
            Cursor = Cursors.WaitCursor;
            btnEnviarPendientes.Enabled = false;
            btnEnviarSeleccionado.Enabled = false;
            dgvNotificaciones.Enabled = false;
            try
            {
                await envio;
            }
            finally
            {
                Cursor = Cursors.Default;
                btnEnviarPendientes.Enabled = true;
                dgvNotificaciones.Enabled = true;
            }

            // Para cerrarse, la ventana principal apaga la pantalla: ahí tampoco hay que mostrar el resultado.
            if (IsDisposed || !Enabled)
            {
                return false;
            }
            CargarRegistro();
            return true;
        }

        private void dgvNotificaciones_SelectionChanged(object sender, EventArgs e)
        {
            btnEnviarSeleccionado.Enabled = dgvNotificaciones.SelectedRows.Count > 0 && dgvNotificaciones.SelectedRows[0].Tag != null;
        }

        /// <summary>
        /// Vuelve a enviar el aviso del préstamo elegido (<see cref="ServicioNotificacion.EnviarPendiente"/>),
        /// por ejemplo uno que salió con error.
        /// </summary>
        private async void btnEnviarSeleccionado_Click(object sender, EventArgs e)
        {
            Prestamo prestamo = ((Aviso)dgvNotificaciones.SelectedRows[0].Tag).Prestamo;
            string lector = prestamo.Usuario.Nombre + " " + prestamo.Usuario.Apellido;

            // Al iniciar sesión se envían los pendientes, y este puede ser uno de ellos: primero se espera a que terminen.
            if (!servicioNotificacion.Envio.IsCompleted && !await EsperarEnvio(servicioNotificacion.Envio))
            {
                return;
            }

            // Si ya hubo un envío correcto, se pregunta antes para no mandar el mismo aviso dos veces por error.
            Aviso enviado = servicioNotificacion.ObtenerRegistro()
                .FirstOrDefault(a => a.Prestamo.Id == prestamo.Id && a.Resultado == ResultadoEnvio.Enviada);
            if (enviado != null && !FormMensaje.Confirmar("Reenviar el aviso",
                lector + " ya recibió el aviso el " + enviado.FechaHora.ToString("dd/MM/yyyy 'a las' HH:mm") + ".",
                "Reenviar", Imagenes.Alarmado))
            {
                return;
            }

            if (!await EsperarEnvio(servicioNotificacion.EnviarPendiente(prestamo.Id)))
            {
                return;
            }

            Aviso ultimo = servicioNotificacion.ObtenerRegistro().First(a => a.Prestamo.Id == prestamo.Id);
            if (ultimo.Resultado == ResultadoEnvio.Enviada)
            {
                FormMensaje.Exito("Aviso enviado", "Se le avisó a " + lector + " que \"" + prestamo.Ejemplar.Libro.Titulo
                    + "\" vence el " + prestamo.FechaVencimiento.ToString("dd/MM/yyyy") + ".", Imagenes.Mensajero);
            }
            else
            {
                FormMensaje.Error("No se pudo enviar", "El aviso quedó registrado con error. Probá de nuevo más tarde.",
                    Imagenes.Preocupado);
            }
        }

        private void dgvNotificaciones_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == colEstado.Index && Convert.ToString(e.Value) == "Con error")
            {
                e.CellStyle.ForeColor = Tema.RojoVivo;
                e.CellStyle.Font = Tema.Encabezado;
            }
        }
    }
}
