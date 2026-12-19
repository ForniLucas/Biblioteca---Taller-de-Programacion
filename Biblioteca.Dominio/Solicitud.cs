using System;
using System.Collections.Generic;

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

        /// <summary>Préstamos que el usuario todavía no devolvió. Lo mejor es utilizar lista. investigar ienumerable</summary>
        public List<Prestamo> PrestamosActivos { get; set; }
    }
}
