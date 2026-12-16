using System;

namespace Biblioteca.Dominio
{
    /// <summary>
    /// El préstamo o la devolución no se puede registrar: no se cumple alguna condición o la duración está fuera de rango.
    /// </summary>
  
    public class PrestamoException : Exception
    {
        /// <summary>Crea la excepción con un mensaje para el usuario.</summary>
      
        public PrestamoException(string mensaje) : base(mensaje)
        {
        }

        /// <summary>Crea la excepción con un mensaje y el error que la provocó.</summary>

        public PrestamoException(string mensaje, Exception interna) : base(mensaje, interna)
        {
        }
    }
}
