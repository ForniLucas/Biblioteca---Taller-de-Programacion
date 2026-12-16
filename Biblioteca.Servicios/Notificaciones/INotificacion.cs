using Biblioteca.Dominio;

namespace Biblioteca.Servicios
{
    /// <summary>
    /// Strategy
    /// </summary>
    public interface INotificacion
    {
        /// <summary>
        /// Envía el aviso al usuario del préstamo.
        /// </summary>
      
        void Enviar(Aviso aviso, string mensaje);
    }
}
