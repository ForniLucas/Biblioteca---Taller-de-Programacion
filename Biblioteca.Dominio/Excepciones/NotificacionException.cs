using System;

namespace Biblioteca.Dominio
{
    /// <summary>
    /// No se pudo enviar un aviso por el medio configurado (mail, archivo, etc.).
    /// </summary>
   
    public class NotificacionException : Exception
    {
        /// <summary>Crea la excepción con un mensaje para el usuario.</summary>

        public NotificacionException(string mensaje) : base(mensaje)
        {
        }

        /// <summary>Crea la excepción con un mensaje y el error que la provocó.</summary>

        public NotificacionException(string mensaje, Exception interna) : base(mensaje, interna)
        {
        }
    }
}
