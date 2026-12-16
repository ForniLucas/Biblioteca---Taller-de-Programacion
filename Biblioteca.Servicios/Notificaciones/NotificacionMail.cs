using System;
using System.Net.Mail;
using Biblioteca.Dominio;

namespace Biblioteca.Servicios
{
    /// <summary>
    /// TODO Envía los avisos por mail. falta implementar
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
