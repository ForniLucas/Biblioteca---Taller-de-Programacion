using System;

namespace Biblioteca.Dominio
{
    /// <summary>
    /// Registro de un envío de aviso de vencimiento
    /// </summary>
    public class Aviso
    {

        /// <summary>Identificador del aviso.</summary>
        public int Id { get; set; }

        /// <summary>Momento del envío.</summary>
        public DateTime FechaHora { get; set; }


        /// <summary>Si el aviso se envió o tuvo un error.</summary>
        public ResultadoEnvio Resultado { get; set; }


        /// <summary>Préstamo al que corresponde el aviso.</summary>
        public Prestamo Prestamo { get; set; }
    }
}
