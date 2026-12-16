using System;

namespace Biblioteca.Dominio
{
    /// <summary>
    /// Pedido de préstamo que reciben los evaluadores
    /// </summary>
    public class Solicitud
    {
        /// <summary>Ejemplar que se quiere prestar.</summary>
        public Ejemplar Ejemplar { get; set; }

        /// <summary>Usuario pide.</summary>
        public Simple Usuario { get; set; }

        /// <summary>Día del pedido.</summary>
        public DateTime Fecha { get; set; }

        /// <summary>Préstamos que el usuario todavía no devolvió.</summary>
        public Prestamo[] PrestamosActivos { get; set; }
    }
}
