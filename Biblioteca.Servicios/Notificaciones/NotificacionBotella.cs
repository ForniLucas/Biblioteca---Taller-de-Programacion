using System;
using System.IO;
using Biblioteca.Dominio;

namespace Biblioteca.Servicios
{
    /// <summary>
    /// Descargar mensaje para imprimir y meter en una botella, los archivos quedan en la carpeta
    /// sirve para probar los avisos sin una cuenta de mail.
    /// </summary>

    public class NotificacionBotella : INotificacion
    {
        /// <inheritdoc/>
        public void Enviar(Aviso aviso, string mensaje)
        {
            try
            {
                string carpeta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Botellas");
                Directory.CreateDirectory(carpeta);
                string destinatario = aviso.Prestamo.Usuario.Nombre + " " + aviso.Prestamo.Usuario.Apellido;
                string archivo = Path.Combine(carpeta, "botella-" + destinatario + "-prestamo-" + aviso.Prestamo.Id
                    + "-" + aviso.FechaHora.ToString("yyyyMMdd-HHmmss") + ".txt");
                File.WriteAllText(archivo, "Para: " + destinatario + Environment.NewLine + mensaje);
            }
            catch (Exception ex)
            {
                throw new NotificacionException("No se pudo escribir la botella: " + ex.Message, ex);
            }
        }
    }
}
