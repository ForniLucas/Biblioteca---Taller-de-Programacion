using System;

namespace Biblioteca.Dominio
{
    /// <summary>
    /// Préstamo de un ejemplar
    /// </summary>
    public class Prestamo
    {
        /// <summary>Constructor </summary>
        private Prestamo()
        {
        }

        /// <summary>
        /// Registra un préstamo nuevo y marca el ejemplar como prestado.
        /// </summary>
   
        public Prestamo(Simple usuario, Ejemplar ejemplar, DateTime fechaInicio, DateTime fechaVencimiento)
        {
            Usuario = usuario;
            Ejemplar = ejemplar;
            FechaInicio = fechaInicio;
            FechaVencimiento = fechaVencimiento;
            ejemplar.Prestar();
        }

        /// <summary>Identificador</summary>
        public int Id { get; private set; }

        /// <summary>Día del préstamo.</summary>
        public DateTime FechaInicio { get; private set; }

        /// <summary>Último día para devolver sin mora.</summary>
        public DateTime FechaVencimiento { get; private set; }

        /// <summary>Día en que se devolvió.</summary>
        public DateTime? FechaDevolucion { get; private set; }

        /// <summary>Usuario que tiene el ejemplar.</summary>
        public Simple Usuario { get; private set; }

        /// <summary>Ejemplar prestado.</summary>
        public Ejemplar Ejemplar { get; private set; }

        /// <summary>
        /// Indica si el préstamo sigue sin devolver después de su vencimiento.
        /// </summary>
       
        public bool EstaVencido(DateTime hoy)
        {
            return FechaDevolucion == null && hoy.Date > FechaVencimiento;
        }

        /// <summary>
        /// guarda la fecha, devuelve el ejemplar y le aplica los puntos al usuario.
        /// </summary>

        /// <exception cref="PrestamoException">Si el préstamo ya estaba devuelto.</exception>
        public void RegistrarDevolucion(DateTime fecha, bool buenEstado, int puntos)
        {
            if (FechaDevolucion != null)
            {
                throw new PrestamoException("El préstamo ya estaba devuelto.");
            }
            FechaDevolucion = fecha;
            Ejemplar.Devolucion(buenEstado);
            Usuario.ModificarPuntaje(puntos);
        }
    }
}
