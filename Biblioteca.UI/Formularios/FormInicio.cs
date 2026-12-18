using System;
using System.Globalization;
using System.Windows.Forms;
using Biblioteca.Servicios;
using Biblioteca.UI.Estilo;

namespace Biblioteca.UI.Formularios
{
    /// <summary>
    /// Pantalla de bienvenida con indicadores rápidos y accesos directos.
    /// </summary>
    public partial class FormInicio : Form
    {
        /// <summary>
        /// Se dispara cuando el usuario pide ir a otra pantalla desde un acceso rápido.
        /// Valores posibles: "prestamo", "devolucion", "reporte".
        /// </summary>
        public event EventHandler<string> NavegarA;

        /// <summary>
        /// Crea la pantalla de inicio con la fecha de hoy y los indicadores, que se cuentan con
        /// las búsquedas de los servicios.
        /// </summary>
        /// <param name="servicioUsuario">Servicio de usuarios.</param>
        /// <param name="servicioLibro">Servicio de libros.</param>
        /// <param name="servicioPrestamo">Servicio de préstamos.</param>
        public FormInicio(ServicioUsuario servicioUsuario, ServicioLibro servicioLibro, ServicioPrestamo servicioPrestamo)
        {
            InitializeComponent();
            picBuho.Image = Imagenes.Cargar(Imagenes.Festejo);
            CultureInfo es = new CultureInfo("es-AR");
            lblFecha.Text = "Hoy es " + DateTime.Today.ToString("dddd d 'de' MMMM 'de' yyyy", es);

            lblValorActivos.Text = servicioPrestamo.ObtenerActivos("").Length.ToString();
            lblValorVencen.Text = servicioPrestamo.ObtenerProximosAVencer().Length.ToString();
            lblValorLibros.Text = servicioLibro.Buscar("").Length.ToString();
            lblValorUsuarios.Text = servicioUsuario.BuscarNombreApellido("").Length.ToString();
        }

        private void btnAccesoPrestamo_Click(object sender, EventArgs e)
        {
            Navegar("prestamo");
        }

        private void btnAccesoDevolucion_Click(object sender, EventArgs e)
        {
            Navegar("devolucion");
        }

        private void btnAccesoReporte_Click(object sender, EventArgs e)
        {
            Navegar("reporte");
        }

        private void Navegar(string destino)
        {
            EventHandler<string> handler = NavegarA;
            if (handler != null)
            {
                handler(this, destino);
            }
        }
    }
}
