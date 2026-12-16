using System;

namespace Biblioteca.Dominio
{
    /// <summary>
    /// Se pidió un usuario, libro, ejemplar o préstamo por su id y no existe.
    /// </summary>

    public class EntidadNoEncontradaException : Exception
    {
        /// <summary>Crea la excepción con un mensaje para el usuario.</summary>

        public EntidadNoEncontradaException(string mensaje) : base(mensaje)
        {
        }

        /// <summary>Crea la excepción con un mensaje y el error que la provocó.</summary>

        public EntidadNoEncontradaException(string mensaje, Exception interna) : base(mensaje, interna)
        {
        }
    }
}
