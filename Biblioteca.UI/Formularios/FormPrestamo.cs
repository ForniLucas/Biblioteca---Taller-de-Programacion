using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Biblioteca.Dominio;
using Biblioteca.Servicios;
using Biblioteca.UI.Estilo;

namespace Biblioteca.UI.Formularios
{
    /// <summary>
    /// Registro de un préstamo. A la izquierda se buscan el lector y el libro; a la derecha, la ficha
    /// se completa con lo elegido: los préstamos que ya tiene el lector, el ejemplar, los días hábiles
    /// (de 5 al máximo que permite su puntaje) y el vencimiento.
    /// </summary>
    public partial class FormPrestamo : Form
    {
        private readonly ServicioPrestamo servicioPrestamo;
        private readonly ServicioUsuario servicioUsuario;

        /// <summary>
        /// Solo para mostrar el vencimiento antes de confirmar; al prestar, el servicio lo calcula con las mismas reglas.
        /// </summary>
        private readonly Calendario calendario = new Calendario();

        private readonly CultureInfo espaniol = new CultureInfo("es-AR");

        /// <summary>Lector elegido, o <c>null</c> mientras no se eligió ninguno.</summary>
        private Simple lector;

        /// <summary>Ejemplares disponibles del libro elegido, en el mismo orden que <c>cboEjemplar</c>.</summary>
        private List<Ejemplar> ejemplares = new List<Ejemplar>();

        /// <summary>
        /// Evita que, mientras se llena una grilla, el cambio de selección cambie lo elegido en la ficha.
        /// </summary>
        private bool llenando;

        /// <summary>
        /// Crea la pantalla de nuevo préstamo, con la ficha vacía.
        /// </summary>
        /// <param name="servicioPrestamo">Servicio de préstamos.</param>
        /// <param name="servicioUsuario">Servicio de usuarios, para buscar los lectores.</param>
        public FormPrestamo(ServicioPrestamo servicioPrestamo, ServicioUsuario servicioUsuario)
        {
            InitializeComponent();
            this.servicioPrestamo = servicioPrestamo;
            this.servicioUsuario = servicioUsuario;
            Tema.EstilarGrilla(dgvLectores);
            Tema.EstilarGrilla(dgvLibros);
            lblDesdeHoy.Text = "desde hoy, " + DateTime.Today.ToString("dd/MM/yyyy");
            CargarLectores();
            CargarLibros();
            MostrarLector();
            MostrarLibro();
        }

        /// <summary>
        /// Llena la grilla con los lectores activos que coinciden con la búsqueda (a los dados de baja no se les presta).
        /// Si el lector elegido sigue en la lista, queda marcado.
        /// </summary>
        private void CargarLectores()
        {
            llenando = true;
            dgvLectores.Rows.Clear();
            foreach (Simple simple in servicioUsuario.BuscarNombreApellido(txtBuscarLector.Text.Trim()).Where(u => u.Activo))
            {
                int fila = dgvLectores.Rows.Add(simple.Apellido + ", " + simple.Nombre, simple.Dni, simple.Puntaje);
                dgvLectores.Rows[fila].Tag = simple;
            }
            MarcarElegido(dgvLectores, fila => lector != null && ((Simple)fila.Tag).Id == lector.Id);
            llenando = false;
        }

        /// <summary>
        /// Llena la grilla con un renglón por libro que tiene ejemplares disponibles. Cada fila guarda en
        /// <c>Tag</c> esos ejemplares, del número más bajo al más alto.
        /// </summary>
        private void CargarLibros()
        {
            llenando = true;
            dgvLibros.Rows.Clear();
            var porLibro = servicioPrestamo.BuscarEjemplaresDisponibles(txtBuscarLibro.Text.Trim())
                .GroupBy(e => e.Libro.Id)
                .OrderBy(g => g.First().Libro.Titulo);
            foreach (var grupo in porLibro)
            {
                Libro libro = grupo.First().Libro;
                int fila = dgvLibros.Rows.Add(libro.Titulo, libro.Autor, grupo.Count());
                dgvLibros.Rows[fila].Tag = grupo.OrderBy(e => e.Id).ToList();
            }
            MarcarElegido(dgvLibros, fila => ejemplares.Count > 0 && ((List<Ejemplar>)fila.Tag)[0].Libro.Id == ejemplares[0].Libro.Id);
            llenando = false;
        }

        /// <summary>
        /// Deja marcada la fila de lo que ya está en la ficha, o ninguna si no está en la lista.
        /// </summary>
        private static void MarcarElegido(DataGridView grilla, Func<DataGridViewRow, bool> esElegido)
        {
            grilla.ClearSelection();
            DataGridViewRow elegida = grilla.Rows.Cast<DataGridViewRow>().FirstOrDefault(esElegido);
            if (elegida != null)
            {
                elegida.Selected = true;
            }
        }

        private void txtBuscarLector_TextChanged(object sender, EventArgs e)
        {
            CargarLectores();
        }

        private void txtBuscarLibro_TextChanged(object sender, EventArgs e)
        {
            CargarLibros();
        }

        private void dgvLectores_SelectionChanged(object sender, EventArgs e)
        {
            if (llenando || dgvLectores.SelectedRows.Count == 0)
            {
                return;
            }
            lector = (Simple)dgvLectores.SelectedRows[0].Tag;
            MostrarLector();
        }

