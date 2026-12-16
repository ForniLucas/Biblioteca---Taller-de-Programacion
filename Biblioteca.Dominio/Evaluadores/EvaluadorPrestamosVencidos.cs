using System.Linq;

namespace Biblioteca.Dominio
{
    /// <summary>
    /// Condición: el usuario no puede tener préstamos vencidos sin devolver.
    /// </summary>
    public class EvaluadorPrestamosVencidos : IEvaluador
    {
        /// <summary>
        /// Decide si la solicitud cumple la condición.
        /// </summary>
      
        public bool Evaluar(Solicitud solicitud)
        {
            return !solicitud.PrestamosActivos.Any(p => p.EstaVencido(solicitud.Fecha));
        }
    }
}
