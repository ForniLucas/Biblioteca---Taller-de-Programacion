using System.Windows.Forms;
using Biblioteca.UI.Estilo;

namespace Biblioteca.UI.Formularios
{
    /// <summary>
    /// Cartel de la aplicación: reemplaza a <see cref="MessageBox"/> con el estilo del login
    /// y un búho que muestra qué tipo de mensaje es.
    /// </summary>
    /// <remarks>
    /// Se usa con los métodos estáticos <see cref="Exito"/>, <see cref="Informar"/>, <see cref="Error"/>
    /// y <see cref="Confirmar"/>. Enter elige el botón rojo y Esc cierra o cancela.
    /// El borde rojo es el fondo del formulario, que se ve por el margen (<c>Padding</c>): más ancho a la
    /// izquierda, como el lomo de un libro. Los búhos van sobre papel claro porque sobre el rojo no se ven.
    /// </remarks>
    public partial class FormMensaje : Form
    {
        /// <summary>
        /// Arma el cartel y ajusta su alto al largo del texto.
        /// </summary>
        /// <param name="buho">Imagen del búho (una constante de <see cref="Imagenes"/>).</param>
        /// <param name="titulo">Título del cartel.</param>
        /// <param name="texto">Texto del mensaje.</param>
        /// <param name="aceptar">Texto del botón principal.</param>
        /// <param name="cancelar">Texto del botón para cancelar, o null si el cartel solo informa.</param>
        private FormMensaje(string buho, string titulo, string texto, string aceptar, string cancelar)
        {
            InitializeComponent();
            picBuho.Image = Imagenes.Cargar(buho);
            Text = titulo;
            lblTitulo.Text = titulo;
            lblTexto.Text = texto;
            // Los botones principales de la aplicación van en mayúsculas, como "INGRESAR" en el login.
            btnAceptar.Text = aceptar.ToUpper();

            if (cancelar == null)
            {
                btnCancelar.Visible = false;
                CancelButton = btnAceptar;
            }
            else
            {
                btnCancelar.Text = cancelar;
            }

            // Si el texto es largo, el cartel crece hacia abajo; los botones están anclados abajo y se mueven con él.
            lblTexto.Top = lblTitulo.Bottom + 10;
            int altoNecesario = lblTexto.Bottom + 28 + btnAceptar.Height + 22;
            if (altoNecesario > pnlContenido.Height)
            {
                Height += altoNecesario - pnlContenido.Height;
            }
        }

        /// <summary>
        /// Muestra que una acción salió bien.
        /// </summary>
        /// <param name="titulo">Qué pasó, en pocas palabras.</param>
        /// <param name="texto">El detalle.</param>
        /// <param name="buho">Búho del cartel; por defecto, el que festeja.</param>
        public static void Exito(string titulo, string texto, string buho = Imagenes.Festejo)
        {
            Mostrar(buho, titulo, texto, "Entendido", null);
        }

        /// <summary>
        /// Avisa algo que no es un error, por ejemplo que falta un dato o que una búsqueda no encontró nada.
        /// </summary>
        /// <param name="titulo">Qué pasa, en pocas palabras.</param>
        /// <param name="texto">El detalle.</param>
        /// <param name="buho">Búho del cartel; por defecto, el atento.</param>
        public static void Informar(string titulo, string texto, string buho = Imagenes.Atento)
        {
            Mostrar(buho, titulo, texto, "Entendido", null);
        }

        /// <summary>
        /// Explica por qué no se pudo hacer una acción.
        /// </summary>
        /// <param name="titulo">Qué no se pudo hacer.</param>
        /// <param name="texto">El motivo; normalmente, el mensaje de la excepción del negocio.</param>
        /// <param name="buho">Búho del cartel; por defecto, el enojado. Para problemas de conexión, el preocupado.</param>
        public static void Error(string titulo, string texto, string buho = Imagenes.Enojado)
        {
            Mostrar(buho, titulo, texto, "Entendido", null);
        }

        /// <summary>
        /// Pide confirmación antes de una acción.
        /// </summary>
        /// <param name="titulo">La acción que se va a hacer.</param>
        /// <param name="texto">Qué consecuencias tiene.</param>
        /// <param name="accion">Texto del botón que confirma, por ejemplo "Dar de baja".</param>
        /// <param name="buho">Búho del cartel; por defecto, el atento. Para lo que no se puede deshacer, el alarmado.</param>
        /// <returns>true si se eligió la acción; false si se canceló.</returns>
        public static bool Confirmar(string titulo, string texto, string accion, string buho = Imagenes.Atento)
        {
            return Mostrar(buho, titulo, texto, accion, "Cancelar") == DialogResult.OK;
        }

        private static DialogResult Mostrar(string buho, string titulo, string texto, string aceptar, string cancelar)
        {
            using (FormMensaje mensaje = new FormMensaje(buho, titulo, texto, aceptar, cancelar))
            {
                // Se centra sobre la ventana activa; si no hay ninguna (por ejemplo, al arrancar), en la pantalla.
                Form duenio = Form.ActiveForm;
                if (duenio == null)
                {
                    mensaje.StartPosition = FormStartPosition.CenterScreen;
                }
                return mensaje.ShowDialog(duenio);
            }
        }
    }
}
