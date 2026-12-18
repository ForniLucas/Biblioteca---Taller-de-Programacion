using System;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;
using Biblioteca.Datos.EntityFramework;
using Biblioteca.Dominio;
using Biblioteca.Servicios;
using Biblioteca.UI.Estilo;
using Biblioteca.UI.Formularios;

namespace Biblioteca.UI
{
    internal static class Program
    {
        /// <summary>
        ///  Prepara la base de datos, arma los servicios, muestra
        /// el login y, si es correcto, abre la ventana principal.
        /// </summary>
      
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            
            // TODO: registrar también el error en el archivo de log (Serilog).
            Application.ThreadException += (sender, e) =>
            {
               
                Trace.TraceError(e.Exception.ToString());
                FormMensaje.Error("Algo salió mal", "Ocurrió un error inesperado. Probá de nuevo; si sigue pasando, "
                    + "reiniciá la aplicación.", Imagenes.Preocupado);
            };

            string cadenaConexion = PrepararBaseDeDatos();
            if (cadenaConexion == null)
            {
                return;
            }

            UnidadDeTrabajo unidadDeTrabajo = new UnidadDeTrabajo(cadenaConexion);
            Calendario calendario = new Calendario();
            EvaluadorCompuesto evaluador = new EvaluadorCompuesto();
            evaluador.Agregar(new EvaluadorEjemplarDisponible());
            evaluador.Agregar(new EvaluadorUsuarioActivo());
            evaluador.Agregar(new EvaluadorPrestamosVencidos());
            evaluador.Agregar(new EvaluadorMaximoPrestados());

            ServicioUsuario servicioUsuario = new ServicioUsuario(unidadDeTrabajo);
            ServicioLibro servicioLibro = new ServicioLibro(unidadDeTrabajo, new CatalogoOpenLibrary());
            ServicioPrestamo servicioPrestamo = new ServicioPrestamo(unidadDeTrabajo, evaluador, new ReglaPuntaje(), calendario);
            // Por ahora los avisos se escriben en archivos de texto. Para mandarlos por mail,
            // se cambia NotificacionBotella por NotificacionMail y se completa la cuenta en la configuración.
            ServicioNotificacion servicioNotificacion = new ServicioNotificacion(unidadDeTrabajo, new NotificacionBotella(), calendario);

            if (!unidadDeTrabajo.Usuarios.ObtenerTodos().OfType<Administrador>().Any())
            {
                using (FormNuevoUsuario primero = FormNuevoUsuario.ParaPrimerAdministrador(servicioUsuario))
                {
                    if (primero.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                    FormMensaje.Exito("Administrador registrado", "Ya podés iniciar sesión como "
                        + ((Administrador)primero.Registrado).NombreUsuario + ".", Imagenes.Familia);
                }
            }

            string usuario;
            using (FormLogin login = new FormLogin(servicioUsuario))
            {
                if (login.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
                usuario = login.UsuarioIngresado;
            }

            Application.Run(new FormPrincipal(usuario, servicioUsuario, servicioLibro, servicioPrestamo, servicioNotificacion));
        }

        /// <summary>
        /// Lee la cadena de conexión, crea la base de datos si no existe y le aplica las migraciones
        /// pendientes. Si algo falla, avisa al usuario.
        /// </summary>
  
        private static string PrepararBaseDeDatos()
        {
            try
            {
                ConnectionStringSettings conexion = ConfigurationManager.ConnectionStrings["Biblioteca"];
                if (conexion == null)
                {
                    MostrarErrorDeInicio("Falta la conexión \"Biblioteca\" en conexion.config.");
                    return null;
                }

                new InicializadorBaseDatos(conexion.ConnectionString).Inicializar();
                return conexion.ConnectionString;
            }
            catch (ConfigurationErrorsException ex)
            {
                MostrarErrorDeInicio("No se pudo leer conexion.config. Copiá conexion.ejemplo.config como "
                    + "conexion.config, junto al ejecutable, y completá la contraseña.\n\nDetalle: " + ex.Message);
                return null;
            }
            catch (Exception ex)
            {
                
                MostrarErrorDeInicio("No se pudo preparar la base de datos. Revisá que PostgreSQL esté "
                    + "iniciado y que los datos de conexion.config sean correctos.\n\nDetalle: " + ex.Message);
                return null;
            }
        }

        private static void MostrarErrorDeInicio(string mensaje)
        {
            FormMensaje.Error("No se puede iniciar", mensaje, Imagenes.Preocupado);
        }
    }
}
