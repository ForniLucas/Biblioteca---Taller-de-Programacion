using System;

namespace Biblioteca.Dominio
{
    /// <summary>
    /// Regla de usuarios no cumplida: datos inválidos, DNI repetido, inicio de sesión incorrecto o baja no permitida.
    /// </summary>
    public class UsuarioException : Exception
    {
        /// <summary>Crea la excepción con un mensaje para el usuario.</summary>

        public UsuarioException(string mensaje) : base(mensaje)
        {
        }

        /// <summary>Crea la excepción con un mensaje y el error que la provocó.</summary>

        public UsuarioException(string mensaje, Exception interna) : base(mensaje, interna)
        {
        }
    }
}
