using System;

namespace Biblioteca.Dominio
{
    /// <summary>
    /// El catálogo online (Open Library) no respondió o devolvió datos que no se pueden leer.
    /// </summary>

    public class CatalogoNoDisponibleException : Exception
    {
        /// <summary>Crea la excepción</summary>

        public CatalogoNoDisponibleException(string mensaje) : base(mensaje)
        {
        }

        /// <summary>Crea la excepción con un mensaje y el error que la provocó.</summary>
     
        public CatalogoNoDisponibleException(string mensaje, Exception interna) : base(mensaje, interna)
        {
        }
    }
}
