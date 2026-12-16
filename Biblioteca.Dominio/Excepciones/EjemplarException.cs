using System;

namespace Biblioteca.Dominio
{
    /// <summary>
    /// Operación que el estado del ejemplar no permite, por ejemplo prestar uno que no está disponible.
    /// </summary>
    public class EjemplarException : Exception
    {
        /// <summary>Crea la excepción con un mensaje para el usuario.</summary>

        public EjemplarException(string mensaje) : base(mensaje)
        {
        }

        /// <summary>Crea la excepción con un mensaje y el error que la provocó.</summary>

        public EjemplarException(string mensaje, Exception interna) : base(mensaje, interna)
        {
        }
    }
}
