using System;
using System.Net.Mail;
using Biblioteca.Dominio;

namespace Biblioteca.Servicios
{
    /// <summary>
    /// Envía los avisos por mail. El servidor y la cuenta se leen de mail.config.
    /// </summary>
  
    public class NotificacionMail : INotificacion
    {

        /// <inheritdoc/>
        public void Enviar(Aviso aviso, string mensaje)
        {
            try
            {
                using (SmtpClient cliente = new SmtpClient())
                using (MailMessage mail = new MailMessage())
                {
                    // Por defecto espera hasta 100 segundos: sin conexión, la ventana quedaría congelada todo ese tiempo.
                    cliente.Timeout = 10000;
                    mail.To.Add(aviso.Prestamo.Usuario.Email);
                    mail.Subject = "Tu préstamo está por vencer";
                    mail.Body = mensaje;
                    cliente.Send(mail);
                }
            }
            catch (Exception ex)
            {
                throw new NotificacionException("No se pudo enviar el mail: " + ex.Message, ex);
            }
        }
    }
}
