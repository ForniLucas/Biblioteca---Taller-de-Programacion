using System;

namespace Biblioteca.Dominio
{
    /// <summary>
    /// Regla de libros no cumplida: datos inválidos o un libro que ya estaba importado.
    /// </summary>

    public class LibroException : Exception
    {
        /// <summary>Crea la excepción con un mensaje para el usuario.</summary>

        public LibroException(string mensaje) : base(mensaje)
        {
        }

        /// <summary>Crea la excepción con un mensaje y el error que la provocó.</summary>

        public LibroException(string mensaje, Exception interna) : base(mensaje, interna)
        {
        }
    }
}
