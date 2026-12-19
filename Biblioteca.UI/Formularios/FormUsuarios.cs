using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Biblioteca.Dominio;
using Biblioteca.Servicios;
using Biblioteca.UI.Estilo;

namespace Biblioteca.UI.Formularios
{
    /// <summary>
    /// Usuarios. A la izquierda está la lista; a la derecha, la ficha del usuario elegido, con sus datos, su
    /// puntaje y los libros que tiene prestados. Los usuarios nuevos se registran con <see cref="FormNuevoUsuario"/>.
    /// </summary>
    /// <remarks>
    /// La lista muestra los usuarios simples, que es lo que devuelve <see cref="ServicioUsuario.BuscarNombreApellido"/>.
    /// Los datos de un usuario ya registrado se muestran pero no se modifican: no hay un método para eso.
    /// </remarks>
    public partial class FormUsuarios : Form
    {
        private readonly ServicioUsuario servicioUsuario;
        private readonly ServicioPrestamo servicioPrestamo;

        /// <summary>Usuario elegido, o null si la lista está vacía.</summary>
        private Simple usuario;

        /// <summary>Evita que, mientras se llena la lista, el cambio de selección cambie el usuario elegido.</summary>
        private bool llenando;

        /// <summary>
        /// Crea la pantalla con todos los usuarios simples y el primero elegido.
        /// </summary>
        /// <param name="servicioUsuario">Servicio de usuarios.</param>
        /// <param name="servicioPrestamo">Servicio de préstamos: da el máximo de días y los préstamos de la ficha.</param>
        public FormUsuarios(ServicioUsuario servicioUsuario, ServicioPrestamo servicioPrestamo)
        {
            InitializeComponent();
            this.servicioUsuario = servicioUsuario;
            this.servicioPrestamo = servicioPrestamo;
            Tema.EstilarGrilla(dgvUsuarios);
            picBuho.Image = Imagenes.Cargar(Imagenes.SinResultados);
            CargarUsuarios();
        }

        /// <summary>
        /// Llena la lista con los usuarios que coinciden con la búsqueda y muestra el elegido. Si el que estaba
        /// elegido no está en la lista, pasa a ser el primero.
        /// </summary>
        private void CargarUsuarios()
        {
            llenando = true;
            dgvUsuarios.Rows.Clear();
            DataGridViewRow elegida = null;
            foreach (Simple encontrado in servicioUsuario.BuscarNombreApellido(txtBuscar.Text))
            {
                int fila = dgvUsuarios.Rows.Add(encontrado.Apellido + ", " + encontrado.Nombre, encontrado.Dni,
                    encontrado.Puntaje, encontrado.Activo ? "" : "De baja");
                dgvUsuarios.Rows[fila].Tag = encontrado;
                dgvUsuarios.Rows[fila].Cells[colEstado.Index].Style.ForeColor = Tema.RojoVivo;
                if (elegida == null || encontrado.Id == usuario?.Id)
                {
                    elegida = dgvUsuarios.Rows[fila];
                }
            }
            if (elegida != null)
            {
                // Además de marcar la fila, la deja a la vista si la lista es larga.
                dgvUsuarios.CurrentCell = elegida.Cells[0];
            }
            llenando = false;

            usuario = (Simple)elegida?.Tag;
            MostrarUsuario();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarUsuarios();
        }

        private void dgvUsuarios_SelectionChanged(object sender, EventArgs e)
        {
            if (llenando || dgvUsuarios.SelectedRows.Count == 0)
            {
                return;
            }
            usuario = (Simple)dgvUsuarios.SelectedRows[0].Tag;
            MostrarUsuario();
        }

        /// <summary>
        /// Muestra la ficha del usuario elegido: sus datos, su puntaje, hasta cuántos días hábiles puede llevarse
        /// un libro y los libros que tiene prestados, con los vencidos en rojo.
        /// </summary>
        private void MostrarUsuario()
        {
            foreach (Control renglon in flpPrestamos.Controls.Cast<Control>().ToList())
            {
                renglon.Dispose();
            }
            pnlDatos.Visible = usuario != null;
            picBuho.Visible = usuario == null;
            btnBaja.Enabled = usuario != null;
            if (usuario == null)
            {
                string buscado = txtBuscar.Text.Trim();
                lblNombre.Text = buscado.Length == 0 ? "Todavía no hay usuarios" : "No hay usuarios con \"" + buscado + "\"";
                btnBaja.Text = "Dar de baja";
                return;
            }

            lblNombre.Text = usuario.Nombre + " " + usuario.Apellido;
            lblDni.Text = "DNI " + usuario.Dni;
            lblBaja.Visible = !usuario.Activo;
            lblEmail.Text = usuario.Email;
            lblTelefono.Text = string.IsNullOrWhiteSpace(usuario.Telefono) ? "Sin teléfono" : usuario.Telefono;
            lblPuntaje.Text = usuario.Puntaje.ToString();
            lblPlazo.Text = usuario.Activo
                ? "Puede llevarse un libro hasta " + servicioPrestamo.ObtenerMaximoDias(usuario.Id) + " días hábiles."
                : "Mientras esté de baja no se le pueden prestar libros.";
            btnBaja.Text = usuario.Activo ? "Dar de baja" : "Reactivar";

            // ObtenerActivos busca por nombre, apellido o título: se filtra por el id para quedarse con los suyos.
            List<Prestamo> suyos = servicioPrestamo.ObtenerActivos(usuario.Apellido)
                .Where(p => p.Usuario.Id == usuario.Id)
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
        /// Abre la ventana para registrar un usuario. Un usuario simple nuevo queda elegido en la lista; un
        /// administrador no, porque la lista no los muestra.
        /// </summary>
        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Usuario registrado;
            using (FormNuevoUsuario ventana = new FormNuevoUsuario(servicioUsuario))
            {
                if (ventana.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }
                registrado = ventana.Registrado;
            }

            if (registrado is Administrador administrador)
            {
                FormMensaje.Exito("Administrador registrado",
                    "Ya puede iniciar sesión como " + administrador.NombreUsuario + ".", Imagenes.Familia);
                return;
            }

            // Se borra la búsqueda, porque el usuario nuevo podría no coincidir con ella.
            txtBuscar.Clear();
            usuario = (Simple)registrado;
            CargarUsuarios();
            FormMensaje.Exito("Usuario registrado",
                registrado.Nombre + " " + registrado.Apellido + " ya puede llevarse libros.", Imagenes.Familia);
        }

        /// <summary>
        /// Da de baja al usuario elegido, después de confirmarlo, o lo reactiva si ya estaba de baja.
        /// </summary>
        private void btnBaja_Click(object sender, EventArgs e)
        {
            if (usuario.Activo)
            {
                if (!FormMensaje.Confirmar("Dar de baja a " + usuario.Nombre + " " + usuario.Apellido,
                    "Mientras esté de baja no se le pueden prestar libros. Se puede reactivar cuando quieras.", "Dar de baja"))
                {
                    return;
                }
                servicioUsuario.Baja(usuario.Id);
            }
            else
            {
                servicioUsuario.Reactivar(usuario.Id);
            }
            CargarUsuarios();
        }
    }
}
