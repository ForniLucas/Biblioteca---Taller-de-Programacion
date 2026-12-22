using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Reflection;
using System.Threading.Tasks;

namespace Biblioteca.UI.Estilo
{
    /// <summary>
    /// Carga las ilustraciones
    /// </summary>

    public static class Imagenes
    {
        /// <summary>Búho de la pantalla de inicio de sesión: mira de frente y da la bienvenida.</summary>
        public const string Login = "buho_login.png";

        /// <summary>Logo del menú lateral de la ventana principal.</summary>
        public const string Logo = "buho_logo.png";

        /// <summary>Festeja: algo salió bien, por ejemplo un préstamo o un libro importado.</summary>
        public const string Festejo = "buho_inicio.png";

        /// <summary>Tres búhos: alguien nuevo se suma a la biblioteca.</summary>
        public const string Familia = "buho_familia.png";

        /// <summary>Con auriculares: los avisos de vencimiento salieron.</summary>
        public const string Mensajero = "buho_auriculares.png";

        /// <summary>Atento: pregunta antes de una acción o avisa que falta un dato.</summary>
        public const string Atento = "buho_mini.png";

        /// <summary>Con los ojos bien abiertos: advierte antes de algo que no se puede deshacer.</summary>
        public const string Alarmado = "buho_libros.png";

        /// <summary>Con el ceño fruncido: una regla del negocio no deja hacer la acción.</summary>
        public const string Enojado = "buho_usuarios.png";

        /// <summary>Preocupado: el problema viene de afuera (sin conexión) o es un error inesperado.</summary>
        public const string Preocupado = "buho_prestamo.png";

        /// <summary>Sereno: la acción se registró, pero con una penalidad.</summary>
        public const string Resignado = "buho_devolucion.png";

        /// <summary>Tranquilo, de noche: no hay nada pendiente.</summary>
        public const string Tranquilo = "buho_reporte.png";

        /// <summary>De costado, yéndose: una búsqueda no encontró nada.</summary>
        public const string SinResultados = "buho_vacio.png";

        /// <summary>Desdibujado: falta la imagen, por ejemplo la portada de un libro.</summary>
        public const string SinPortada = "buho_sombra.png";

        private static readonly Dictionary<string, Image> cache = new Dictionary<string, Image>();

        /// <summary>Carpeta con las portadas ya descargadas, junto al ejecutable.</summary>
        private static readonly string carpetaPortadas = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "portadas");

        /// <summary>
        /// Devuelve la imagen embebida con el nombre indicado, o null si no existe
        /// </summary>
        public static Image Cargar(string nombreArchivo)
        {
            Image imagen;
            if (cache.TryGetValue(nombreArchivo, out imagen))
            {
                return imagen;
            }

            Assembly ensamblado = typeof(Imagenes).Assembly;
            using (Stream stream = ensamblado.GetManifestResourceStream("Biblioteca.UI.Recursos." + nombreArchivo))
            {
                if (stream == null)
                {
                    return null;
                }

                using (Image original = Image.FromStream(stream))
                {
                    imagen = new Bitmap(original);
                }
            }

            cache[nombreArchivo] = imagen;
            return imagen;
        }

        /// <summary>
        /// Devuelve la portada de un libro guardada en el disco, o null si todavía no se descargó.
        /// </summary>
        public static Image CargarPortada(string idCatalogo)
        {
            try
            {
                string archivo = Path.Combine(carpetaPortadas, idCatalogo + ".jpg");
                return File.Exists(archivo) ? Image.FromStream(new MemoryStream(File.ReadAllBytes(archivo))) : null;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException)
            {
                // Si el archivo está dañado o no se puede leer, se descarga de nuevo.
                return null;
            }
        }

        /// <summary>
        /// Descarga la portada de un libro en otro hilo, sin congelar la pantalla, y la guarda en el disco
        /// para no volver a pedirla.
        /// </summary>
        public static async Task<Image> DescargarPortada(string idCatalogo, string direccion)
        {
            if (direccion == null)
            {
                return null;
            }

            return await Task.Run(() =>
            {
                try
                {
                    using (WebClient cliente = new WebClient())
                    {
                        byte[] datos = cliente.DownloadData(direccion);
                        Image portada = Image.FromStream(new MemoryStream(datos));
                        GuardarPortada(idCatalogo, datos);
                        return portada;
                    }
                }
                catch (Exception ex) when (ex is WebException || ex is ArgumentException)
                {
                    return null;
                }
            });
        }

        private static void GuardarPortada(string idCatalogo, byte[] datos)
        {
            try
            {
                Directory.CreateDirectory(carpetaPortadas);
                File.WriteAllBytes(Path.Combine(carpetaPortadas, idCatalogo + ".jpg"), datos);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException
                || ex is ArgumentException || ex is NotSupportedException)
            {
                // Sin permiso para escribir, o si el id de otro catálogo no sirve como nombre de archivo,
                // la portada se muestra igual y se vuelve a pedir la próxima vez.
            }
        }
    }
}
