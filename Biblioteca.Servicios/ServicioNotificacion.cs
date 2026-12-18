using System;
using Biblioteca.Datos;
using Biblioteca.Dominio;
using Serilog;

namespace Biblioteca.Servicios
{
    /// <summary>
    /// Avisos de vencimiento: envía el aviso por el medio elegido y registra cada envío.
    /// </summary>
   
    public class ServicioNotificacion
    {
        private readonly IUnidadDeTrabajo unidadDeTrabajo;
        private readonly INotificacion notificacion;
        private readonly Calendario calendario;

        /// <summary>
        /// Crea el servicio.
        /// </summary>

        public ServicioNotificacion(IUnidadDeTrabajo unidadDeTrabajo, INotificacion notificacion, Calendario calendario)
        {
            this.unidadDeTrabajo = unidadDeTrabajo;
            this.notificacion = notificacion;
            this.calendario = calendario;
        }

        /// <summary>
        /// Envía el aviso de un préstamo elegido en la pantalla y lo registra.
        /// </summary>
   
        public void EnviarPendiente(int prestamoId)
        {
            Prestamo prestamo = unidadDeTrabajo.Prestamos.Obtener(prestamoId);
            if (prestamo == null)
            {
                throw new EntidadNoEncontradaException("No existe el préstamo " + prestamoId + ".");
            }
            Enviar(prestamo);
            unidadDeTrabajo.Completo();
        }

        /// <summary>
        /// Envía todos los avisos pendientes y registra cada envío, haya salido bien o no.
        /// </summary>
      
        public void EnviarPendientes()
        {
            // La consigna pide avisar cuando faltan 2 días hábiles para el vencimiento.
            DateTime fechaLimite = calendario.DiasHabiles(DateTime.Today, 2);
            foreach (Prestamo prestamo in unidadDeTrabajo.Prestamos.ObtenerPendientesDeAviso(fechaLimite))
            {
                Enviar(prestamo);
            }
            unidadDeTrabajo.Completo();
        }

        /// <summary>
        /// Trae el registro de todos los avisos
        /// </summary>

        public Aviso[] ObtenerRegistro()
        {
            return unidadDeTrabajo.Avisos.ObtenerTodos();
        }

        /// <summary>
        /// Envía el aviso de un préstamo
        /// </summary>
        private void Enviar(Prestamo prestamo)
        {
            Aviso aviso = new Aviso { Prestamo = prestamo, FechaHora = DateTime.Now };
            string mensaje = "Hola, " + prestamo.Usuario.Nombre + ". El préstamo del libro \"" + prestamo.Ejemplar.Libro.Titulo
                + "\" vence el " + prestamo.FechaVencimiento.ToString("dd/MM/yyyy") + ". Biblioteca.";
            try
            {
                notificacion.Enviar(aviso, mensaje);
                aviso.Resultado = ResultadoEnvio.Enviada;
                Log.Information("Aviso enviado: préstamo {PrestamoId}", prestamo.Id);
            }
            catch (NotificacionException ex)
            {
                aviso.Resultado = ResultadoEnvio.ConError;
                Log.Error(ex, "No se pudo enviar el aviso del préstamo {PrestamoId}", prestamo.Id);
            }
            unidadDeTrabajo.Avisos.Agregar(aviso);
        }
    }
}
