using System;
using System.Windows.Forms;
using Biblioteca.Servicios;
using Biblioteca.UI.Estilo;

namespace Biblioteca.UI.Formularios
{
    /// <summary>
    /// Ventana principal: menú lateral rojo y un panel de contenido donde se
    /// muestran las distintas pantallas embebidas.
    /// </summary>
    /// <remarks>
    /// También revisa los avisos de vencimiento: al abrirse y después cada 12 horas (<c>timerAvisos</c>).
    /// </remarks>
    public partial class FormPrincipal : Form
    {
        private readonly ServicioUsuario servicioUsuario;
        private readonly ServicioLibro servicioLibro;
        private readonly ServicioPrestamo servicioPrestamo;
        private readonly ServicioNotificacion servicioNotificacion;
        private Form pantallaActual;
        private Button botonActivo;

        /// <summary>
        /// Crea la ventana principal para el administrador que inició sesión.
        /// </summary>
        /// <param name="usuario">Nombre del administrador que inició sesión.</param>
        /// <param name="servicioUsuario">Servicio de usuarios.</param>
        /// <param name="servicioLibro">Servicio de libros.</param>
        /// <param name="servicioPrestamo">Servicio de préstamos.</param>
        /// <param name="servicioNotificacion">Servicio de avisos de vencimiento.</param>
        public FormPrincipal(string usuario, ServicioUsuario servicioUsuario, ServicioLibro servicioLibro,
            ServicioPrestamo servicioPrestamo, ServicioNotificacion servicioNotificacion)
        {
            InitializeComponent();
            this.servicioUsuario = servicioUsuario;
            this.servicioLibro = servicioLibro;
            this.servicioPrestamo = servicioPrestamo;
            this.servicioNotificacion = servicioNotificacion;
            picLogo.Image = Imagenes.Cargar(Imagenes.Logo);
            lblUsuarioActual.Text = "Sesión: " + usuario;
            btnInicio.Tag = "Inicio";
            btnLibros.Tag = "Libros";
            btnUsuarios.Tag = "Usuarios";
            btnPrestamo.Tag = "Nuevo préstamo";
            btnDevolucion.Tag = "Devoluciones";
            btnReporte.Tag = "Próximos a vencer";
            btnNotificaciones.Tag = "Notificaciones";
        }

        /// <summary>
        /// Al mostrarse la ventana, abre la pantalla de inicio.
        /// </summary>
        /// <param name="e">Datos del evento.</param>
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            AbrirPantalla(btnInicio);
        }

        /// <summary>
        /// Cuando la ventana ya está a la vista, arranca el Timer y envía los avisos pendientes.
        /// </summary>
        /// <param name="e">Datos del evento.</param>
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            timerAvisos.Start();
            servicioNotificacion.EnviarPendientes();
        }

        private void timerAvisos_Tick(object sender, EventArgs e)
        {
            servicioNotificacion.EnviarPendientes();
        }

        private void BotonMenu_Click(object sender, EventArgs e)
        {
            AbrirPantalla((Button)sender);
        }

        /// <summary>
        /// Abre la pantalla asociada a un botón del menú dentro del panel de contenido.
        /// </summary>
        /// <param name="boton">Botón del menú que se presionó.</param>
        public void AbrirPantalla(Button boton)
        {
            Form nueva = CrearPantalla(boton);
            if (nueva == null)
            {
                return;
            }

            if (pantallaActual != null)
            {
                pantallaActual.Close();
                pantallaActual.Dispose();
            }

            if (botonActivo != null)
            {
                Tema.MarcarBotonMenu(botonActivo, false);
            }
            botonActivo = boton;
            Tema.MarcarBotonMenu(botonActivo, true);
            lblSeccion.Text = (string)boton.Tag;

            nueva.TopLevel = false;
            nueva.FormBorderStyle = FormBorderStyle.None;
            nueva.Dock = DockStyle.Fill;
            Tema.PrepararBotones(nueva);
            pnlContenido.Controls.Add(nueva);
            nueva.Show();
            pantallaActual = nueva;
        }

        private Form CrearPantalla(Button boton)
        {
            if (boton == btnInicio)
            {
                FormInicio inicio = new FormInicio(servicioUsuario, servicioLibro, servicioPrestamo);
                // Los accesos rápidos de Inicio navegan usando el menú. Se usa BeginInvoke para
                // no cerrar FormInicio mientras todavía se está ejecutando el clic de su botón.
                inicio.NavegarA += (s, destino) =>
                {
                    Button destinoBoton = null;
                    if (destino == "prestamo") destinoBoton = btnPrestamo;
                    else if (destino == "devolucion") destinoBoton = btnDevolucion;
                    else if (destino == "reporte") destinoBoton = btnReporte;
                    if (destinoBoton != null)
                    {
                        BeginInvoke((MethodInvoker)(() => AbrirPantalla(destinoBoton)));
                    }
                };
                return inicio;
            }
            if (boton == btnLibros) return new FormLibros(servicioLibro);
            if (boton == btnUsuarios) return new FormUsuarios(servicioUsuario, servicioPrestamo);
            if (boton == btnPrestamo) return new FormPrestamo(servicioPrestamo, servicioUsuario);
            if (boton == btnDevolucion) return new FormDevolucion(servicioPrestamo);
            if (boton == btnReporte) return new FormReporteVencimientos(servicioPrestamo);
            if (boton == btnNotificaciones) return new FormNotificaciones(servicioNotificacion);
            return null;
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            if (FormMensaje.Confirmar("Cerrar sesión", "Vas a volver a la pantalla para iniciar sesión.", "Cerrar sesión"))
            {
                Application.Restart();
            }
        }
    }
}