        private void dgvLibros_SelectionChanged(object sender, EventArgs e)
        {
            if (llenando || dgvLibros.SelectedRows.Count == 0)
            {
                return;
            }
            ejemplares = (List<Ejemplar>)dgvLibros.SelectedRows[0].Tag;
            MostrarLibro();
        }

        /// <summary>
        /// Completa la ficha con el lector elegido: sus datos, los libros que ya tiene (los vencidos, en rojo)
        /// y hasta cuántos días hábiles puede llevarse uno nuevo según su puntaje.
        /// </summary>
        private void MostrarLector()
        {
            foreach (Control renglon in flpPrestamos.Controls.Cast<Control>().ToList())
            {
                renglon.Dispose();
            }
            if (lector == null)
            {
                lblLector.Text = "";
                lblLectorDatos.Text = "";
                lblPlazo.Text = "";
                nudDias.Maximum = 5;
            }
            else
            {
                int maximo = servicioPrestamo.ObtenerMaximoDias(lector.Id);
                string puntos = lector.Puntaje + (Math.Abs(lector.Puntaje) == 1 ? " punto" : " puntos");
                lblLector.Text = lector.Nombre + " " + lector.Apellido;
                lblLectorDatos.Text = "DNI " + lector.Dni + "  ·  " + puntos;
                lblPlazo.Text = "Con " + puntos + " puede llevarlo hasta " + maximo + " días hábiles.";
                nudDias.Maximum = maximo;

                // ObtenerActivos busca por nombre, apellido o título: se filtra por el id para quedarse con los suyos.
                List<Prestamo> suyos = servicioPrestamo.ObtenerActivos(lector.Apellido)
                    .Where(p => p.Usuario.Id == lector.Id)
                    .OrderBy(p => p.FechaVencimiento)
                    .ToList();
                foreach (Prestamo prestamo in suyos)
                {
                    bool vencido = prestamo.EstaVencido(DateTime.Today);
                    AgregarRenglon("\"" + prestamo.Ejemplar.Libro.Titulo + "\" " + (vencido ? "venció el " : "vence el ")
                        + prestamo.FechaVencimiento.ToString("dd/MM/yyyy"), vencido);
                }
                if (suyos.Count == 0)
                {
                    AgregarRenglon("No tiene libros prestados.", false);
                }
            }
            ActualizarVencimiento();
        }

        private void AgregarRenglon(string texto, bool vencido)
        {
            flpPrestamos.Controls.Add(new Label
            {
                AutoSize = true,
                MaximumSize = new System.Drawing.Size(flpPrestamos.Width, 0),
                Margin = new Padding(0, 0, 0, 2),
                Font = vencido ? Tema.Etiqueta : Tema.Chico,
                ForeColor = vencido ? Tema.RojoVivo : Tema.Gris,
                UseMnemonic = false,
                Text = texto
            });
        }

        /// <summary>
        /// Completa la ficha con el libro elegido y sus ejemplares disponibles. Viene elegido el de número
        /// más bajo; se cambia si el que se lleva el lector es otro.
        /// </summary>
        private void MostrarLibro()
        {
            cboEjemplar.Items.Clear();
            foreach (Ejemplar ejemplar in ejemplares)
            {
                cboEjemplar.Items.Add(ejemplar.Id);
            }
            if (ejemplares.Count == 0)
            {
                lblLibro.Text = "";
                lblAutor.Text = "";
            }
            else
            {
                lblLibro.Text = ejemplares[0].Libro.Titulo;
                lblAutor.Text = ejemplares[0].Libro.Autor;
                cboEjemplar.SelectedIndex = 0;
            }
            lblEjemplar.Visible = ejemplares.Count > 0;
            cboEjemplar.Visible = ejemplares.Count > 0;
            ActualizarVencimiento();
        }

        private void nudDias_ValueChanged(object sender, EventArgs e)
        {
            ActualizarVencimiento();
        }

        /// <summary>
        /// Muestra el vencimiento según los días hábiles elegidos, y habilita "Prestar" cuando la ficha está completa.
        /// </summary>
        private void ActualizarVencimiento()
        {
            lblVence.Text = calendario.DiasHabiles(DateTime.Today, (int)nudDias.Value).ToString("dddd dd/MM/yyyy", espaniol);
            btnPrestar.Enabled = lector != null && ejemplares.Count > 0;
        }

        /// <summary>
        /// Registra el préstamo. Si no se cumplen las condiciones (ejemplar no disponible, usuario dado de
        /// baja, préstamos vencidos o más de 3 a la vez), el servicio lanza una excepción con el aviso.
        /// </summary>
        private void btnPrestar_Click(object sender, EventArgs e)
        {
            Ejemplar ejemplar = ejemplares[cboEjemplar.SelectedIndex];
            try
            {
                servicioPrestamo.Prestar(lector.Id, ejemplar.Id, (int)nudDias.Value);
            }
            catch (PrestamoException ex)
            {
                FormMensaje.Error("No se puede prestar", ex.Message);
                return;
            }
            FormMensaje.Exito("Préstamo registrado", lector.Nombre + " " + lector.Apellido + " se lleva \""
                + ejemplar.Libro.Titulo + "\". Vence el " + lblVence.Text + ".");

            // El lector queda elegido, por si se lleva otro libro; la ficha ya muestra el préstamo nuevo.
            ejemplares = new List<Ejemplar>();
            CargarLibros();
            MostrarLibro();
            MostrarLector();
        }
    }
}
