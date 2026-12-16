using System;

namespace Biblioteca.Dominio
{
    /// <summary>
    /// Copia física de un <see cref="Libro"/>
    /// </summary>
    public class Ejemplar
    {
        /// <summary>Constructor</summary>
        private Ejemplar()
        {
        }

        /// <summary>
        /// Crea una copia disponible, con fecha de alta de hoy.
        /// </summary>
        /// <param name="libro">Libro al que pertenece la copia.</param>
        public Ejemplar(Libro libro)
        {
            Libro = libro;
            Estado = EstadoEjemplar.Disponible;
            FechaInicio = DateTime.Today;
        }

        /// <summary>Identificador asignado por la base de datos</summary>
        public int Id { get; private set; }

        /// <summary>Estado de la copia.</summary>
        public EstadoEjemplar Estado { get; private set; }

        /// <summary>Fecha de alta.</summary>
        public DateTime FechaInicio { get; private set; }

        /// <summary>Fecha de baja. </summary>
        public DateTime? FechaFin { get; private set; }

        /// <summary>Libro que es el ejemplar</summary>
        public Libro Libro { get; private set; }

        /// <summary>
        /// cambia estado a prestad0.
        /// </summary>
        public void Prestar()
        {
            Estado = EstadoEjemplar.Prestado;
        }

        /// <summary>
        /// Registra la deolucion del ejemplar, queda disponible o, en mal estado.
        /// </summary>

        public void Devolucion(bool buenaDevolucion)
        {
            Estado = buenaDevolucion ? EstadoEjemplar.Disponible : EstadoEjemplar.MalEstado;
        }

        /// <summary>
        /// Retira la copia de la biblioteca. fecha de hoy
        /// </summary>
 
        public void Baja()
        {
            if (Estado == EstadoEjemplar.Prestado)
            {
                throw new EjemplarException("El ejemplar está prestado.");
            }
            Estado = EstadoEjemplar.DeBaja;
            FechaFin = DateTime.Today;
        }
    }
}
