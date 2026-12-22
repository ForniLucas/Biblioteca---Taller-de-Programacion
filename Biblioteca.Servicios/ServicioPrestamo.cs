using System;
using System.Collections.Generic;
using Biblioteca.Datos;
using Biblioteca.Dominio;

namespace Biblioteca.Servicios
{
    /// <summary>
    /// Operaciones de préstamos: prestar, devolver y consultar.
    /// </summary>
    public class ServicioPrestamo
    {
        private readonly IUnidadDeTrabajo unidadDeTrabajo;
        private readonly IEvaluador evaluador;
        private readonly ReglaPuntaje reglaPuntaje;
        private readonly Calendario calendario;

        /// <summary>
        /// Crea el servicio.
        /// </summary>

        public ServicioPrestamo(IUnidadDeTrabajo unidadDeTrabajo, IEvaluador evaluador, ReglaPuntaje reglaPuntaje, Calendario calendario)
        {
            this.unidadDeTrabajo = unidadDeTrabajo;
            this.evaluador = evaluador;
            this.reglaPuntaje = reglaPuntaje;
            this.calendario = calendario;
        }

        /// <summary>
        /// Busca copias que se pueden prestar por título o autor.
        /// </summary>
    
        public List<Ejemplar> BuscarEjemplaresDisponibles(string texto)
        {
            return unidadDeTrabajo.Ejemplares.BuscarDisponibles(texto);
        }

        /// <summary>
        /// Calcula hasta cuántos días hábiles se le puede prestar a un usuario según su puntaje.
        /// </summary>
     
        public int ObtenerMaximoDias(int lectorId)
        {
            return reglaPuntaje.CalcularCantidadDias(ObtenerLector(lectorId).Puntaje);
        }

        /// <summary>
        /// Presta un ejemplar a un simple, con fecha de hoy, por la cantidad de días hábiles elegida.
        /// </summary>
       
        public void Prestar(int lectorId, int ejemplarId, int dias)
        {
            Simple lector = ObtenerLector(lectorId);
            Ejemplar ejemplar = unidadDeTrabajo.Ejemplares.Obtener(ejemplarId);
            if (ejemplar == null)
            {
                throw new EntidadNoEncontradaException("No existe el ejemplar " + ejemplarId + ".");
            }

            if (dias <= 0)
            {
                throw new PrestamoException("La duración del préstamo tiene que ser de al menos un día hábil.");
            }

            int maximo = reglaPuntaje.CalcularCantidadDias(lector.Puntaje);
            if (dias > maximo)
            {
                throw new PrestamoException("Con su puntaje, este usuario puede llevarlo hasta " + maximo + " días hábiles.");
            }

            DateTime hoy = DateTime.Today;
            Solicitud solicitud = new Solicitud
            {
                Ejemplar = ejemplar,
                Usuario = lector,
                Fecha = hoy,
                PrestamosActivos = unidadDeTrabajo.Prestamos.ObtenerActivosDe(lectorId)
            };
            if (!evaluador.Evaluar(solicitud))
            {
                throw new PrestamoException("No se cumplen las condiciones para prestar.");
            }

            Prestamo prestamo = new Prestamo(lector, ejemplar, hoy, calendario.DiasHabiles(hoy, dias));
            unidadDeTrabajo.Prestamos.Agregar(prestamo);
            unidadDeTrabajo.Completo();
        }

        /// <summary>
        /// Busca préstamos sin devolver por usuario o por título, para elegir cuál devolver.
        /// </summary>
       
        public List<Prestamo> ObtenerActivos(string texto)
        {
            return unidadDeTrabajo.Prestamos.ObtenerActivos(texto);
        }

        /// <summary>
        /// Registra la devolución con fecha de hoy: calcula los días hábiles de mora, aplica los
        /// puntos al usuario y deja el ejemplar disponible o en mal estado.
        /// </summary>
        
        public void RegistrarDevolucion(int prestamoId, bool buenEstado)
        {
            Prestamo prestamo = unidadDeTrabajo.Prestamos.Obtener(prestamoId);
            if (prestamo == null)
            {
                throw new EntidadNoEncontradaException("No existe el préstamo " + prestamoId + ".");
            }

            DateTime hoy = DateTime.Today;
            int diasMora = calendario.DiasHabilesEntre(prestamo.FechaVencimiento, hoy);
            int puntos = reglaPuntaje.CalcularPuntos(diasMora, buenEstado);

            prestamo.RegistrarDevolucion(hoy, buenEstado, puntos);
            unidadDeTrabajo.Completo();
        }

        /// <summary>
        /// préstamos sin devolver que vencen en los próximos 7 días, hoy incluido.
        /// </summary>

        public List<Prestamo> ObtenerProximosAVencer()
        {
            DateTime hoy = DateTime.Today;
            return unidadDeTrabajo.Prestamos.ObtenerQueVencenEntre(hoy, hoy.AddDays(7));
        }

        /// <summary>
        /// Trae un usuario simple.
        /// </summary>
       
        private Simple ObtenerLector(int lectorId)
        {
            Simple lector = unidadDeTrabajo.Usuarios.Obtener(lectorId) as Simple;
            if (lector == null)
            {
                throw new EntidadNoEncontradaException("No hay un usuario simple con el id " + lectorId + ".");
            }
            return lector;
        }
    }
}
