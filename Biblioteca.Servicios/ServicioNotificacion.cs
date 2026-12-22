using System;
using System.Collections.Generic;
using System.Threading.Tasks;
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
        /// Envío en curso, o el último que terminó. La ventana principal lo espera antes de cerrarse.
        /// </summary>
        public Task Envio { get; private set; } = Task.CompletedTask;

        /// <summary>
        /// Envía el aviso de un préstamo elegido en la pantalla y lo registra.
        /// </summary>
   
        public Task EnviarPendiente(int prestamoId)
        {
            Prestamo prestamo = unidadDeTrabajo.Prestamos.Obtener(prestamoId);
            if (prestamo == null)
            {
                throw new EntidadNoEncontradaException("No existe el préstamo " + prestamoId + ".");
            }
            Envio = Enviar(prestamo);
            return Envio;
        }

        /// <summary>
        /// Envía todos los avisos pendientes y registra cada envío, haya salido bien o no.
        /// </summary>
      
        public Task EnviarPendientes()
        {
            // Si ya se están enviando, se espera ese envío: empezar otro mandaría los mismos mails dos veces.
            if (Envio.IsCompleted)
            {
                Envio = EnviarTodos();
            }
            return Envio;
        }

        private async Task EnviarTodos()
        {
            // La consigna pide avisar cuando faltan 2 días hábiles para el vencimiento.
            DateTime fechaLimite = calendario.DiasHabiles(DateTime.Today, 2);
            foreach (Prestamo prestamo in unidadDeTrabajo.Prestamos.ObtenerPendientesDeAviso(fechaLimite))
            {
                await Enviar(prestamo);
            }
        }

        /// <summary>
        /// Trae el registro de todos los avisos
        /// </summary>

        public List<Aviso> ObtenerRegistro()
        {
            return unidadDeTrabajo.Avisos.ObtenerTodos();
        }

        /// <summary>
        /// Envía el aviso de un préstamo en otro hilo, para no trabar la ventana, y lo registra
        /// </summary>
        private async Task Enviar(Prestamo prestamo)
        {
            Aviso aviso = new Aviso { Prestamo = prestamo, FechaHora = DateTime.Now };
            string mensaje = "Hola, " + prestamo.Usuario.Nombre + ". El préstamo del libro \"" + prestamo.Ejemplar.Libro.Titulo
                + "\" vence el " + prestamo.FechaVencimiento.ToString("dd/MM/yyyy") + ". Biblioteca.";

            // Al otro hilo va solo el mail. La base se usa siempre desde el hilo de la ventana, porque
            // Entity Framework no admite dos operaciones a la vez sobre el mismo contexto.
            aviso.Resultado = await Task.Run(() => Mandar(aviso, mensaje));
            unidadDeTrabajo.Avisos.Agregar(aviso);
            unidadDeTrabajo.Completo();
        }

        private ResultadoEnvio Mandar(Aviso aviso, string mensaje)
        {
            try
            {
                notificacion.Enviar(aviso, mensaje);
                Log.Information("Aviso enviado: préstamo {PrestamoId}", aviso.Prestamo.Id);
                return ResultadoEnvio.Enviada;
            }
            catch (NotificacionException ex)
            {
                Log.Error(ex, "No se pudo enviar el aviso del préstamo {PrestamoId}", aviso.Prestamo.Id);
                return ResultadoEnvio.ConError;
            }
        }
    }
}
